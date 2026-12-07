using UnityEngine;

namespace MOP.Items.Cases
{
internal class ThrowableJunkBehaviour : MonoBehaviour
{
	private void Start()
	{
		if (MOP.DestroyEmptyBottles.GetValue())
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
			return;
		}
		((Component)this).gameObject.AddComponent<ItemBehaviour>();
		((Behaviour)this).enabled = false;
	}
}
}
