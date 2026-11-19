using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using Musicrain.Core;
using Musicrain.Logic;
using Sundex.Reactive;
using static Sundex.Reactive.Rx;

namespace Musicrain.Stores;

/// <summary>The socket both room feeds use: text frames in, text frames out, on the UI thread.</summary>
public sealed class TextSocket
{
    private readonly ClientWebSocket _socket = new();
    private readonly CancellationTokenSource _cancel = new();

    public Action? OnOpen;
    public Action<string>? OnMessage;
    public Action? OnClose;

    public bool IsOpen => _socket.State == WebSocketState.Open;

    public void Connect(string url) => Async.Run(() => Run(url));

    private async Task Run(string url)
    {
        try
        {
            await _socket.ConnectAsync(new Uri(url), _cancel.Token);
            OnOpen?.Invoke();
            var buffer = new byte[64 * 1024];
            var message = new MemoryStream();
            while (_socket.State == WebSocketState.Open)
            {
                var result = await _socket.ReceiveAsync(buffer, _cancel.Token);
                if (result.MessageType == WebSocketMessageType.Close) break;
                message.Write(buffer, 0, result.Count);
                if (!result.EndOfMessage) continue;
                OnMessage?.Invoke(Encoding.UTF8.GetString(message.GetBuffer(), 0, (int)message.Length));
                message.SetLength(0);
            }
        }
        catch (Exception exception) when (exception is WebSocketException or OperationCanceledException or UriFormatException)
        {
            App.Log.Debug("[Socket] {Url}: {Message}", url, exception.Message);
        }

        OnClose?.Invoke();
    }

    public void Send(string text)
    {
        if (!IsOpen) return;
        var bytes = Encoding.UTF8.GetBytes(text);
        Async.Run(async () =>
        {
            try
            {
                await _socket.SendAsync(bytes, WebSocketMessageType.Text, true, _cancel.Token);
            }
            catch (WebSocketException exception)
            {
                App.Log.Debug("[Socket] Send: {Message}", exception.Message);
            }
        });
    }

    public void Close()
    {
        OnClose = null;
        OnMessage = null;
        _cancel.Cancel();
        _socket.Abort();
    }
}

/// <summary>state/rooms.svelte.ts: the lobby feed.</summary>
public static class Rooms
{
    public static readonly State<List<Room>> List = State(new List<Room>());
    public static readonly State<bool> Connected = State(false);
    private static TextSocket? _socket;
    private static int _readers;
    private static int _attempts;
    private static IDisposable? _reconnect;

    public static void Connect()
    {
        _readers++;
        if (_socket != null || _reconnect != null) return;
        Open();
    }

    public static void Disconnect()
    {
        _readers = Math.Max(0, _readers - 1);
        if (_readers > 0) return;
        _reconnect?.Dispose();
        _reconnect = null;
        _socket?.Close();
        _socket = null;
        Connected.Value = false;
    }

    private static void Open()
    {
        _reconnect = null;
        var socket = new TextSocket();
        _socket = socket;
        socket.OnOpen = () =>
        {
            _attempts = 0;
            Connected.Value = true;
        };
        socket.OnMessage = text =>
        {
            try
            {
                List.Value = JsonSerializer.Deserialize<List<Room>>(text, Json.Options) ?? [];
            }
            catch (JsonException)
            {
                // Not a list: nothing here to merge it into.
            }
        };
        socket.OnClose = () =>
        {
            _socket = null;
            Connected.Value = false;
            if (_readers == 0) return;
            _attempts++;
            _reconnect = Unowned(() => Frame.After(Math.Min(1000 * Math.Pow(2, _attempts - 1), 30_000), Open));
        };
        socket.Connect(Api.WsUrl("/Multiplayer/Rooms"));
    }
}

public sealed record ChatLine(int Id, string Username, string Text, bool System, string At);

/// <summary>state/session.svelte.ts: a room over its socket, and this client's standing on the room's clock.</summary>
public static class RoomSession
{
    private const int MaximumChatLines = 200;
    private const double SyncTimeoutMs = 5_000;
    private const double LoadTimeoutMs = 15_000;

