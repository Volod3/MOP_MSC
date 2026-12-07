using HutongGames.PlayMaker;
using MOP.Items.Cases;

namespace MOP.FSM.Actions
{
internal class CustomSatsumaBumperDetach : FsmStateAction
{
	protected RearBumperBehaviour behaviour;

	public CustomSatsumaBumperDetach(RearBumperBehaviour behaviour)
	{
		this.behaviour = behaviour;
	}

	public override void OnEnter()
	{
		behaviour.OnDetach();
		((FsmStateAction)this).Finish();
	}
}
}
