# musicrain Native

A desktop client for musicrain, built on [Sundex](https://github.com/t1stm/Sundex). It mirrors the web
frontend: home, search, playlists, the full player, settings, and the admin and studio pages. Its interface is
104 Sundex Markup 2.0 documents under `Markup/`, which the Sundex.Markup generator compiles to C# at build time.
Audio plays through Sundex's audio API, which uses miniaudio, and `ffmpeg` decodes it, so `ffmpeg` must be on
`PATH`. Set `MUSICRAIN_AUDIO_DEVICE` to part of an output's name, in any case, to pick an output other than the
default, or to `none` to play nothing while positions still advance. It was a BASS device number before; those
numbers no longer apply, except `0`, which still means `none`.

## Run it

You need the .NET 10 SDK. From the repository root:

```bash
dotnet run --project Native
```

The client talks to the public API at `https://api.gergov.bg/Audio`. Set `MUSICRAIN_API` to use another one,
such as the backend from `Backend/compose.yaml` (`http://localhost:5340/Audio`) or the mock in `Tests/MockApi`:

```bash
dotnet run --project Native/Tests/MockApi -- --urls http://localhost:5349
MUSICRAIN_API=http://localhost:5349/Audio dotnet run --project Native
```

## Sundex from source

The Sundex packages come from NuGet, at the version in `Sundex.props` at the repository root. Run
`./UseLocalSundex.sh` to build against a Sundex checkout beside this repository (`SUNDEX` sets another path),
and `./UseLocalSundex.sh --restore` to go back to the packages. CI rejects a commit that still points at the
sources.