    public static readonly State<string?> RoomId = State<string?>(null);
    public static readonly State<string> JoinedAs = State("");
    private static readonly State<string> Named = State("");
    public static readonly State<string> Description = State("");
    public static readonly State<string> Status = State("offline");
    public static readonly State<List<ChatLine>> Chat = State(new List<ChatLine>());
    public static readonly State<int> Members = State(0);
    public static readonly State<int> Unread = State(0);
    public static readonly State<bool> ChatOpen = State(false);
    public static readonly State<string?> Gone = State<string?>(null);
    public static readonly State<int> OffsetMs = State(0);
    public static readonly State<int> PingMs = State(0);
    public static readonly State<int?> DriftPpm = State<int?>(null);
    private static readonly State<int?> PendingFor = State<int?>(null);

    private static TextSocket? _socket;
    private static readonly List<string> Pending = [];
    private static int _attempts;
    private static int _frames;
    private static int? _endedFor;
    private static string _currentTrackId = "";
    private static int? _positionedAt;
    private static bool _awaitingBarrier;
    private static bool _closing;
    private static readonly SyncClock Clock = new();
    private static double _syncSentAt = -1e9;
    private static bool _syncInFlight;
    private static IDisposable? _syncTimer, _reconnectTimer, _loadTimer;
    private static int _nextLineId;

    public static bool InRoom => RoomId.Value != null;
    public static bool AwaitingLoad => PendingFor.Value != null;

    public static string Name
    {
        get
        {
            var listed = Rooms.List.Value.FirstOrDefault(room => room.RoomID == RoomId.Value);
            return listed != null && !Songs.IsUnnamed(listed) ? Songs.RoomLabel(listed) : Named.Value;
        }
    }

    public static void Prime(IEnumerable<string> commands) => Pending.AddRange(commands);

    public static void Connect(string roomId, string username)
    {
        Teardown();
        _closing = false;
        _attempts = 0;
        RoomId.Value = roomId;
        JoinedAs.Value = username;
        Gone.Value = null;
        Named.Value = "";
        Description.Value = "";
        Chat.Value = [];
        Members.Value = 0;
        Unread.Value = 0;
        _currentTrackId = "";
        _positionedAt = null;
        Queue.Items.Value = [];
        Queue.CurrentIndex.Value = 0;
        Current.Clear();
        AudioState.Paused.Value = true;
        AudioState.CurrentSeconds.Value = 0;
        Rewind();
        Queue.Remote = Send;
        Open();
    }

    public static void Disconnect()
    {
        _closing = true;
        Teardown();
        Pending.Clear();
        RoomId.Value = null;
        JoinedAs.Value = "";
        Status.Value = "offline";
        _awaitingBarrier = false;
        PendingFor.Value = null;
        _positionedAt = null;
        Rewind();
        Queue.Remote = null;
    }

    public static void Send(string command)
    {
        if (_socket?.IsOpen == true)
        {
            _socket.Send(command);
            return;
        }

        if (_attempts > 0) return;
        Pending.Add(command);
    }

    public static void ReportLoaded()
    {
        if (PendingFor.Peek == null) return;
        PendingFor.Value = null;
        _loadTimer?.Dispose();
        Send("loaded");
    }

    public static void ReportEnded()
    {
        if (_endedFor == Queue.CurrentIndex.Peek) return;
        _endedFor = Queue.CurrentIndex.Peek;
        Send("end");
    }

    public static void GiveUp(string reason)
    {
        ReportLoaded();
        var index = Queue.CurrentIndex.Peek;
        if (Current.Url.Peek == "" || index >= Queue.Items.Peek.Count) return;
        Skipped.Add(Queue.Items.Peek[index], reason);
        ReportEnded();
    }

    public static void Resync()
    {
        if (RoomId.Peek == null) return;
        Rewind();
        RequestSync();
    }

    public static void Rename(string name)
    {
        var trimmed = name.Trim();
        if (trimmed != "") Send($"updateroom name {trimmed}");
    }

    private static IDisposable Global(double milliseconds, Action action, bool repeat = false)
    {
        return Unowned(() => repeat ? Frame.Every(milliseconds, action) : Frame.After(milliseconds, action));
    }

