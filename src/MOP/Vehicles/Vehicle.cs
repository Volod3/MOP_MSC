using System.Collections.Generic;
using System.Linq;
using HutongGames.PlayMaker;
using MOP.Common;
using MOP.Common.Enumerations;
using MOP.Common.Interfaces;
using MOP.FSM;
using MOP.Items;
using MOP.LOD;
using MOP.Managers;
using MOP.Rules;
using MOP.Rules.Types;
using MOP.Vehicles.Managers;
using UnityEngine;

namespace MOP.Vehicles
{
internal class Vehicle : ILod
{
	public delegate void ToggleHandler(bool enabled);

	public bool IsActive = true;

	protected VehiclesTypes vehicleType;

	protected Transform temporaryParent;

	protected List<PreventToggleOnObject> preventToggleOnObjects = new List<PreventToggleOnObject>();

	protected Rigidbody rb;

	protected CarDynamics carDynamics;

	protected Axles axles;

	protected Drivetrain drivetrain;

	protected Wheel wheel;

	protected PlayMakerFSM fsmHookFront;

	protected PlayMakerFSM fsmHookRear;

	private EventSounds eventSounds;

	protected Transform colliders;

	protected Vector3 colliderPosition;

	protected LodObject dummyCar;

	public ToggleHandler Toggle;

	public GameObject gameObject { get; private set; }

	protected Vector3 Position { get; set; }

	protected Quaternion Rotation { get; set; }

	public VehiclesTypes VehicleType => vehicleType;

	public Transform transform => gameObject.transform;

	public LodObject LodObject => dummyCar;

	public Vehicle(string gameObjectName)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		gameObject = GameObject.Find(gameObjectName);
		if ((Object)(object)gameObject == (Object)null)
		{
			gameObject = Resources.FindObjectsOfTypeAll<GameObject>().FirstOrDefault((GameObject g) => ((Object)g).name == gameObjectName);
		}
		if ((Object)(object)gameObject == (Object)null)
		{
			ModConsole.LogError("[MOP] Could not find " + gameObjectName + " vehicle.");
			return;
		}
		Position = gameObject.transform.localPosition;
		Rotation = gameObject.transform.localRotation;
		vehicleType = VehiclesTypes.Generic;
		temporaryParent = new GameObject("MOP_" + ((Object)gameObject).name).transform;
		PlayMakerFSM playMaker = gameObject.GetPlayMaker("LOD");
		if ((Object)(object)playMaker != (Object)null)
		{
			playMaker.Fsm.RestartOnEnable = false;
			if (playMaker.FsmStates.FirstOrDefault((FsmState s) => s.Name == "Fix Collider") != null)
			{
				playMaker.GetState("Fix Collider").ClearActions();
			}
		}
		LoadColliders();
		LoadCarElements();
		LoadRules();
		eventSounds = gameObject.GetComponent<EventSounds>();
	}

	protected virtual void LoadCarElements()
	{
		Transform[] array = FindAudioObjects();
		foreach (Transform objectTransform in array)
		{
			preventToggleOnObjects.Add(new PreventToggleOnObject(objectTransform));
		}
		Transform val = gameObject.transform.Find("FuelTank");
		if ((Object)(object)val != (Object)null)
		{
			PlayMakerFSM component = ((Component)val).GetComponent<PlayMakerFSM>();
			if ((component != null))
			{
				component.Fsm.RestartOnEnable = false;
			}
		}
		carDynamics = gameObject.GetComponent<CarDynamics>();
		axles = gameObject.GetComponent<Axles>();
		rb = gameObject.GetComponent<Rigidbody>();
		DisableHooksResetting();
		Toggle = ToggleActive;
		if (RulesManager.Instance.SpecialRules.ToggleAllVehiclesPhysicsOnly)
		{
			Toggle = IgnoreToggle;
		}
		ApplyHingeManager();
		if (axles != null && axles.allWheels != null && axles.allWheels.Length > 0)
			wheel = axles.allWheels[0];
		drivetrain = gameObject.GetComponent<Drivetrain>();
		if (VehicleManager.Instance.IsInVanilaGame(this))
		{
			dummyCar = new LodObject(gameObject);
		}
	}

	private void LoadRules()
	{
		IgnoreRule ignoreRule = RulesManager.Instance.GetList<IgnoreRule>().Find((IgnoreRule v) => v.ObjectName == ((Object)gameObject).name);
		if (ignoreRule != null)
		{
			Toggle = IgnoreToggle;
			if (ignoreRule.TotalIgnore)
			{
				IsActive = false;
			}
		}
		IgnoreRuleAtPlace[] array = (from v in RulesManager.Instance.GetList<IgnoreRuleAtPlace>()
			where v.Place == ((Object)gameObject).name
			select v).ToArray();
		if (array.Length == 0)
		{
			return;
		}
		IgnoreRuleAtPlace[] array2 = array;
		foreach (IgnoreRuleAtPlace ignoreRuleAtPlace in array2)
		{
			Transform val = transform.FindRecursive(ignoreRuleAtPlace.ObjectName);
			if ((Object)(object)val == (Object)null)
			{
				ModConsole.LogError("[MOP] Couldn't find " + ignoreRuleAtPlace.ObjectName + " in " + ignoreRuleAtPlace.Place + ".");
			}
			else
			{
				preventToggleOnObjects.Add(new PreventToggleOnObject(val));
			}
		}
	}

