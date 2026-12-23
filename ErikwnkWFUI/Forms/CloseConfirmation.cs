namespace ErikwnkWFUI.Forms
{
    /// <summary>How a window asks before the user closes it (<see cref="AppForm.CloseConfirmation"/>).</summary>
    public enum CloseConfirmation
    {
        /// <summary>No question of its own: the window closes (a <see cref="AppForm.BusyReason"/> still asks in a box).</summary>
        None,

        /// <summary>The first click leaves the close button red with a note under it; the second one closes.</summary>
        ClickTwice
    }
}