    private static void Open()
    {
        Status.Value = _attempts == 0 ? "connecting" : "reconnecting";
        _frames = 0;
        PendingFor.Value = null;
        _loadTimer?.Dispose();

        var query = $"room={RoomId.Peek}";
        if (JoinedAs.Peek != "") query += $"&username={Api.Escape(JoinedAs.Peek)}";

        var socket = new TextSocket();
        _socket = socket;
        socket.OnOpen = () =>
        {
            _attempts = 0;
            foreach (var command in Pending.ToArray()) socket.Send(command);
            Pending.Clear();
            _syncTimer?.Dispose();
            _syncTimer = Global(SyncClock.MinSyncSpacingMs, RequestSync, true);
        };
        socket.OnMessage = text =>
        {
            _frames++;
            Receive(text);
        };
        socket.OnClose = Closed;
        socket.Connect(Api.WsUrl($"/Multiplayer/Join?{query}"));
    }

    private static void Closed()
    {
        _syncTimer?.Dispose();
        _syncInFlight = false;
        _socket = null;
        if (_closing || RoomId.Peek == null) return;

        if (_frames == 0)
        {
            Gone.Value = RoomId.Peek;
            RoomId.Value = null;
            Status.Value = "offline";
            Queue.Remote = null;
            return;
        }

        Status.Value = "reconnecting";
        _attempts++;
        _reconnectTimer = Global(Math.Min(1000 * Math.Pow(2, _attempts - 1), 30_000), Open);
    }

    private static (double Seconds, double Stamp) Timed(string argument)
    {
        var parts = argument.Trim().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        var seconds = parts.Length > 0 && double.TryParse(parts[0], System.Globalization.CultureInfo.InvariantCulture, out var parsedSeconds) ? parsedSeconds : double.NaN;
        var stamp = parts.Length > 1 && double.TryParse(parts[1], System.Globalization.CultureInfo.InvariantCulture, out var parsedStamp) ? parsedStamp : double.NaN;
        return (seconds, stamp);
    }

    private static void Receive(string raw)
    {
        App.Log.Debug("[Room] <- {Frame}", raw.Length > 90 ? raw[..90] : raw);
        var space = raw.IndexOf(' ');
        var command = space == -1 ? raw : raw[..space];
        var argument = space == -1 ? "" : raw[(space + 1)..];

        switch (command)
        {
            case "queue":
                SetQueue(argument);
                break;
            case "current":
                if (int.TryParse(argument.Trim(), out var current)) SetCurrent(current);
                break;
            case "index":
                if (int.TryParse(argument.Trim(), out var index))
                {
                    Queue.CurrentIndex.Value = index;
                    if (_positionedAt != null) _positionedAt = index;
                }

                break;
            case "playing":
                AudioState.Paused.Value = argument.Trim() != "True";
                if (!AudioState.Paused.Peek)
                {
                    _awaitingBarrier = false;
                    Status.Value = "synced";
                }
                else
                {
                    Status.Value = _awaitingBarrier ? "holding" : "paused";
                }

                break;
            case "seek":
                var (seconds, stamp) = Timed(argument);
                if (double.IsFinite(seconds)) AudioState.CurrentSeconds.Value = seconds + Clock.StalenessOf(stamp, Frame.Now);
                break;
            case "sync":
                var sync = Timed(argument);
                ApplySync(sync.Seconds, sync.Stamp);
                break;
            case "stop":
                AudioState.Paused.Value = true;
                _awaitingBarrier = false;
                Status.Value = "stopped";
                break;
            case "chat":
                AddChat(argument);
                break;
            case "room":
                SetRoomField(argument);
                break;
            case "members":
                Members.Value = int.TryParse(argument.Trim(), out var members) ? members : 0;
                break;
        }
    }

    private sealed record RoomQueueItem(string Id, string? Name, string? Artist, string? Album, string Duration, string? ThumbnailUrl, string? OriginalTitle, string? OriginalArtist);

    private static void SetQueue(string json)
    {
        List<RoomQueueItem>? items;
        try
        {
            items = JsonSerializer.Deserialize<List<RoomQueueItem>>(json, Json.Options);
        }
        catch (JsonException)
        {
            return;
        }

        if (items == null) return;
        Queue.Items.Value = items.Select(item => new SearchResult
        {
            Id = item.Id,
            Name = item.OriginalTitle ?? item.Name ?? "Unknown title",
            Artist = item.OriginalArtist ?? item.Artist ?? "Unknown artist",
            Album = item.Album,
            Duration = item.Duration,
            ThumbnailUrl = item.ThumbnailUrl
        }).ToList();
        SetCurrent(Queue.CurrentIndex.Peek);
    }

