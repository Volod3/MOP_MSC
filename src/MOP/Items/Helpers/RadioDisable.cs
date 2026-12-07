using UnityEngine;

namespace MOP.Items.Helpers
{
internal class RadioDisable : MonoBehaviour
{
	private ItemBehaviour item;

	private bool dontAct;

	private void Awake()
	{
		item = ((Component)((Component)this).transform.parent).gameObject.GetComponent<ItemBehaviour>();
		if ((item != null))
		{
			dontAct = item.DontDisable;
		}
	}

	private void OnEnable()
	{
		if ((item != null) && !dontAct)
		{
			item.DontDisable = true;
		}
	}

	private void OnDisable()
	{
		if ((item != null) && !dontAct)
		{
			item.DontDisable = false;
		}
	}
}
}
