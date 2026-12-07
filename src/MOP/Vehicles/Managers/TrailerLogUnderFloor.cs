using MOP.Common;
using UnityEngine;

namespace MOP.Vehicles.Managers
{
internal class TrailerLogUnderFloor : MonoBehaviour
{
	private readonly GameObject log;

	private readonly Transform flatbed;

	public TrailerLogUnderFloor()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		flatbed = ((Component)this).transform.parent;
		log = ((Component)flatbed.Find("Log")).gameObject;
		((Component)this).transform.localPosition = new Vector3(0f, 0.5f, 3.3f);
		BoxCollider obj = ((Component)this).gameObject.AddComponent<BoxCollider>();
		((Collider)obj).isTrigger = true;
		obj.size = new Vector3(0.5f, 0.7f, 0.5f);
	}

	private void OnTriggerStay(Collider other)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (log.activeSelf && ((Object)((Component)((Component)other).gameObject.transform.root).gameObject).name.EqualsAny("MAP", "YARD"))
		{
			Vector3 localEulerAngles = flatbed.localEulerAngles;
			localEulerAngles.x = 0f;
			flatbed.localEulerAngles = localEulerAngles;
		}
	}
}
}
