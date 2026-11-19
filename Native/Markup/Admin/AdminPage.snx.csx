// routes/(app)/admin/+layout.svelte: built once for all of /admin, so the poll and the feed keep
// going between its pages.
FlexPanel page = null!;
OnMount(() => Effect(() =>
{
    _ = Router.Path;
    page.ScrollY = 0;
}));
