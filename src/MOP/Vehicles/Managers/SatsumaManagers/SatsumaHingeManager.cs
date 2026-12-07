using System.Collections;
using MOP.Vehicles.Cases;
using UnityEngine;

namespace MOP.Vehicles.Managers.SatsumaManagers
{
internal class SatsumaHingeManager : MonoBehaviour
{
	private Quaternion initialLocalRotation;

	private Vector3 initialLocalPosition;

	private Quaternion localRotationOnDisable;

	private Vector3 localPositionOnDisable;

	private bool isDisabeld;

	private bool isAssembled;

	private void Awake()
	{
		GetDefaultPosition();
		isAssembled = IsAssembledToTheCar();
	}

	private void GetDefaultPosition()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		initialLocalRotation = ((Component)this).transform.localRotation;
		initialLocalPosition = ((Component)this).transform.localPosition;
	}

	private void OnDisable()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (isAssembled)
		{
			localRotationOnDisable = ((Component)this).transform.localRotation;
			((Component)this).transform.localRotation = initialLocalRotation;
			localPositionOnDisable = ((Component)this).transform.localPosition;
			((Component)this).transform.localPosition = initialLocalPosition;
			isDisabeld = true;
		}
	}

	private void OnEnable()
	{
		((MonoBehaviour)this).StartCoroutine(HingeFix());
	}

	private void Update()
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (!IsAssembledToTheCar() && isAssembled)
		{
			isAssembled = false;
		}
		if (IsAssembledToTheCar() && ((Object)((Component)((Component)this).transform.parent).gameObject).name != "ItemPivot" && !isAssembled)
		{
			GetDefaultPosition();
			isAssembled = true;
		}
		if (isAssembled && isDisabeld)
		{
			isDisabeld = false;
			((Component)this).transform.localRotation = localRotationOnDisable;
			((Component)this).transform.localPosition = localPositionOnDisable;
		}
	}

	private bool IsAssembledToTheCar()
	{
		if ((Object)(object)((Component)this).transform.root != (Object)null)
		{
			return (Object)(object)((Component)this).transform.root == (Object)(object)Satsuma.Instance.transform;
		}
		return false;
	}

	private IEnumerator HingeFix()
	{
		yield return (object)new WaitForSeconds(1f);
		FixedJoint[] components = ((Component)this).gameObject.GetComponents<FixedJoint>();
		HingeJoint[] components2 = ((Component)this).gameObject.GetComponents<HingeJoint>();
		while (components.Length > 1)
		{
			Object.Destroy((Object)(object)components[0]);
		}
		while (components2.Length > 1)
		{
			Object.Destroy((Object)(object)components2[0]);
		}
	}
}
}
