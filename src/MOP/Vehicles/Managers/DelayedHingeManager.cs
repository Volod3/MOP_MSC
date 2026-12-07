using System;
using System.Collections;
using MSCLoader;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MOP.Vehicles.Managers
{
internal class DelayedHingeManager : MonoBehaviour
{
	private Quaternion initialLocalRotation;

	private Vector3 initialLocalPosition;

	private Quaternion localRotationOnDisable;

	private Vector3 localPositionOnDisable;

	private bool hasDisabled;

	private bool initialHookDone;

	private void Awake()
	{
		((MonoBehaviour)this).StartCoroutine(InitializationRoutine());
	}

	private IEnumerator InitializationRoutine(bool noDelay = false)
	{
		if (noDelay)
		{
			yield return null;
		}
		else
		{
			yield return (object)new WaitForSeconds(2f);
		}
		initialLocalRotation = ((Component)this).transform.localRotation;
		initialLocalPosition = ((Component)this).transform.localPosition;
		if (!initialHookDone)
		{
			((Component)GameObject.Find("SATSUMA(557kg, 248)").transform.Find("Body/trigger_hood")).gameObject.FsmInject("Assemble 2", (Action)UpdateInitialRotation);
			initialHookDone = true;
		}
	}

	private void OnDisable()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (IsAttachedToVehicle())
		{
			localRotationOnDisable = ((Component)this).transform.localRotation;
			((Component)this).transform.localRotation = initialLocalRotation;
			localPositionOnDisable = ((Component)this).transform.localPosition;
			((Component)this).transform.localPosition = initialLocalPosition;
			hasDisabled = true;
		}
	}

	private void Update()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (IsAttachedToVehicle() && hasDisabled)
		{
			hasDisabled = false;
			((Component)this).transform.localRotation = localRotationOnDisable;
			((Component)this).transform.localPosition = localPositionOnDisable;
		}
	}

	private void UpdateInitialRotation()
	{
		((MonoBehaviour)this).StartCoroutine(InitializationRoutine(noDelay: true));
	}

	private void OnEnable()
	{
		while (((Component)this).gameObject.GetComponents<FixedJoint>().Length > 1)
		{
			((Joint)((Component)this).gameObject.GetComponent<FixedJoint>()).breakForce = 0f;
		}
	}

	protected bool IsAttachedToVehicle()
	{
		Transform root = ((Component)this).transform.root;
		if ((Object)(object)root == (Object)null)
		{
			return false;
		}
		return ((Object)((Component)root).gameObject).name != "CARPARTS";
	}
}
}
