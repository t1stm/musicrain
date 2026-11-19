// Keyed rows: each arrival re-diffs the list, and only the new row is built.
var rows = Computed(() => results.Where(result => Lib.SourceOf(result.Id).Name == source).ToList());
var origin = new Origin("search");
