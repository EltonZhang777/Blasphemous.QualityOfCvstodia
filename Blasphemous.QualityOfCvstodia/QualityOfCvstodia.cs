using Blasphemous.ModdingAPI;

namespace Blasphemous.QualityOfCvstodia;

public class QualityOfCvstodia : BlasMod
{
    internal MasterConfig masterConfig = new();
    internal bool SkipInGameCutscenes { get; private set; }

    internal QualityOfCvstodia() : base(ModInfo.MOD_ID, ModInfo.MOD_NAME, ModInfo.MOD_AUTHOR, ModInfo.MOD_VERSION) { }


    protected override void OnInitialize()
    {
        // Perform initialization here
    }

    protected override void OnAllInitialized()
    {
        masterConfig = ConfigHandler.Load<MasterConfig>();
        SkipInGameCutscenes = masterConfig.SkipInGameCutscenes;
    }

    protected override void OnDispose()
    {
        ConfigHandler.Save(masterConfig);
    }
}
