using System.Linq;
using HutongGames.PlayMaker;
using MOP.Items;
using MSCLoader;
using UnityEngine;

namespace MOP.FSM.Actions
{
internal class CustomPackageHandler : FsmStateAction
{
	private Transform[] items;

	public CustomPackageHandler(GameObject gm)
	{
		Transform parts = gm.transform.Find("Parts");
		items = (from t in ((Component)parts).GetComponentsInChildren<Transform>(true)
			where (Object)(object)t.parent == (Object)(object)parts
			select t).ToArray();
		ModConsole.Log(string.Join(", ", items.Select((Transform g) => ((Object)g).name).ToArray()));
	}

	public override void OnEnter()
	{
		for (int i = 0; i < items.Length; i++)
		{
			((Component)items[i]).gameObject.SetActive(true);
			((Component)items[i]).gameObject.AddComponent<ItemBehaviour>();
			((Component)items[i]).gameObject.SetActive(false);
		}
		((FsmStateAction)this).Finish();
	}
}
}
