using System.Collections;
using MOP.Items;
using UnityEngine;

namespace MOP.FSM.Actions
{
internal class DelayedItemBehaviour : MonoBehaviour
{
	private void Start()
	{
		((MonoBehaviour)this).StartCoroutine(DelayAdd());
	}

	private IEnumerator DelayAdd()
	{
		int i = 0;
		while (i < 60)
		{
			yield return null;
			int num = i + 1;
			i = num;
		}
		((Component)this).gameObject.AddComponent<ItemBehaviour>();
		Object.Destroy((Object)(object)this);
	}
}
}
