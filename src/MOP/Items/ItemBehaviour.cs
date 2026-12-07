using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HutongGames.PlayMaker;
using MOP.Common;
using MOP.Common.Enumerations;
using MOP.Common.Interfaces;
using MOP.FSM.Actions;
using MOP.Helpers;
using MOP.Items.Cases;
using MOP.Items.Helpers;
using MOP.LOD;
using MOP.Managers;
using MOP.Places;
using MOP.Rules;
using MOP.Rules.Types;
using MOP.Vehicles.Cases;
using MOP.FSM;
using MSCLoader;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MOP.Items
{
internal class ItemBehaviour : MonoBehaviour, ILod
{
	public delegate void ToggleHandler(bool enabled);

	private bool dontDisable;

	private bool ignoreRenderer;

	internal readonly Rigidbody rb;

	private Renderer renderer;

	private Vector3 position;

	private FsmBool batteryOnCharged;

	private readonly FsmFloat floorJackTriggerY;

	private bool kiljuInitialReset;

	private GameObject grillFlame;

	private GameObject grillTrigger;

	private bool grillKeepActive;

	private bool fsmFixesOnActive;

	private FsmFloat spoilRate;

	private FsmFloat spoilRateFridge;

	private FsmFloat condition;

	private float timeDisabled;

	private bool isObjectOnGrill;

	private PlayMakerFSM removalFSM;

	private EventSounds eventSound;

	private LodObject dummy;

	public ToggleHandler Toggle;

	internal bool DontDisable
	{
		get
		{
			return dontDisable;
		}
		set
		{
			if (!value && dontDisable)
			{
				TogglePhysicsOnly(enabled: true);
			}
			dontDisable = value;
		}
	}

	public bool IgnoreRenderer
	{
		get
		{
			return ignoreRenderer;
		}
		set
		{
			if (value && !ignoreRenderer && (renderer != null))
			{
				renderer.enabled = true;
			}
			ignoreRenderer = value;
		}
	}

	public bool ActiveSelf
	{
		get
		{
			if (!(Toggle == new ToggleHandler(TogglePhysicsOnly)) || !((Object)(object)rb != (Object)null))
			{
				return ((Component)this).gameObject.activeSelf;
			}
			return rb.detectCollisions;
		}
	}

	public bool WasTransformLoaded { get; private set; }

	public LodObject LodObject => dummy;

	public ItemBehaviour()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		if (position == LodObject.LodStoragePosition)
		{
			return;
		}
		if (((Component)this).gameObject.GetComponents<ItemBehaviour>().Length > 1)
		{
			Object.Destroy((Object)(object)this);
		}
		SetInitialTogglingMethod();
		rb = ((Component)this).GetComponent<Rigidbody>();
		renderer = ((Component)this).GetComponent<Renderer>();
		position = ((Component)this).transform.position;
		removalFSM = PlayMakerExtensions.GetPlayMaker(((Component)this).gameObject, "Removal");
		if (((Object)((Component)this).gameObject).name == "helmet(itemx)")
		{
			return;
		}
		if (((Object)((Component)this).gameObject).name.EqualsAny("floor jack(itemx)", "car jack(itemx)"))
		{
			floorJackTriggerY = ((Component)((Component)this).gameObject.transform.Find("Trigger")).gameObject.GetComponent<PlayMakerFSM>().FsmVariables.GetFsmFloat("Y");
		}
		if (((Object)((Component)((Component)this).transform.root).gameObject).name == "amis-auto ky package(xxxxx)")
		{
			fsmFixesOnActive = true;
		}
		else
		{
			FsmFixes();
		}
		if (((Object)((Component)this).gameObject).name.StartsWith("wheel_"))
		{
			RepairShop repairShop = PlaceManager.Instance[2] as RepairShop;
			if (Vector3.Distance(((Component)this).transform.position, repairShop.GetCashRegister().position) < 7f)
			{
				DontDisable = true;
			}
		}
		timeDisabled = Time.timeSinceLevelLoad;
		if (!((Object)((Component)this).gameObject).name.EqualsAny("empty bottle(Clone)", "empty pack(Clone)", "empty cup(Clone)", "coffee cup(Clone)", "empty glass(Clone)"))
		{
			Rigidbody obj = rb;
			if (obj != null)
			{
				Vector3 velocity = obj.velocity;
				if ((velocity).magnitude > 0.1f)
				{
					return;
				}
			}
			Rigidbody obj2 = rb;
			if (obj2 != null)
			{
				obj2.Sleep();
			}
		}
		if (((Object)((Component)this).gameObject).name.Equals("spoiled pike(itemx)") && !((Component)this).gameObject.tag.Equals("PART"))
		{
			PlayMakerExtensions.MakePickable(((Component)this).gameObject);
		}
		if (((Object)((Component)this).gameObject).name.EqualsAny("beer case(itemx)"))
		{
			eventSound = ((Component)this).GetComponent<EventSounds>();
		}
		LoadDummyObject();
	}

	private void Awake()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		ItemsManager.Instance.Add(this);
		if (Toggle == null)
		{
			SetInitialTogglingMethod();
		}
		if (((Component)this).transform.position.y < -100f && ((Component)this).transform.position.x != 0f && ((Component)this).transform.position.z != 0f)
		{
			((Component)this).transform.position = ItemsManager.Instance.LostSpawner.position;
		}
	}

	private void OnEnable()
	{
		if (!kiljuInitialReset || ((Object)((Component)this).gameObject).name == "emptyca")
		{
			kiljuInitialReset = true;
			ResetKiljuContainer();
		}
		if (fsmFixesOnActive)
		{
			fsmFixesOnActive = false;
			FsmFixes();
		}
		if (spoilRate != null)
		{
			float value = condition.Value;
			float num = (Yard.Instance.IsItemInFridge(((Component)this).gameObject) ? spoilRateFridge.Value : spoilRate.Value);
			value -= (Time.timeSinceLevelLoad - timeDisabled) * num * 0.33f;
			condition.Value = value;
		}
	}

	private void OnDisable()
	{
		if (((Object)((Component)this).gameObject).name == "emptyca")
		{
			ResetKiljuContainer();
		}
		if (spoilRate != null)
		{
			timeDisabled = Time.timeSinceLevelLoad;
		}
	}

	public void RemoveSelf()
	{
		ItemsManager.Instance.Remove(this);
	}

	private void OnDestroy()
	{
		RemoveSelf();
	}

	private void ToggleActive(bool enabled)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!Hypervisor.Instance.IsItemInitializationDone() && (Object)(object)((Component)this).transform.root != (Object)(object)Satsuma.Instance.transform)
			{
				((Component)this).transform.position = position;
			}
			if (DontDisable || GrillIsOnFire() || isObjectOnGrill)
			{
				TogglePhysicsOnly(enabled);
				return;
			}
			if (((Component)this).transform.position.y < -50f && !CompatibilityManager.IsInBackpack(this))
			{
				((Component)this).transform.position = ItemsManager.Instance.LostSpawner.position;
			}
			if (MOP.DisableEmptyItems.GetValue() && ((Object)((Component)this).gameObject).name == "empty(itemx)" && (Object)(object)((Component)this).gameObject.transform.parent == (Object)null)
			{
				enabled = !MopSettings.IsModActive;
			}
			if (((Component)this).gameObject.activeSelf == enabled || ((Object)((Component)((Component)this).transform.root).gameObject).name == "SATSUMA(557kg, 248)")
			{
				return;
			}
			switch (((Object)((Component)this).gameObject).name)
			{
			case "wheel_regula":
			{
				Transform parent = ((Component)this).gameObject.transform.parent;
				if ((Object)(object)parent != (Object)null && ((Object)((Component)parent).gameObject).name == "pivot_wheel_standard")
				{
					return;
				}
				break;
			}
			case "battery(Clone)":
				if (((Object)((Component)((Component)this).gameObject.transform.parent).gameObject).name == "pivot_battery" || (!enabled && batteryOnCharged.Value))
				{
					return;
				}
				break;
			case "helmet(itemx)":
				if (Vector3.Distance(((Component)this).gameObject.transform.position, Hypervisor.Instance.GetPlayer().position) < 5f)
				{
					return;
				}
				break;
			case "floor jack(itemx)":
				if (floorJackTriggerY.Value >= 0.15f)
				{
					return;
				}
				break;
			case "car jack(itemx)":
				if (floorJackTriggerY.Value >= 0.15f)
				{
					return;
				}
				break;
			case "garbage barrel(itemx)":
				if (!enabled)
				{
					((Component)((Component)this).transform.Find("Fire")).gameObject.SetActive(false);
				}
				break;
			case "emptyca":
				if (Vector3.Distance(((Component)this).transform.position, ItemsManager.Instance.LandfillSpawn.position) < 5f)
				{
					((Object)((Component)this).gameObject).name = "empty plastic can(itemx)";
					PlayMakerExtensions.MakePickable(((Component)this).gameObject);
				}
				break;
			case "bucket lid(itemx)":
				if (!enabled)
				{
					((Behaviour)removalFSM).enabled = false;
				}
				if ((Object)(object)((Component)this).transform.parent != (Object)null && ((Object)((Component)((Component)this).transform.parent).gameObject).name == "PivotLid")
				{
					return;
				}
				break;
			}
			if ((!((Object)((Component)this).gameObject).name.StartsWith("cd(item") || !((Object)(object)((Component)this).transform.parent != (Object)null) || !(((Object)((Component)this).transform.parent).name == "cd_sled_pivot")) && !CompatibilityManager.IsInBackpack(this))
			{
				if (!enabled && (Object)(object)eventSound != (Object)null)
				{
					((MonoBehaviour)this).StartCoroutine(ToggleEventSound(enabled: false));
				}
				((Component)this).gameObject.SetActive(enabled);
				if (enabled && (Object)(object)eventSound != (Object)null)
				{
					((MonoBehaviour)this).StartCoroutine(ToggleEventSound(enabled: true));
				}
			}
		}
		catch
		{
		}
	}

	private void TogglePhysicsOnly(bool enabled)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!Hypervisor.Instance.IsItemInitializationDone() && (Object)(object)((Component)this).transform.root != (Object)(object)Satsuma.Instance.transform)
			{
				((Component)this).transform.position = position;
			}
			if (MOP.DisableEmptyItems.GetValue() && ((Object)((Component)this).gameObject).name == "empty(itemx)" && ((Object)((Component)((Component)this).gameObject.transform.parent).gameObject).name != "ItemPivot")
			{
				enabled = !MopSettings.IsModActive;
			}
			if ((Object)(object)rb == (Object)null || rb.useGravity == enabled)
			{
				return;
			}
			if (((Object)((Component)this).gameObject).name == "wheel_regula")
			{
				Transform parent = ((Component)this).gameObject.transform.parent;
				if ((Object)(object)parent != (Object)null && ((Object)((Component)parent).gameObject).name == "pivot_wheel_standard")
				{
					return;
				}
			}
			if ((((Object)((Component)this).gameObject).name == "battery(Clone)" && ((Object)((Component)((Component)this).gameObject.transform.parent).gameObject).name == "pivot_battery") || CompatibilityManager.IsInBackpack(this) || (((Object)((Component)this).gameObject).name.StartsWith("cd") && (Object)(object)((Component)this).transform.parent != (Object)null && ((((Object)((Component)this).gameObject).name.StartsWith("cd(item") && ((Object)((Component)this).transform.parent).name == "PivotCD") || (((Object)((Component)this).gameObject).name.StartsWith("cd(item") && ((Object)((Component)this).transform.parent).name == "cd_sled_pivot") || (((Object)((Component)this).gameObject).name.StartsWith("cd case") && ((Object)((Component)this).transform.parent).name.StartsWith("cd_trigger")))))
			{
				return;
			}
			if (enabled && ((Object)((Component)this).gameObject).name == "battery(Clone)" && !batteryOnCharged.Value)
			{
				Toggle = ToggleActive;
			}
			rb.detectCollisions = enabled;
			rb.isKinematic = !enabled;
			rb.useGravity = enabled;
			if (!((Object)((Component)this).gameObject).name.EqualsAny("lottery ticket(xxxxx)", "envelope(xxxxx)", "teimo advert pile(itemx)"))
			{
				if (enabled)
				{
					((Component)this).transform.position = position;
					rb.velocity = Vector3.zero;
				}
				else
				{
					position = ((Component)this).transform.position;
				}
			}
			if (!GrillIsOnFire() && (Object)(object)renderer != (Object)null && !IgnoreRenderer)
			{
				renderer.enabled = enabled;
			}
		}
		catch
		{
		}
	}

	private void FsmFixes()
	{
		PlayMakerFSM component = ((Component)this).GetComponent<PlayMakerFSM>();
		if ((Object)(object)component != (Object)null)
		{
			FsmState[] fsmStates = component.FsmStates;
			for (int i = 0; i < fsmStates.Length; i++)
			{
				switch (fsmStates[i].Name)
				{
				case "Destroy self":
					((Component)this).gameObject.FsmInject("Destroy self", (Action)RemoveSelf);
					break;
				case "Destroy":
					((Component)this).gameObject.FsmInject("Destroy", (Action)RemoveSelf);
					break;
				case "Destroy 2":
					((Component)this).gameObject.FsmInject("Destroy 2", (Action)RemoveSelf);
					break;
				}
			}
		}
		if (((Object)((Component)this).gameObject).name.Contains("shopping bag"))
		{
			((Component)this).gameObject.FsmInject("Is garbage", (Action)RemoveSelf);
			if (((Component)this).gameObject.GetComponent<PlayMakerArrayListProxy>().arrayList.Count == 0)
			{
				ItemsManager.Instance.Remove(this);
				Object.Destroy((Object)(object)((Component)this).gameObject);
			}
		}
		try
		{
			PlayMakerFSM playMaker = PlayMakerExtensions.GetPlayMaker(((Component)this).gameObject, "Use");
			if ((Object)(object)playMaker != (Object)null)
			{
				playMaker.Fsm.RestartOnEnable = false;
				if (((Object)((Component)this).gameObject).name.StartsWith("door ") || ((Object)((Component)this).gameObject).name.EqualsAny("amis-auto ky package(xxxxx)", "lottery ticket(xxxxx)"))
				{
					return;
				}
				FsmState state = PlayMakerExtensions.GetState(playMaker, "State 1");
				if (state != null)
				{
					List<FsmStateAction> list = state.Actions.ToList();
					list.Insert(0, (FsmStateAction)(object)new CustomStop());
					state.Actions = list.ToArray();
					state.SaveActions();
				}
				FsmState state2 = PlayMakerExtensions.GetState(playMaker, "Load");
				if (state2 != null)
				{
					List<FsmStateAction> list2 = state2.Actions.ToList();
					list2.Insert(0, (FsmStateAction)(object)new CustomStop());
					state2.Actions = list2.ToArray();
					state2.SaveActions();
				}
				if (((Object)((Component)this).gameObject).name == "battery(Clone)")
				{
					batteryOnCharged = playMaker.FsmVariables.GetFsmBool("OnCharged");
				}
				if (playMaker.FsmVariables.GetFsmFloat("SpoilingRate") != null)
				{
					spoilRate = playMaker.FsmVariables.GetFsmFloat("SpoilingRate");
					condition = playMaker.FsmVariables.GetFsmFloat("Condition");
				}
				if (playMaker.FsmVariables.GetFsmFloat("SpoilingRateFridge") != null)
				{
					spoilRateFridge = playMaker.FsmVariables.GetFsmFloat("SpoilingRateFridge");
				}
			}
			switch (((Object)((Component)this).gameObject).name)
			{
			case "diesel(itemx)":
				((Component)((Component)this).transform.Find("FluidTrigger")).gameObject.GetComponent<PlayMakerFSM>().Fsm.RestartOnEnable = false;
				break;
			case "gasoline(itemx)":
				((Component)((Component)this).transform.Find("FluidTrigger")).gameObject.GetComponent<PlayMakerFSM>().Fsm.RestartOnEnable = false;
				break;
			case "motor oil(itemx)":
				((Component)((Component)this).transform.Find("MotorOilTrigger")).gameObject.GetComponent<PlayMakerFSM>().Fsm.RestartOnEnable = false;
				break;
			case "coolant(itemx)":
				((Component)((Component)this).transform.Find("CoolantTrigger")).gameObject.GetComponent<PlayMakerFSM>().Fsm.RestartOnEnable = false;
				break;
			case "brake fluid(itemx)":
				((Component)((Component)this).transform.Find("BrakeFluidTrigger")).gameObject.GetComponent<PlayMakerFSM>().Fsm.RestartOnEnable = false;
				break;
			case "wood carrier(itemx)":
				((Component)((Component)this).transform.Find("WoodTrigger")).gameObject.GetComponent<PlayMakerFSM>().Fsm.RestartOnEnable = false;
				break;
			case "suitcase(itemx)":
				((Component)((Component)this).transform.Find("Money")).gameObject.AddComponent<SuitcaseMoneyBehaviour>();
				break;
			case "radio(Clone)":
				if ((Object)(object)((Component)this).transform.Find("Channel") != (Object)null)
				{
					((Component)((Component)this).transform.Find("Channel")).gameObject.AddComponent<RadioDisable>();
				}
				break;
			case "fuel tank(Clone)":
				((Component)((Component)this).transform.Find("Bolts").GetChild(7)).GetComponent<PlayMakerFSM>().Fsm.RestartOnEnable = false;
				break;
			case "spark plug(Clone)":
				PlayMakerExtensions.GetPlayMaker(((Component)this).gameObject, "Screw").Fsm.RestartOnEnable = false;
				break;
			case "grill(itemx)":
				grillFlame = ((Component)((Component)this).transform.Find("Fireplace/Flame/FireEffects")).gameObject;
				grillTrigger = ((Component)((Component)this).transform.Find("Fireplace/GrillTrigger")).gameObject;
				((Component)((Component)this).transform.Find("Fireplace/SausageTrigger")).gameObject.AddComponent<GrillTriggerBehaviour>();
				break;
			case "floor jack(itemx)":
				((Component)this).gameObject.AddComponent<FloorJackGrabBehaviour>();
				break;
			}
			PlayMakerFSM playMaker2 = PlayMakerExtensions.GetPlayMaker(((Component)this).gameObject, "Data");
			if ((Object)(object)playMaker2 != (Object)null)
			{
				playMaker2.Fsm.RestartOnEnable = false;
			}
			PlayMakerFSM playMaker3 = PlayMakerExtensions.GetPlayMaker(((Component)this).gameObject, "Paint");
			if ((Object)(object)playMaker3 != (Object)null)
			{
				playMaker3.Fsm.RestartOnEnable = false;
			}
		}
		catch (Exception ex)
		{
			ExceptionManager.New(ex, isCritical: false, "FSM_FIXES | " + ((Component)this).gameObject.Path());
		}
	}

	public void Freeze()
	{
		ResetKiljuContainer();
		((Component)this).gameObject.AddComponent<ItemFreezer>();
	}

	private void SetInitialTogglingMethod()
	{
		Toggle = ToggleActive;
		IgnoreRule ignoreRule = RulesManager.Instance.GetList<IgnoreRule>().Find((IgnoreRule f) => f.ObjectName == ((Object)((Component)this).gameObject).name);
		if (ignoreRule != null)
		{
			Toggle = TogglePhysicsOnly;
			if (ignoreRule.TotalIgnore)
			{
				Object.Destroy((Object)(object)this);
				return;
			}
		}
		if (((Object)((Component)this).gameObject).name.EqualsAny("fish trap(itemx)", "bucket(itemx)", "pike(itemx)", "envelope(xxxxx)", "lottery ticket(xxxxx)", "fuel tank(Clone)"))
		{
			Toggle = TogglePhysicsOnly;
		}
		if (ignoreRule != null)
		{
			renderer = null;
		}
	}

	internal void ToggleChangeFix()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (((Object)((Component)this).gameObject).name == "bucket lid(itemx)" && (Object)(object)((Component)this).transform.parent != (Object)null && ((Object)((Component)((Component)this).transform.parent).gameObject).name == "PivotLid")
		{
			((Behaviour)removalFSM).enabled = true;
			((Component)this).transform.localEulerAngles = Vector3.zero;
		}
		if (!(Toggle != new ToggleHandler(ToggleActive)))
		{
			if ((Object)(object)renderer != (Object)null && !renderer.enabled && !IgnoreRenderer)
			{
				renderer.enabled = true;
			}
			if ((Object)(object)rb != (Object)null && (rb.isKinematic || !rb.useGravity || !rb.detectCollisions))
			{
				rb.isKinematic = false;
				rb.useGravity = true;
				rb.detectCollisions = true;
			}
		}
	}

	internal void ResetKiljuContainer()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)((Component)this).gameObject).name.ContainsAny("empty plastic can", "kilju", "emptyca"))
		{
			return;
		}
		PlayMakerExtensions.MakePickable(((Component)this).gameObject);
		((Component)this).gameObject.tag = "ITEM";
		if ((ItemsManager.Instance.GetCanTrigger() != null) && Vector3.Distance(((Component)this).transform.position, ItemsManager.Instance.GetCanTrigger().transform.position) < 10f)
		{
			((Component)this).transform.position = ItemsManager.Instance.LostSpawner.position;
			kiljuInitialReset = false;
			PlayMakerFSM playMaker = PlayMakerExtensions.GetPlayMaker(((Component)this).gameObject, "Use");
			if ((playMaker != null))
			{
				playMaker.FsmVariables.GetFsmBool("ContainsKilju").Value = false;
			}
			((Object)((Component)this).gameObject).name = "empty plastic can(itemx)";
		}
		else if ((ItemsManager.Instance.LandfillSpawn != null) && Vector3.Distance(((Component)this).transform.position, ItemsManager.Instance.LandfillSpawn.position) < 5f)
		{
			((Component)this).transform.position = ItemsManager.Instance.LandfillSpawn.position;
			PlayMakerFSM playMaker2 = PlayMakerExtensions.GetPlayMaker(((Component)this).gameObject, "Use");
			if ((playMaker2 != null))
			{
				playMaker2.FsmVariables.GetFsmBool("ContainsKilju").Value = false;
			}
			((Object)((Component)this).gameObject).name = "empty plastic can(itemx)";
		}
	}

	internal void SaveGame()
	{
		if (!(PlayMakerExtensions.GetPlayMaker(((Component)this).gameObject, "Use") != null))
		{
			return;
		}
		PlayMakerFSM playMaker = PlayMakerExtensions.GetPlayMaker(((Component)this).gameObject, "Use");
		string value = playMaker.FsmVariables.GetFsmString("ID").Value;
		if (((Object)((Component)this).gameObject).name.StartsWith("wheel"))
		{
			SaveManager.WriteSaveTag<Transform>(value + "Transform", ((Component)this).gameObject.transform);
			return;
		}
		SaveManager.WriteItemTag<Transform>(value + "Transform", ((Component)this).gameObject.transform);
		SaveManager.WriteItemTag(value + "Consumed", playMaker.FsmVariables.GetFsmBool("Consumed").Value);
		if (value.Contains("juiceconcentrate"))
		{
			if (((Object)((Component)this).gameObject).name.ContainsAny("emptyca", "empty plastic can"))
			{
				playMaker.FsmVariables.GetFsmBool("ContainsKilju").Value = false;
			}
			if (((Object)((Component)this).gameObject).name.ContainsAny("kilju"))
			{
				playMaker.FsmVariables.GetFsmBool("ContainsKilju").Value = true;
			}
			SaveManager.WriteItemTag(value + "ContainsJuice", playMaker.FsmVariables.GetFsmBool("ContainsJuice").Value);
			SaveManager.WriteItemTag(value + "ContainsKilju", playMaker.FsmVariables.GetFsmBool("ContainsKilju").Value);
			SaveManager.WriteItemTag(value + "KiljuAlc", playMaker.FsmVariables.GetFsmFloat("KiljuAlc").Value);
			SaveManager.WriteItemTag(value + "KiljuSweetness", playMaker.FsmVariables.GetFsmFloat("KiljuSweetness").Value);
			SaveManager.WriteItemTag(value + "KiljuVinegar", playMaker.FsmVariables.GetFsmFloat("KiljuVinegar").Value);
			SaveManager.WriteItemTag(value + "KiljuYeast", playMaker.FsmVariables.GetFsmFloat("KiljuYeast").Value);
			((Behaviour)playMaker).enabled = false;
		}
	}

	private bool GrillIsOnFire()
	{
		int num;
		if ((!(grillFlame != null) || !grillFlame.activeSelf) && (!(grillTrigger != null) || !grillTrigger.activeSelf))
		{
			num = (grillKeepActive ? 1 : 0);
			if (num == 0)
			{
				goto IL_0047;
			}
		}
		else
		{
			num = 1;
		}
		grillKeepActive = true;
		goto IL_0047;
		IL_0047:
		if ((grillTrigger != null) && grillTrigger.activeSelf)
		{
			grillKeepActive = false;
		}
		return (byte)num != 0;
	}

	public void IsObjectOnGrill(bool isObjectOnGrill)
	{
		this.isObjectOnGrill = isObjectOnGrill;
	}

	public void LoadTransform()
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		WasTransformLoaded = true;
		if (!((Object)((Component)this).gameObject).name.Contains("r20 battery box"))
		{
			return;
		}
		PlayMakerFSM playMaker = PlayMakerExtensions.GetPlayMaker(((Component)this).gameObject, "Use");
		string tag = ((playMaker != null) ? playMaker.FsmVariables.GetFsmString("UniqueTagTransform").Value : null);
		Transform val;
		if (SaveManager.IsItemTagPresent(tag))
		{
			val = SaveManager.ReadItemTranform(tag);
		}
		else
		{
			if (!SaveManager.IsSaveTagPresent(tag))
			{
				return;
			}
			val = SaveManager.ReadTransform(tag);
		}
		if (!(val.position == Vector3.zero))
		{
			((Component)this).transform.position = val.position;
			((Component)this).transform.rotation = val.rotation;
		}
	}

	private IEnumerator ToggleEventSound(bool enabled)
	{
		if (enabled)
		{
			yield return (object)new WaitForSeconds(2f);
		}
		if (!((Object)(object)eventSound == (Object)null))
		{
			eventSound.useCollisionSound = enabled;
		}
	}

	public void ToggleLOD(bool enabled)
	{
		if (dummy != null)
		{
			if (Satsuma.Instance != null && (Object)(object)((Component)this).transform.root == (Object)(object)Satsuma.Instance.transform)
			{
				enabled = false;
			}
			dummy.ToggleActive(enabled, ((Component)this).transform);
		}
	}

	private void LoadDummyObject()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		if (MopSettings.Mode == PerformanceMode.Performance || !ItemsManager.Instance.IsVanillaItem(this))
		{
			return;
		}
		Bounds bounds;
		Vector3 size;
		if (((Object)((Component)this).gameObject).name == "motor hoist(itemx)")
		{
			bounds = ((Component)((Component)this).transform.Find("motorhoist_frame")).GetComponent<Renderer>().bounds;
			size = (bounds).size;
		}
		else
		{
			if ((Object)(object)((Component)this).GetComponent<Renderer>() == (Object)null)
			{
				return;
			}
			bounds = ((Component)this).GetComponent<Renderer>().bounds;
			size = (bounds).size;
		}
		float num = size.x * size.y * size.z;
		if (num > ((MopSettings.Mode == PerformanceMode.Quality) ? 0.01f : 0.05f))
		{
			dummy = new LodObject(((Component)this).gameObject);
		}
		if (num > 1f && MopSettings.Mode >= PerformanceMode.Balanced)
		{
			dummy.ToggleDistance *= 2f;
		}
	}
}
}