    private static void SetCurrent(int index)
    {
        var now = index >= 0 && index < Queue.Items.Peek.Count ? Queue.Items.Peek[index] : null;
        var changed = index != _positionedAt || (now?.Id ?? "") != _currentTrackId;
        if (!changed) return;

        _positionedAt = index;
        Queue.CurrentIndex.Value = index;
        AudioState.Paused.Value = true;
        AudioState.CurrentSeconds.Value = 0;
        Rewind();
        _awaitingBarrier = true;
        Status.Value = "holding";
        _endedFor = null;

        if (now != null)
        {
            _currentTrackId = now.Id;
            Current.Set(now);
            ListenHistory.Begin(now, "room");
        }
        else
        {
            _currentTrackId = "";
            Current.Clear();
        }

        PendingFor.Value = index;
        if (now == null)
        {
            ReportLoaded();
            return;
        }

        _loadTimer?.Dispose();
        _loadTimer = Global(LoadTimeoutMs, ReportLoaded);
    }

    private static void ApplySync(double reported, double serverUtcMs)
    {
        _syncInFlight = false;
        if (!double.IsFinite(reported)) return;

        var error = Clock.Sample(_syncSentAt, Frame.Now, reported, AudioState.PositionNow(), serverUtcMs);
        if (Clock.ShouldSeek(error))
        {
            AudioState.CurrentSeconds.Value = AudioState.PositionNow() + error;
            AudioState.Rate.Value = 1;
            Clock.Seeked();
        }
        else
        {
            AudioState.Rate.Value = Clock.RateFor(error);
        }

        OffsetMs.Value = (int)Math.Round(error * 1000);
        PingMs.Value = (int)Math.Round(Clock.HalfRtt * 2000);
        var drift = Clock.Drift;
        DriftPpm.Value = drift == null ? null : (int)Math.Round(drift.Value * 1e6);

        if (_awaitingBarrier || AudioState.Paused.Peek) return;
        Status.Value = Converging ? "catching up" : "synced";
    }

    private static bool Converging => Clock.Steering || Math.Abs(OffsetMs.Peek) > Clock.Deadband * 1000;

    private static void RequestSync()
    {
        if (_syncInFlight)
        {
            if (Frame.Now - _syncSentAt < SyncTimeoutMs) return;
            _syncInFlight = false;
        }

        var spacing = Clock.Settled && !Converging ? SyncClock.SettledSyncSpacingMs : SyncClock.MinSyncSpacingMs;
        if (Frame.Now - _syncSentAt < spacing) return;
        if (_socket?.IsOpen != true) return;

        _syncInFlight = true;
        _syncSentAt = Frame.Now;
        _socket.Send("sync");
    }

    private static void Rewind()
    {
        Clock.Reset();
        OffsetMs.Value = 0;
        AudioState.Rate.Value = 1;
    }

    private static void AddChat(string argument)
    {
        var separator = argument.IndexOf(" %% ", StringComparison.Ordinal);
        var username = (separator == -1 ? argument : argument[..separator]).Trim();
        var text = (separator == -1 ? "" : argument[(separator + 4)..]).Trim();
        var line = new ChatLine(_nextLineId++, username, text, username == "System", DateTime.Now.ToString("HH:mm"));
        var next = Chat.Peek.ToList();
        next.Add(line);
        if (next.Count > MaximumChatLines) next.RemoveRange(0, next.Count - MaximumChatLines);
        Chat.Value = next;
        if (!ChatOpen.Peek) Unread.Value++;
    }

    private static void SetRoomField(string argument)
    {
        var space = argument.IndexOf(' ');
        if (space == -1) return;
        var field = argument[..space];
        var value = argument[(space + 1)..].Trim();
        if (field == "name") Named.Value = value;
        else if (field == "description") Description.Value = value;
    }

    private static void Teardown()
    {
        _syncTimer?.Dispose();
        _reconnectTimer?.Dispose();
        _loadTimer?.Dispose();
        _socket?.Close();
        _socket = null;
    }
}

