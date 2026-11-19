// <dialog class="gate"> in the top layer: back, Escape and a click on the shade close it, as
// closeOnBack did for every dialog.
void Dismiss()
{
    if (dismissable) close();
}

Router.CloseOnBack(() => open, Dismiss);
