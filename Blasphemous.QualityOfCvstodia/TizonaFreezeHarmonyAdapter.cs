using Gameplay.GameControllers.Enemies.GhostKnight;
using Gameplay.GameControllers.Enemies.GhostKnight.AI;
using HarmonyLib;
using System;
using System.Reflection;

namespace Blasphemous.QualityOfCvstodia;

internal static class TizonaFreezeHarmonyAdapter
{
    private const string HarmonyId = "Blasphemous.QualityOfCvstodia.TizonaFreeze";
    private static readonly TizonaFreezeFix Fix = new(RegisterPostfix);

    internal static void Install(bool enabled)
    {
        Fix.Install(enabled);
    }

    private static void RegisterPostfix()
    {
        MethodInfo damage = AccessTools.Method(typeof(GhostKnightBehaviour), nameof(GhostKnightBehaviour.Damage), Type.EmptyTypes);
        if (damage == null)
        {
            throw new MissingMethodException(typeof(GhostKnightBehaviour).FullName, nameof(GhostKnightBehaviour.Damage));
        }

        new Harmony(HarmonyId).Patch(
            damage,
            postfix: new HarmonyMethod(typeof(TizonaFreezeHarmonyAdapter), nameof(DamagePostfix)));
    }

    private static void DamagePostfix(GhostKnightBehaviour __instance)
    {
        GhostKnight knight = __instance.GetComponent<GhostKnight>();
        if (knight == null)
        {
            return;
        }

        Fix.AfterDamage(new GhostKnightDamageArea(knight));
    }

    private sealed class GhostKnightDamageArea : ITizonaDamageArea
    {
        private readonly GhostKnight knight;

        internal GhostKnightDamageArea(GhostKnight knight)
        {
            this.knight = knight;
        }

        public bool IsDead => knight.Dead;

        public void RestoreCollider()
        {
            knight.EntityDamageArea.DamageAreaCollider.enabled = true;
        }
    }
}
