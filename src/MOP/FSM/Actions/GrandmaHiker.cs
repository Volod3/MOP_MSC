using HutongGames.PlayMaker;
using UnityEngine;

namespace MOP.FSM.Actions
{
internal class GrandmaHiker : FsmStateAction
{
	private Animator animator;

	private bool toEnable;

	public GrandmaHiker(GameObject skeleton, bool toEnable)
	{
		animator = skeleton.GetComponent<Animator>();
		this.toEnable = toEnable;
	}

	public override void OnEnter()
	{
		((Behaviour)animator).enabled = toEnable;
	}
}
}
