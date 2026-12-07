using MOP.Common.Enumerations;
using MOP.FSM;
using MOP.Vehicles.Managers;
using UnityEngine;

namespace MOP.Vehicles.Cases
{
internal class Flatbed : Vehicle
{
	public bool IsAttached { get; set; }

	public Flatbed(string gameObjectName)
		: base(gameObjectName)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		vehicleType = VehiclesTypes.Flatbed;
		((Component)base.transform.Find("Bed/LogTrigger")).gameObject.GetComponent<PlayMakerFSM>().Fsm.RestartOnEnable = false;
		GameObject val = new GameObject("MOP_TrailerLogUnderFloorFix");
		val.transform.parent = base.gameObject.transform;
		val.AddComponent<TrailerLogUnderFloor>();
		PlayMakerFSM playMaker = base.gameObject.GetPlayMaker("Detach");
		playMaker.Fsm.RestartOnEnable = false;
		Object.Destroy((Object)(object)playMaker.FsmVariables.GetFsmGameObject("DetachPivot").Value.gameObject.GetComponent<FixedJoint>());
	}

	internal override void ToggleActive(bool enabled)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (!IsAttached && !((Object)(object)base.gameObject == (Object)null) && base.gameObject.activeSelf != enabled && IsActive)
		{
			if (!enabled)
			{
				MoveNonDisableableObjects(temporaryParent);
				base.Position = base.transform.localPosition;
				base.Rotation = base.transform.localRotation;
			}
			base.gameObject.SetActive(enabled);
			if (enabled)
			{
				MoveNonDisableableObjects(null);
			}
		}
	}

	public void ToggleByKekmet(bool enabled)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		if (!enabled)
		{
			MoveNonDisableableObjects(temporaryParent);
			base.Position = base.transform.localPosition;
			base.Rotation = base.transform.localRotation;
			colliders.parent = temporaryParent;
		}
		base.gameObject.SetActive(enabled);
		if (enabled)
		{
			MoveNonDisableableObjects(null);
			colliders.parent = base.transform;
			colliders.localPosition = colliderPosition;
		}
	}
}
}
