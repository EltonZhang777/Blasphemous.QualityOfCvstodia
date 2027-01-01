using Blasphemous.ModdingAPI;

namespace Blasphemous.AssetAccessor;

public class AssetAccessor : BlasMod
{
    internal AssetAccessor() : base(ModInfo.MOD_ID, ModInfo.MOD_NAME, ModInfo.MOD_AUTHOR, ModInfo.MOD_VERSION) { }

    protected override void OnInitialize()
    {
        // Perform initialization here
    }
}
