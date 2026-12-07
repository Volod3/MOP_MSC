using UnityEngine;

namespace MOP.Vehicles.Managers
{
internal class HingeManager : MonoBehaviour
{
	private Quaternion initialLocalRotation;

	private Vector3 initialLocalPosition;

	private Quaternion localRotationOnDisable;

	private Vector3 localPositionOnDisable;

	private bool hasDisabled;

	private void Awake()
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
