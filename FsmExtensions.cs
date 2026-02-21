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