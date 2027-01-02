using System;

namespace Blasphemous.QualityOfCvstodia;

internal interface ITizonaDamageArea
{
    bool IsDead { get; }

    void RestoreCollider();
}

internal sealed class TizonaFreezeFix
{
    private readonly Action registerPostfix;
    private bool isInstalled;

    internal TizonaFreezeFix(Action registerPostfix)
    {
        this.registerPostfix = registerPostfix ?? throw new ArgumentNullException(nameof(registerPostfix));
    }

    internal void Install(bool enabled)
    {
        if (!enabled || isInstalled)
        {
            return;
        }

        isInstalled = true;
        registerPostfix();
    }

    internal void AfterDamage(ITizonaDamageArea damageArea)
    {
        if (!damageArea.IsDead)
        {
            damageArea.RestoreCollider();
        }
    }
}
