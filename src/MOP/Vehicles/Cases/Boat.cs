using MOP.Common.Enumerations;
using MOP.LOD;
using MOP.Rules;
using MOP.Rules.Types;
using UnityEngine;

namespace MOP.Vehicles.Cases
{
internal class Boat : Vehicle
{
	private Transform collidersParent;

	public Boat(string gameObject)
		: base(gameObject)
	{
		vehicleType = VehiclesTypes.Boat;
		Toggle = ToggleActive;
		((Component)base.transform.Find("GFX/Motor/Pivot/FuelTank")).gameObject.GetComponent<PlayMakerFSM>().Fsm.RestartOnEnable = false;
		rb = base.gameObject.GetComponent<Rigidbody>();
		IgnoreRule ignoreRule = RulesManager.Instance.GetList<IgnoreRule>().Find((IgnoreRule v) => v.ObjectName == ((Object)base.gameObject).name);
		if (ignoreRule != null)
		{
			if (ignoreRule.TotalIgnore)
			{
				IsActive = false;
				return;
			}
			Toggle = ToggleBoatPhysics;
		}
		dummyCar = new LodObject(base.gameObject);
	}

	internal override void ToggleActive(bool enabled)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)base.gameObject == (Object)null) && base.gameObject.activeSelf != enabled && IsActive)
		{
			if (!enabled)
			{
				MoveNonDisableableObjects(temporaryParent);
				colliders.parent = temporaryParent;
				dummyCar?.ToggleActive(enabled: true, base.transform);
			}
			base.gameObject.SetActive(enabled);
			if (enabled)
			{
				MoveNonDisableableObjects(null);
				colliders.parent = collidersParent;
				colliders.localPosition = colliderPosition;
			}
		}
	}

	private void ToggleBoatPhysics(bool enabled)
	{
		if (!((Object)(object)base.gameObject == (Object)null) && rb.detectCollisions != enabled && IsActive)
		{
			rb.detectCollisions = enabled;
			rb.isKinematic = !enabled;
		}
	}

	public override void ToggleUnityCar(bool enabled)
	{
	}

	public override void ForceToggleUnityCar(bool enabled)
	{
	}

	protected override void LoadCarElements()
	{
	}

	protected override void LoadColliders()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		colliders = base.transform.Find("GFX/Colliders");
		colliderPosition = colliders.localPosition;
		collidersParent = colliders.parent;
	}
}
}
