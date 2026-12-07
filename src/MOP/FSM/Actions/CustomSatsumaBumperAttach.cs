using HutongGames.PlayMaker;
using MOP.Items.Cases;

namespace MOP.FSM.Actions
{
internal class CustomSatsumaBumperAttach : CustomSatsumaBumperDetach
{
	public CustomSatsumaBumperAttach(RearBumperBehaviour behaviour)
		: base(behaviour)
	{
	}

	public override void OnEnter()
	{
		behaviour.OnAttach();
		((FsmStateAction)this).Finish();
	}
}
}
