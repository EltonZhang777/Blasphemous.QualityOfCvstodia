namespace Blasphemous.QualityOfCvstodia.Components;

internal static class RighteousRiposteEdgeRescuePolicy
{
    internal enum Trigger
    {
        Other,
        RighteousRiposte
    }

    internal enum VanillaOutcome
    {
        Accepted,
        RejectedBecausePrimarySupportProbeMissed,
        RejectedForAnotherReason
    }

    internal enum SupportEvidence
    {
        None,
        GenuinePermittedPlatform,
        ExplicitNonExecutionPlatform,
        AmbiguousConflictingOrMixed
    }

    internal enum Decision
    {
        KeepVanillaOutcome,
        ApproveRescue
    }

    internal sealed class Observation
    {
        internal bool FixEnabled { get; }

        internal Trigger Trigger { get; }

        internal bool TargetWasExecutable { get; }

        internal VanillaOutcome VanillaOutcome { get; }

        internal bool TargetIsAirborneOrFalling { get; }

        internal SupportEvidence SupportEvidence { get; }

        internal Observation(
            bool fixEnabled,
            Trigger trigger,
            bool targetWasExecutable,
            VanillaOutcome vanillaOutcome,
            bool targetIsAirborneOrFalling,
            SupportEvidence supportEvidence)
        {
            FixEnabled = fixEnabled;
            Trigger = trigger;
            TargetWasExecutable = targetWasExecutable;
            VanillaOutcome = vanillaOutcome;
            TargetIsAirborneOrFalling = targetIsAirborneOrFalling;
            SupportEvidence = supportEvidence;
        }
    }

    internal static Decision Decide(Observation observation)
    {
        if (observation is null)
        {
            return Decision.KeepVanillaOutcome;
        }

        bool rescueApproved = observation.FixEnabled
            && observation.Trigger == Trigger.RighteousRiposte
            && observation.TargetWasExecutable
            && observation.VanillaOutcome == VanillaOutcome.RejectedBecausePrimarySupportProbeMissed
            && !observation.TargetIsAirborneOrFalling
            && observation.SupportEvidence == SupportEvidence.GenuinePermittedPlatform;

        return rescueApproved ? Decision.ApproveRescue : Decision.KeepVanillaOutcome;
    }
}
