using MOP.Common.Enumerations;
using MOP.FSM;
using MOP.Managers;
using MOP.Vehicles.Managers;
using UnityEngine;

namespace MOP.Vehicles.Cases
{
internal class Kekmet : Vehicle
{
	private readonly Flatbed flatbed;

	public Kekmet(string gameObjectName)
		: base(gameObjectName)
	{
		vehicleType = VehiclesTypes.Kekmet;
		flatbed = VehicleManager.Instance.GetVehicle(VehiclesTypes.Flatbed) as Flatbed;
		((Component)base.transform.Find("Dashboard/HourMeter")).gameObject.GetComponent<PlayMakerFSM>().Fsm.RestartOnEnable = false;
		base.gameObject.AddComponent<KekmetHandThrottle>();
		base.transform.Find("Trailer/Hook").GetPlayMaker("Distance").Fsm.RestartOnEnable = false;
	}

	internal override void ToggleActive(bool enabled)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)base.gameObject == (Object)null) && base.gameObject.activeSelf != enabled && IsActive)
		{
			flatbed.IsAttached = FsmManager.IsTrailerAttached();
			if (!enabled)
			{
				MoveNonDisableableObjects(temporaryParent);
				base.Position = base.transform.localPosition;
				base.Rotation = base.transform.localRotation;
				colliders.parent = temporaryParent;
			}
			base.gameObject.SetActive(enabled);
			if (flatbed.IsAttached)
			{
				flatbed.ToggleByKekmet(enabled);
			}
			if (enabled)
			{
				MoveNonDisableableObjects(null);
				colliders.parent = base.transform;
				colliders.localPosition = colliderPosition;
			}
		}
	}

	protected override void DisableHooksResetting()
	{
		Transform val = base.transform.Find("Frontloader/ArmPivot/Arm/LoaderPivot/Loader/RopePoint/HookFront");
		Transform val2 = base.transform.Find("HookRear");
		if ((Object)(object)val != (Object)null)
		{
			fsmHookFront = ((Component)val).GetComponent<PlayMakerFSM>();
			if (fsmHookFront != null) fsmHookFront.Fsm.RestartOnEnable = false;
		}
		if ((Object)(object)val2 != (Object)null)
		{
			fsmHookRear = ((Component)val2).GetComponent<PlayMakerFSM>();
			if (fsmHookRear != null) fsmHookRear.Fsm.RestartOnEnable = false;
		}
	}
}
}
