using System.Collections;
using System.Linq;
using MOP.Common.Enumerations;
using MOP.Managers;
using UnityEngine;

namespace MOP.Vehicles.Managers.SatsumaManagers
{
internal class SatsumaTriggerFixer : MonoBehaviour
{
	private static SatsumaTriggerFixer instance;

	public static SatsumaTriggerFixer Instance => instance;

	private void Awake()
	{
		instance = this;
		Transform parent = VehicleManager.Instance.GetVehicle(VehiclesTypes.Satsuma).transform.Find("Body");
		Transform transform = GameObject.Find("block(Clone)").transform;
		AddTriggerToChildren(parent);
		AddTriggerToChildren(transform);
	}

	private void AddTriggerToChildren(Transform parent)
	{
		foreach (Transform item in from g in ((Component)parent).GetComponentsInChildren<Transform>()
			where ((Object)((Component)g).gameObject).name.ToLower().StartsWith("trigger_")
			select g)
		{
			if ((Object)(object)((Component)item).GetComponent<PlayMakerFSM>() != (Object)null)
			{
				((Component)item).gameObject.AddComponent<SatsumaTrigger>();
			}
		}
	}

	internal void Check(SatsumaTrigger trigger)
	{
		if ((Object)(object)trigger == (Object)null)
		{
			return;
		}
		try
		{
			((MonoBehaviour)this).StartCoroutine(CheckTriggerChild(trigger));
		}
		catch
		{
		}
	}

	private IEnumerator CheckTriggerChild(SatsumaTrigger trigger)
	{
		yield return (object)new WaitForSeconds(2f);
		if (trigger.Pivot.childCount == 0)
		{
			((Component)trigger).gameObject.SetActive(true);
		}
	}
}
}
