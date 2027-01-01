using BepInEx;

namespace Blasphemous.QualityOfCvstodia;

[BepInPlugin(ModInfo.MOD_ID, ModInfo.MOD_NAME, ModInfo.MOD_VERSION)]
[BepInDependency("Blasphemous.ModdingAPI", "3.0.1")]
internal class Main : BaseUnityPlugin
{
    public static QualityOfCvstodia QualityOfCvstodia { get; private set; }

    private void Start()
    {
        QualityOfCvstodia = new QualityOfCvstodia();
    }
}
