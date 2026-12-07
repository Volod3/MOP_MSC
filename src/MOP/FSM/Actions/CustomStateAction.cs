using System;
using HutongGames.PlayMaker;

namespace MOP.FSM.Actions
{
internal class CustomStateAction : FsmStateAction
{
	private Action action;

	public CustomStateAction(Action action)
	{
		this.action = action;
	}

	public override void OnEnter()
	{
		action?.Invoke();
		((FsmStateAction)this).Finish();
	}
}
}
