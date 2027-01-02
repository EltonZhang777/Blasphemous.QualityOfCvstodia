using Blasphemous.QualityOfCvstodia;
using System;
using Xunit;

namespace Blasphemous.QualityOfCvstodia.Tests;

public sealed class TizonaFreezeFixTests
{
    [Fact]
    public void EnabledInstallationRequestsRegistrationExactlyOnce()
    {
        int registrationCount = 0;
        TizonaFreezeFix fix = new(() => registrationCount++);

        fix.Install(true);
        fix.Install(true);

        Assert.Equal(1, registrationCount);
    }

    [Fact]
    public void DisabledInstallationNeverRequestsRegistration()
    {
        int registrationCount = 0;
        TizonaFreezeFix fix = new(() => registrationCount++);

        fix.Install(false);

        Assert.Equal(0, registrationCount);
    }

    [Fact]
    public void LivingEnemyRequestsDamageAreaRestorationExactlyOnce()
    {
        RecordingDamageArea enemy = new() { IsDead = false };
        TizonaFreezeFix fix = new(() => { });

        fix.AfterDamage(enemy);

        Assert.Equal(1, enemy.RestorationCount);
    }

    [Fact]
    public void DeadEnemyNeverRequestsDamageAreaRestoration()
    {
        RecordingDamageArea enemy = new() { IsDead = true };
        TizonaFreezeFix fix = new(() => { });

        fix.AfterDamage(enemy);

        Assert.Equal(0, enemy.RestorationCount);
    }

    private sealed class RecordingDamageArea : ITizonaDamageArea
    {
        public bool IsDead { get; set; }

        public int RestorationCount { get; private set; }

        public void RestoreCollider()
        {
            RestorationCount++;
        }
    }
}
