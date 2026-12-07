using System;
using MOP.Common;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MOP.Vehicles.Managers.SatsumaManagers
{
internal class SatsumaTrigger : MonoBehaviour
{
	private Transform pivot;

	public Transform Pivot => pivot;

	private void Awake()
	{
		try
		{
			PlayMakerFSM component = ((Component)this).GetComponent<PlayMakerFSM>();
			if ((Object)(object)component == (Object)null)
			{
				Object.Destroy((Object)(object)this);
				return;
			}
			GameObject value = component.FsmVariables.GetFsmGameObject("Parent").Value;
			if ((Object)(object)value == (Object)null)
			{
				Object.Destroy((Object)(object)this);
			}
			else
			{
				pivot = value.transform;
			}
		}
		catch (Exception ex)
		{
			ExceptionManager.New(ex, isCritical: false, ((Component)this).gameObject.Path());
		}
	}

	private void OnDisable()
	{
		if ((Object)(object)pivot != (Object)null)
		{
			SatsumaTriggerFixer.Instance.Check(this);
		}
	}
}
}
