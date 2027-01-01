using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Xunit;

namespace Blasphemous.QualityOfCvstodia.Tests;

public sealed class ModMetadataTests
{
    private static readonly Assembly ModAssembly = typeof(Blasphemous.QualityOfCvstodia.QualityOfCvstodia).Assembly;

    [Fact]
    public void ModMetadataMatchesGeneratedIdentity()
    {
        Assert.Equal("QualityOfCvstodia", ModAssembly.GetName().Name);

        System.Type modType = ModAssembly.GetType("Blasphemous.QualityOfCvstodia.QualityOfCvstodia", true)!;
        Assert.Equal("Blasphemous.QualityOfCvstodia", modType.Namespace);
        Assert.True(modType.IsPublic);
        Assert.Equal("Blasphemous.ModdingAPI.BlasMod", modType.BaseType!.FullName);

        System.Type modInfoType = ModAssembly.GetType("Blasphemous.QualityOfCvstodia.ModInfo", true)!;
        Assert.Equal("Blasphemous.QualityOfCvstodia", GetConstant(modInfoType, "MOD_ID"));
        Assert.Equal("Quality of Cvstodia", GetConstant(modInfoType, "MOD_NAME"));
        Assert.Equal("NewbieElton", GetConstant(modInfoType, "MOD_AUTHOR"));
        Assert.False(string.IsNullOrWhiteSpace(GetConstant(modInfoType, "MOD_VERSION")));
        Assert.Equal("QualityOfCvstodia.dll", Path.GetFileName(ModAssembly.Location));
    }

    [Fact]
    public void PublicModTypeKeepsExpectedEntryContract()
    {
        System.Type modType = typeof(Blasphemous.QualityOfCvstodia.QualityOfCvstodia);
        Assert.Equal("Blasphemous.ModdingAPI.BlasMod", modType.BaseType!.FullName);
        Assert.NotNull(modType.GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic, null, System.Type.EmptyTypes, null));
    }

    [Fact]
    public void BepInExMetadataMatchesIdentityAndModdingApiVersion()
    {
        System.Type pluginType = ModAssembly.GetType("Blasphemous.QualityOfCvstodia.Main", true)!;
        IList<CustomAttributeData> attributes = pluginType.GetCustomAttributesData();

        CustomAttributeData plugin = FindAttribute(attributes, "BepInEx.BepInPlugin");
        Assert.Equal("Blasphemous.QualityOfCvstodia", (string)plugin.ConstructorArguments[0].Value!);
        Assert.Equal("Quality of Cvstodia", (string)plugin.ConstructorArguments[1].Value!);
        System.Type modInfoType = ModAssembly.GetType("Blasphemous.QualityOfCvstodia.ModInfo", true)!;
        string generatedVersion = GetConstant(modInfoType, "MOD_VERSION");
        Assert.False(string.IsNullOrWhiteSpace(generatedVersion));
        Assert.Equal(generatedVersion, (string)plugin.ConstructorArguments[2].Value!);

        CustomAttributeData dependency = FindAttribute(attributes, "BepInEx.BepInDependency");
        Assert.Equal("Blasphemous.ModdingAPI", (string)dependency.ConstructorArguments[0].Value!);
        Assert.Equal("3.0.1", (string)dependency.ConstructorArguments[1].Value!);
    }

    private static string GetConstant(System.Type type, string name)
    {
        FieldInfo? field = type.GetField(name, BindingFlags.Public | BindingFlags.Static);
        Assert.NotNull(field);
        return (string)field!.GetRawConstantValue()!;
    }

    private static CustomAttributeData FindAttribute(IList<CustomAttributeData> attributes, string typeName)
    {
        CustomAttributeData? match = null;
        foreach (CustomAttributeData attribute in attributes)
        {
            if (attribute.AttributeType.FullName == typeName)
            {
                match = attribute;
                break;
            }
        }

        Assert.NotNull(match);
        return match!;
    }
}
