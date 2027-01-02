using Blasphemous.ModdingAPI;

namespace Blasphemous.QualityOfCvstodia;

public class QualityOfCvstodia : BlasMod
{
    internal MasterConfig masterConfig = new();

    internal QualityOfCvstodia() : base(ModInfo.MOD_ID, ModInfo.MOD_NAME, ModInfo.MOD_AUTHOR, ModInfo.MOD_VERSION) { }


    protected override void OnInitialize()
    {
        InputHandler.RegisterDefaultKeybindings(PrieDieuKeybindings.CreateDefaults());
    }

    protected override void OnAllInitialized()
    {
        masterConfig = ConfigHandler.Load<MasterConfig>();
        // InputHandler owns the effective binding; its normalized startup file supplies the same key's display name.
        if (!PrieDieuKeybindings.TryReadRegisteredKeyName(FileHandler.ModdingFolder, Name, out string dedicatedKeyName))
        {
            ModLog.Warn("Dedicated Prie Dieu binding: could not read the registered keybinding; using W.", this);
        }

        EffectivePrieDieuBinding binding = new(
            masterConfig.EnableDedicatedPrieDieuBinding,
            dedicatedKeyName);
        PrieDieuBindingRuntime.Initialize(InputHandler, binding);
    }

    protected override void OnDispose()
    {
        ConfigHandler.Save(masterConfig);
    }
}
