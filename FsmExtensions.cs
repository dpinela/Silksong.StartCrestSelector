using PM = HutongGames.PlayMaker;
using static Silksong.FsmUtil.FsmUtil;

namespace Silksong.StartCrestSelector;

internal static class FsmExtensions
{
    public static PM.FsmState MustGetState(this PlayMakerFSM fsm, string name)
    {
        var state = fsm.GetState(name);
        if (state == null)
        {
            throw new System.InvalidOperationException($"FSM {fsm.FsmName} does not have a state {name}");
        }
        return state;
    }

    private static int IndexFirstActionMatching(this PM.FsmState state, System.Func<PM.FsmStateAction, bool> predicate)
    {
        var n = state.actions.Length;
        for (var i = 0; i < n; i++)
        {
            if (predicate(state.actions[i]))
            {
                return i;
            }
        }
        return -1;
    }

    public static int IndexFirstActionOfType<T>(this PM.FsmState state)
        where T : PM.FsmStateAction
        => state.IndexFirstActionMatching(act => act is T);

    public static void RemoveLastActionMatching(this PM.FsmState state, System.Func<PM.FsmStateAction, bool> predicate)
    {
        var n = state.actions.Length;
        for (var i = n - 1; i >= 0; i--)
        {
            if (predicate(state.actions[i]))
            {
                state.RemoveAction(i);
                return;
            }
        }
    }
}