/// <summary>state/fleet.svelte.ts: every target Oko watches, while an admin page is open.</summary>
public static class Fleet
{
    private const int FeedCap = 500;

    public sealed record FeedLine(int Id, string Target, int Status, string Method, string Path, double Milliseconds);

    public static readonly State<FleetSnapshot?> Latest = State<FleetSnapshot?>(null);
    public static readonly State<string> Error = State("");
    public static readonly State<List<FeedLine>> Feed = State(new List<FeedLine>());
    public static readonly State<bool> Following = State(false);
    public static readonly State<int> Actions = State(0);

    private static int _users;
    private static IDisposable? _timer;
    private static CancellationTokenSource? _stream;
    private static int _nextId;

    public static string? LibraryTarget =>
        Latest.Value?.Services.FirstOrDefault(service => service.Snapshot is { ValueKind: JsonValueKind.Object } snapshot &&
                                                     snapshot.TryGetProperty("service", out var name) && name.GetString() == "gaida-local")?.Name;

    public static ServiceStatus? Service(string name) => Latest.Value?.Services.FirstOrDefault(service => service.Name == name);

    public static bool May(string name)
    {
        var permission = Service(name)?.Permission;
        return permission != null ? Account.Can(permission) : Account.IsOwner;
    }

    public static string Needs(string name)
    {
        var permission = Untrack(() => Service(name)?.Permission);
        return permission != null ? $"Needs the {permission} permission" : $"Only the owner can act on {name}";
    }

    public static Action Start()
    {
        if (_users++ == 0)
        {
            Async.Run(Refresh);
            _timer = Unowned(() => Frame.Every(2000, () => Async.Run(Refresh)));
            Async.Run(Follow);
        }

        return () =>
        {
            if (--_users > 0) return;
            _timer?.Dispose();
            _stream?.Cancel();
            _stream = null;
            Following.Value = false;
        };
    }

    public static async Task Refresh()
    {
        try
        {
            Latest.Value = await AdminApi.Snapshot();
            Error.Value = "";
        }
        catch (AudioApiError error)
        {
            Error.Value = error.Message;
            if (error.Status == 403) await Account.Refresh();
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            Error.Value = "Could not reach the staff gateway.";
        }
    }

    public static async Task<T?> Act<T>(string target, string action, IEnumerable<KeyValuePair<string, string>>? parameters = null)
    {
        try
        {
            return await AdminApi.Act<T>(target, action, parameters);
        }
        finally
        {
            Actions.Value++;
            await Refresh();
        }
    }

    private static async Task Follow()
    {
        if (_stream != null) return;
        var stream = _stream = new CancellationTokenSource();
        while (!stream.IsCancellationRequested)
        {
            try
            {
                using var response = await AdminApi.Events(stream.Token);
                Following.Value = true;
                await using var body = await response.Content.ReadAsStreamAsync(stream.Token);
                await foreach (var (name, data) in Sse.Read(body, stream.Token))
                {
                    if (name != "activity") continue;
                    var item = JsonDocument.Parse(data).RootElement;
                    var request = item.TryGetProperty("data", out var payload) ? payload : default;
                    var line = new FeedLine(_nextId++, item.GetProperty("target").GetString() ?? "",
                        request.ValueKind == JsonValueKind.Object && request.TryGetProperty("status", out var status) ? status.GetInt32() : 0,
                        request.ValueKind == JsonValueKind.Object && request.TryGetProperty("method", out var method) ? method.GetString() ?? "" : "",
                        request.ValueKind == JsonValueKind.Object && request.TryGetProperty("path", out var path) ? path.GetString() ?? "" : "",
                        request.ValueKind == JsonValueKind.Object && request.TryGetProperty("ms", out var milliseconds) ? milliseconds.GetDouble() : 0);
                    Feed.Update(list =>
                    {
                        list.Insert(0, line);
                        if (list.Count > FeedCap) list.RemoveRange(FeedCap, list.Count - FeedCap);
                    });
                }
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                App.Log.Debug("[Fleet] Feed: {Message}", exception.Message);
            }
            catch (OperationCanceledException)
            {
                // Stopped on purpose, or the wait below is next either way.
            }

            // A stopped feed says nothing: a newer one may already be following.
            if (stream.IsCancellationRequested) return;
            Following.Value = false;
            await Task.Delay(5000);
        }
    }
}