	protected virtual void ApplyHingeManager()
	{
		if (Toggle != new ToggleHandler(ToggleUnityCar) || vehicleType == VehiclesTypes.Hayosiko)
		{
			HingeJoint[] componentsInChildren = ((Component)gameObject.transform).GetComponentsInChildren<HingeJoint>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				((Component)componentsInChildren[i]).gameObject.AddComponent<HingeManager>();
			}
		}
	}

	internal virtual void ToggleActive(bool enabled)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)gameObject == (Object)null || gameObject.activeSelf == enabled || !IsActive)
		{
			return;
		}
		if (!enabled)
		{
			MoveNonDisableableObjects(temporaryParent);
			Position = transform.localPosition;
			Rotation = transform.localRotation;
			if ((colliders != null))
			{
				colliders.parent = temporaryParent;
			}
		}
		gameObject.SetActive(enabled);
		if (enabled)
		{
			MoveNonDisableableObjects(null);
			if ((colliders != null))
			{
				colliders.parent = transform;
				colliders.localPosition = colliderPosition;
			}
		}
	}

	public virtual void ToggleUnityCar(bool enabled)
	{
		if (!((Object)(object)gameObject == (Object)null) && IsActive && rb != null && carDynamics != null && axles != null && (rb.isKinematic != !enabled || ((Behaviour)carDynamics).enabled != enabled || !rb.useGravity) && ((!IsMoving() && IsOnGround()) || enabled))
		{
			if (IsPlayerInThisCar())
			{
				enabled = true;
			}
			if (!enabled && gameObject.activeSelf && IsRopeHooked())
			{
				enabled = true;
			}
			((Behaviour)carDynamics).enabled = enabled;
			((Behaviour)axles).enabled = enabled;
			rb.isKinematic = !enabled;
			rb.useGravity = enabled;
		}
	}

	public virtual void ForceToggleUnityCar(bool enabled)
	{
		if (!((Object)(object)gameObject == (Object)null) && ((Behaviour)carDynamics).enabled != enabled && IsActive)
		{
			if (IsPlayerInThisCar())
			{
				enabled = true;
			}
			((Behaviour)carDynamics).enabled = enabled;
			((Behaviour)axles).enabled = enabled;
			rb.isKinematic = !enabled;
			rb.useGravity = enabled;
		}
	}

	internal void IgnoreToggle(bool enabled)
	{
	}

	private Transform[] FindAudioObjects()
	{
		return (from obj in ((Component)gameObject.transform).GetComponentsInChildren<Transform>()
			where ((Object)((Component)obj).gameObject).name.Contains("audio") || ((Object)((Component)obj).gameObject).name.Contains("SoundSrc")
			select obj).ToArray();
	}

	protected bool IsRopeHooked()
	{
		bool num = (fsmHookFront != null) && fsmHookFront.FsmVariables.GetFsmBool("Attached").Value;
		bool flag = (fsmHookRear != null) && fsmHookRear.FsmVariables.GetFsmBool("Attached").Value;
		return num || flag;
	}

	public virtual bool IsOnGround()
	{
		return wheel != null && wheel.onGroundDown;
	}

	internal bool IsMoving()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Vector3 velocity = rb.velocity;
		return (velocity).magnitude > 0.5f;
	}

	public void ToggleEventSounds(bool enabled)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (eventSounds.disableSounds == !enabled)
		{
			return;
		}
		if (!enabled)
		{
			Vector3 velocity = rb.velocity;
			if ((velocity).magnitude > 1f)
			{
				enabled = true;
			}
		}
		eventSounds.disableSounds = !enabled;
	}

	public void Freeze()
	{
		gameObject.AddComponent<ItemFreezer>();
	}

	protected bool IsPlayerInThisCar()
	{
		return (Object)(object)((Component)Hypervisor.Instance.GetPlayer()).transform.root == (Object)(object)gameObject.transform;
	}

	public bool IsTrafficCarInArea()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (IsPlayerInThisCar())
		{
			return false;
		}
		if (rb.useGravity)
		{
			return false;
		}
		Collider[] array = Physics.OverlapSphere(transform.position, 7f, 17);
		foreach (Collider val in array)
		{
			if ((Object)(object)((Component)val).transform.root != (Object)null && ((Object)((Component)((Component)val).transform.root).gameObject).name.EqualsAny(Hypervisor.Instance.TrafficVehicleRoots))
			{
				return true;
			}
		}
		return false;
	}

	protected void MoveNonDisableableObjects(Transform parent)
	{
		for (int i = 0; i < preventToggleOnObjects.Count; i++)
		{
			PreventToggleOnObject preventToggleOnObject = preventToggleOnObjects[i];
			if (!((Object)(object)preventToggleOnObject.ObjectTransform == (Object)null))
			{
				preventToggleOnObject.ObjectTransform.parent = parent ?? preventToggleOnObject.OriginalParent;
			}
		}
	}

	protected virtual void DisableHooksResetting()
	{
		Transform val = transform.Find("HookFront");
		Transform val2 = transform.Find("HookRear");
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

	protected virtual void LoadColliders()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		colliders = transform.Find("Colliders");
		if ((Object)(object)colliders == (Object)null)
		{
			ModConsole.Log("[MOP] Could not locate the colliders of vehicle " + ((Object)gameObject).name);
		}
		else
		{
			colliderPosition = colliders.localPosition;
		}
	}

	public void ToggleLOD(bool enabled)
	{
		dummyCar?.ToggleActive(enabled, transform);
	}
}
}
