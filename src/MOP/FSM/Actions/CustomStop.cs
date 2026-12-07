using HutongGames.PlayMaker;

namespace MOP.FSM.Actions
{
public class CustomStop : FsmStateAction
{
	public override void OnEnter()
	{
		((FsmStateAction)this).Fsm.Event("FINISHED");
		((FsmStateAction)this).Finish();
	}
}
}
