using Blasphemous.QualityOfCvstodia.Components;
using Xunit;
using Policy = Blasphemous.QualityOfCvstodia.Components.RighteousRiposteEdgeRescuePolicy;

namespace Blasphemous.QualityOfCvstodia.Tests;

public sealed class RighteousRiposteEdgeRescuePolicyTests
{
    [Fact]
    public void FullyEligibleObservationApprovesRescue()
    {
        Policy.Observation observation = EligibleObservation();

        Assert.Equal(Policy.Decision.ApproveRescue, Policy.Decide(observation));
        Assert.Equal(Policy.Decision.ApproveRescue, Policy.Decide(observation));
    }

    [Fact]
    public void DisabledFixKeepsVanillaOutcome()
    {
        Policy.Observation observation = EligibleObservation(fixEnabled: false);

        Assert.Equal(Policy.Decision.KeepVanillaOutcome, Policy.Decide(observation));
    }

    [Fact]
    public void NonRighteousRiposteTriggerKeepsVanillaOutcome()
    {
        Policy.Observation observation = EligibleObservation(trigger: Policy.Trigger.Other);

        Assert.Equal(Policy.Decision.KeepVanillaOutcome, Policy.Decide(observation));
    }

    [Fact]
    public void NativelyNonExecutableTargetKeepsVanillaOutcome()
    {
        Policy.Observation observation = EligibleObservation(targetWasExecutable: false);

        Assert.Equal(Policy.Decision.KeepVanillaOutcome, Policy.Decide(observation));
    }

    [Fact]
    public void VanillaAcceptanceIsNeverChanged()
    {
        Policy.Observation observation = EligibleObservation(
            vanillaOutcome: Policy.VanillaOutcome.Accepted);

        Assert.Equal(Policy.Decision.KeepVanillaOutcome, Policy.Decide(observation));
    }

    [Fact]
    public void RejectionForAnotherReasonKeepsVanillaOutcome()
    {
        Policy.Observation observation = EligibleObservation(
            vanillaOutcome: Policy.VanillaOutcome.RejectedForAnotherReason);

        Assert.Equal(Policy.Decision.KeepVanillaOutcome, Policy.Decide(observation));
    }

    [Fact]
    public void NoPlatformSupportKeepsVanillaOutcome()
    {
        Policy.Observation observation = EligibleObservation(
            supportEvidence: Policy.SupportEvidence.None);

        Assert.Equal(Policy.Decision.KeepVanillaOutcome, Policy.Decide(observation));
    }

    [Fact]
    public void ExplicitNonExecutionPlatformKeepsVanillaOutcome()
    {
        Policy.Observation observation = EligibleObservation(
            supportEvidence: Policy.SupportEvidence.ExplicitNonExecutionPlatform);

        Assert.Equal(Policy.Decision.KeepVanillaOutcome, Policy.Decide(observation));
    }

    [Fact]
    public void AmbiguousConflictingOrMixedSupportKeepsVanillaOutcome()
    {
        Policy.Observation observation = EligibleObservation(
            supportEvidence: Policy.SupportEvidence.AmbiguousConflictingOrMixed);

        Assert.Equal(Policy.Decision.KeepVanillaOutcome, Policy.Decide(observation));
    }

    [Fact]
    public void AirborneOrFallingTargetKeepsVanillaOutcome()
    {
        Policy.Observation observation = EligibleObservation(targetIsAirborneOrFalling: true);

        Assert.Equal(Policy.Decision.KeepVanillaOutcome, Policy.Decide(observation));
    }

    [Fact]
    public void NullObservationKeepsVanillaOutcome()
    {
        Assert.Equal(Policy.Decision.KeepVanillaOutcome, Policy.Decide(null!));
    }

    [Fact]
    public void OnlyTheFullyEligibleCombinationApprovesRescue()
    {
        int approvals = 0;

        foreach (bool fixEnabled in new[] { false, true })
        {
            foreach (Policy.Trigger trigger in new[] { Policy.Trigger.Other, Policy.Trigger.RighteousRiposte })
            {
                foreach (bool targetWasExecutable in new[] { false, true })
                {
                    foreach (Policy.VanillaOutcome vanillaOutcome in new[]
                    {
                        Policy.VanillaOutcome.Accepted,
                        Policy.VanillaOutcome.RejectedBecausePrimarySupportProbeMissed,
                        Policy.VanillaOutcome.RejectedForAnotherReason
                    })
                    {
                        foreach (bool targetIsAirborneOrFalling in new[] { false, true })
                        {
                            foreach (Policy.SupportEvidence supportEvidence in new[]
                            {
                                Policy.SupportEvidence.None,
                                Policy.SupportEvidence.GenuinePermittedPlatform,
                                Policy.SupportEvidence.ExplicitNonExecutionPlatform,
                                Policy.SupportEvidence.AmbiguousConflictingOrMixed
                            })
                            {
                                Policy.Observation observation = new Policy.Observation(
                                    fixEnabled,
                                    trigger,
                                    targetWasExecutable,
                                    vanillaOutcome,
                                    targetIsAirborneOrFalling,
                                    supportEvidence);

                                bool expected = fixEnabled
                                    && trigger == Policy.Trigger.RighteousRiposte
                                    && targetWasExecutable
                                    && vanillaOutcome == Policy.VanillaOutcome.RejectedBecausePrimarySupportProbeMissed
                                    && !targetIsAirborneOrFalling
                                    && supportEvidence == Policy.SupportEvidence.GenuinePermittedPlatform;

                                Policy.Decision decision = Policy.Decide(observation);
                                Assert.Equal(
                                    expected ? Policy.Decision.ApproveRescue : Policy.Decision.KeepVanillaOutcome,
                                    decision);

                                if (decision == Policy.Decision.ApproveRescue)
                                {
                                    approvals++;
                                }
                            }
                        }
                    }
                }
            }
        }

        Assert.Equal(1, approvals);
    }

    private static Policy.Observation EligibleObservation(
        bool fixEnabled = true,
        Policy.Trigger trigger = Policy.Trigger.RighteousRiposte,
        bool targetWasExecutable = true,
        Policy.VanillaOutcome vanillaOutcome = Policy.VanillaOutcome.RejectedBecausePrimarySupportProbeMissed,
        bool targetIsAirborneOrFalling = false,
        Policy.SupportEvidence supportEvidence = Policy.SupportEvidence.GenuinePermittedPlatform)
    {
        return new Policy.Observation(
            fixEnabled,
            trigger,
            targetWasExecutable,
            vanillaOutcome,
            targetIsAirborneOrFalling,
            supportEvidence);
    }
}
