using MOP.Common;
using UnityEngine;

namespace MOP.Items.Helpers
{
internal class ShopModItemSpawnCheck : MonoBehaviour
{
	private readonly string[] items = new string[3] { "cd case(itemy)", "CD Rack(itemy)", "cd(itemy)" };

	public ShopModItemSpawnCheck()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).gameObject.layer = 2;
		BoxCollider obj = ((Component)this).gameObject.AddComponent<BoxCollider>();
		((Collider)obj).isTrigger = true;
		obj.size = new Vector3(2f, 2f, 2f);
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!((Object)((Component)other).gameObject).name.ContainsAny(items) || !((Object)(object)((Component)other).gameObject.GetComponent<ItemBehaviour>() == (Object)null))
		{
			return;
		}
		((Component)other).gameObject.AddComponent<ItemBehaviour>();
		GameObject gameObject = ((Component)other).gameObject;
		if (!(((Object)gameObject).name == "cd case(itemy)"))
		{
			return;
		}
		Transform[] componentsInChildren = gameObject.GetComponentsInChildren<Transform>(true);
		foreach (Transform val in componentsInChildren)
		{
			if (((Object)((Component)val).gameObject).name == "cd(itemy)")
			{
				((Component)val).gameObject.AddComponent<ItemBehaviour>();
			}
		}
	}
}
}
