using UnityEngine;

namespace MOP.Helpers
{
internal class ItemAntiClip : MonoBehaviour
{
	private void Start()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		BoxCollider obj = ((Component)this).gameObject.AddComponent<BoxCollider>();
		((Collider)obj).isTrigger = true;
		obj.size = new Vector3(5.35f, 5f, 5f);
	}

	private void OnTriggerEnter(Collider other)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (((Component)other).gameObject.tag == "PART")
		{
			Vector3 position = ((Component)other).gameObject.transform.position + Vector3.up;
			((Component)other).gameObject.transform.position = position;
		}
	}
}
}
