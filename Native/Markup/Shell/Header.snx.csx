var search = State(Untrack(() => Router.Query("term")));
Effect(() => search.Value = Router.Query("term"));

void Submit() => Router.Goto($"/search?term={Url.Escape(search.Peek)}");
