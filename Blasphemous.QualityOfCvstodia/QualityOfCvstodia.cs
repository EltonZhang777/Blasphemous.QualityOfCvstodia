using Blasphemous.ModdingAPI;

namespace Blasphemous.QualityOfCvstodia;

public class QualityOfCvstodia : BlasMod
{
    internal MasterConfig masterConfig = new();
    private bool _tutorialPickupInputLockFixEnabled = true;

    internal QualityOfCvstodia() : base(ModInfo.MOD_ID, ModInfo.MOD_NAME, ModInfo.MOD_AUTHOR, ModInfo.MOD_VERSION) { }

    internal bool TutorialPickupInputLockFixEnabled => _tutorialPickupInputLockFixEnabled;

    protected override void OnInitialize()
    {
        // Perform initialization here
    }

    protected override void OnAllInitialized()
    {
        masterConfig = ConfigHandler.Load<MasterConfig>();
        _tutorialPickupInputLockFixEnabled = masterConfig.PreventTutorialPickupInputLock;
    }

    protected override void OnDispose()
    {
        ConfigHandler.Save(masterConfig);
    }
}
