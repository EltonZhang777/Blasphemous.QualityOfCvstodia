using Gameplay.UI.Others.MenuLogic;
using System.Collections.Generic;

namespace Blasphemous.QualityOfCvstodia.Components;

internal sealed class PickupTutorialBypassState
{
    internal bool IsItemPickupPending { get; set; }

    internal bool CallerRequestedBlocking { get; set; }

    internal string BypassTutorialId { get; set; }
}

internal static class PickupTutorialBypassContext
{
    private static readonly Dictionary<PopUpWidget, PickupTutorialBypassState> States = new();

    internal static PickupTutorialBypassState GetState(PopUpWidget instance)
    {
        lock (States)
        {
            if (!States.TryGetValue(instance, out PickupTutorialBypassState state))
            {
                state = new PickupTutorialBypassState();
                States.Add(instance, state);
            }

            return state;
        }
    }

    internal static void Remove(PopUpWidget instance)
    {
        lock (States)
        {
            States.Remove(instance);
        }
    }
}
