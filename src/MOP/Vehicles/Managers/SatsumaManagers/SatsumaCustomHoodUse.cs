using System;
using MSCLoader;
using UnityEngine;
using MOP.FSM.Actions;
using MOP.FSM;
using Object = UnityEngine.Object;

namespace MOP.Vehicles.Managers.SatsumaManagers
{
internal class SatsumaCustomHoodUse : MonoBehaviour
{
	public bool isActive;

	public bool isHoodOpen;

	private PlayMakerFSM useFsm;

	private void Start()
	{
		((Component)this).gameObject.FsmInject("State 2", (Action)delegate
		{
			isActive = true;
		});
		((Component)this).gameObject.FsmInject("Mouse off", (Action)delegate
		{
			isActive = false;
		});
		((Component)this).gameObject.FsmInject("Open hood 2", (Action)delegate
		{
			isHoodOpen = true;
		});
		((Component)this).gameObject.FsmInject("Close hood 2", (Action)delegate
		{
			isHoodOpen = false;
		});
		useFsm = PlayMakerExtensions.GetPlayMaker(((Component)this).gameObject, "Use");
	}

	private void FixedUpdate()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (IsHoodAttached() && (isHoodOpen || isActive) && ((Component)this).transform.localEulerAngles.x > 340f)
		{
			useFsm.SendEvent("CLOSE");
		}
	}

	private void OnEnable()
	{
		isHoodOpen = false;
		isActive = false;
	}

	private bool IsHoodAttached()
	{
		if ((Object)(object)((Component)this).transform.parent == (Object)null)
		{
			return false;
		}
		return ((Object)((Component)((Component)this).transform.parent).gameObject).name == "pivot_hood";
	}
}
}
