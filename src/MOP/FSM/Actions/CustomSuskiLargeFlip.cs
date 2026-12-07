using HutongGames.PlayMaker;

namespace MOP.FSM.Actions
{
public class CustomSuskiLargeFlip : FsmStateAction
{
	public override void OnEnter()
	{
		Hypervisor.Instance.DelayedPreSave();
		((FsmStateAction)this).Finish();
	}
}
}
