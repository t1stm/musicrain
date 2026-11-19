// Ask.svelte: the panel's one confirm-or-prompt.
var value = State(ask?.Initial ?? "");
var isShort = Computed(() => ask?.MinLength is { } min && value.Value.Length < min);
var blocked = Computed(() => ask != null && (value.Value.Trim() == "" || isShort.Value));

void Submit()
{
    if (blocked.Peek) return;
    answer(value.Peek);
}

