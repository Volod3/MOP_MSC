using HutongGames.PlayMaker;
using MOP.Items;
using UnityEngine;

namespace MOP.FSM.Actions
{
internal class CustomCreateObject : FsmStateAction
{
	private GameObject parent;

	protected GameObject prefab;

	protected GameObject newObject;

	public CustomCreateObject(GameObject parent, GameObject prefab)
	{
		this.parent = parent;
		this.prefab = prefab;
	}

	public override void OnEnter()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		newObject = Object.Instantiate<GameObject>(prefab);
		newObject.transform.position = parent.transform.position;
		((Object)newObject).name = ((Object)newObject).name.Replace("(Clone)(Clone)", "(Clone)");
		newObject.SetActive(true);
		newObject.AddComponent<ItemBehaviour>();
	}
}
}
