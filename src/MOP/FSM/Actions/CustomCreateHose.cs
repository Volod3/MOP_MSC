using MOP.Items;
using MOP.Managers;
using UnityEngine;

namespace MOP.FSM.Actions
{
internal class CustomCreateHose : CustomCreateObject
{
	public CustomCreateHose(GameObject parent, GameObject prefab)
		: base(parent, prefab)
	{
		GameObject val = Object.Instantiate<GameObject>(prefab);
		((Object)val).name = ((Object)val).name.Replace("(Clone)(Clone)", "(Clone)");
		base.prefab = val;
		Object.Destroy((Object)(object)base.prefab.GetComponent<ItemBehaviour>());
		base.prefab.SetActive(false);
	}

	public override void OnEnter()
	{
		base.OnEnter();
		ItemsManager.Instance.SetCurrentRadiatorHose(newObject);
	}
}
}
