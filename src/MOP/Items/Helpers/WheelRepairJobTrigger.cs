using System.Collections;
using UnityEngine;

namespace MOP.Items.Helpers
{
internal class WheelRepairJobTrigger : MonoBehaviour
{
	private bool isTriggerLoaded;

	private void Start()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		BoxCollider obj = ((Component)this).gameObject.AddComponent<BoxCollider>();
		((Collider)obj).isTrigger = true;
		obj.size = new Vector3(6f, 5f, 8f);
		((MonoBehaviour)this).StartCoroutine(InitializeRoutine());
	}

	private IEnumerator InitializeRoutine()
	{
		yield return (object)new WaitForSeconds(2f);
		isTriggerLoaded = true;
	}

	private void SetBehaviour(GameObject g, bool enabled)
	{
		ItemBehaviour component = g.gameObject.GetComponent<ItemBehaviour>();
		if ((Object)(object)component != (Object)null)
		{
			component.DontDisable = enabled;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (((Object)((Component)other).gameObject).name.StartsWith("wheel_"))
		{
			SetBehaviour(((Component)other).gameObject, enabled: true);
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (!isTriggerLoaded && ((Object)((Component)other).gameObject).name.StartsWith("wheel_"))
		{
			SetBehaviour(((Component)other).gameObject, enabled: true);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (((Object)((Component)other).gameObject).name.StartsWith("wheel_"))
		{
			SetBehaviour(((Component)other).gameObject, enabled: false);
		}
	}
}
}
