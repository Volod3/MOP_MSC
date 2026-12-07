using HutongGames.PlayMaker;

namespace MOP.FSM.Actions
{
internal class CustomAddItemBehaviour : FsmStateAction
{
	private FsmGameObject go;

	public CustomAddItemBehaviour(FsmGameObject go)
	{
		this.go = go;
	}

	public override void OnEnter()
	{
		go.Value.AddComponent<DelayedItemBehaviour>();
	}
}
}
