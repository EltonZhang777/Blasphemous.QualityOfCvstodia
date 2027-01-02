public class MasterConfig
{
    /// <summary>
    /// Gets or sets a value indicating whether pending pickup tutorials should bypass the input lock when tutorials are disabled.
    /// Changes require a game restart.
    /// </summary>
    public bool PreventTutorialPickupInputLock { get; set; } = true;
}
