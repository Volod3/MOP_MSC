using System;
using System.Collections.Generic;
using System.Linq;
using HutongGames.PlayMaker;
using MOP.Common;
using MOP.Common.Enumerations;
using MOP.FSM;
using MOP.FSM.Actions;
using MOP.Items.Cases;
using MOP.Rules;
using MOP.Rules.Types;
using MOP.Vehicles.Managers.SatsumaManagers;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MOP.Vehicles.Cases
{
internal class Satsuma : Vehicle
{
	private const int MinimumBolts = 163;

	private static Satsuma instance;

	public bool IsSatsumaInInspectionArea;

	public bool IsSatsumaInParcFerme;

	public bool AfterFirstEnable;

	private readonly Transform[] disableableObjects;

	private readonly string[] whiteList = new string[31]
	{
		"DriveTrigger", "SpawnPlayer", "CarShadowProjector", "Hooks", "CameraPivot", "PivotSeatR", "HookRear", "BeerCaseTarget", "HookFront", "GetInPivot",
		"TrafficTrigger", "Wipers", "WiperLeftPivot", "WiperRightPivot", "wipers_tap", "wipers_rod", "generalPivot", "CarRearMirrorPivot", "StagingWheel", "shadow_body",
		"NormalFront", "NormalSide", "NormalRear", "WindSide", "WindFront", "WindRear", "CoG", "Interior", "Body", "MiscParts",
		"Dashboard"
	};

	private readonly string[] ignoredRendererNames = new string[4] { "Sphere", "Capsule", "Cube", "Mokia" };

	private readonly string[] maskedObjectNames = new string[8] { "MaskedClutchCover", "MaskedBearing2", "MaskedBearing3", "MaskedFlywheel", "MaskedFlywheelRacing", "MaskedPiston2", "MaskedPiston3", "MaskedPiston4" };

	private readonly List<Renderer> renderers;

	private bool renderersOnCloseEnabled;

	private readonly Transform pivotHood;

	private readonly GameObject key;

	private readonly List<SatsumaOnActionObjects> satsumaOnActionObjects;

	private List<SatsumaBoltsAntiReload> satsumaBoltsAntiReloads;

	private bool partsUnglued;

	private readonly Dictionary<GameObject, bool> maskedElements;

	private int maskedFixStages;

	private readonly List<Material> dashboardMaterials;

	private readonly FsmInt lightSelection;

	private readonly GameObject cooldownTick;

	private readonly PlayMakerFSM drivingAI;

	private bool hasBeenMovedByFleetari;

	internal Quaternion lastGoodRotation;

	internal Vector3 lastGoodPosition;

	private bool lastGoodRotationSaved;

	private int framesLeftToSkipForGroundCheckDueToFlight;

	private const int FramesToSkip = 30;

	private const float VelocityCheckDeadzone = 0.2f;

	public static Satsuma Instance => instance;

	public Satsuma(string gameObject)
		: base(gameObject)
	{
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fcc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ffa: Unknown result type (might be due to invalid IL or missing references)
		instance = this;
		vehicleType = VehiclesTypes.Satsuma;
		disableableObjects = GetDisableableChilds();
		Toggle = ToggleActive;
		pivotHood = base.gameObject.transform.Find("Body/pivot_hood");
		renderers = GetRenderersToDisable();
		IgnoreRule ignoreRule = RulesManager.Instance.GetList<IgnoreRule>().Find((IgnoreRule v) => v.ObjectName == ((Object)base.gameObject).name);
		if (ignoreRule != null)
		{
			Toggle = base.IgnoreToggle;
			if (ignoreRule.TotalIgnore)
			{
				IsActive = false;
			}
		}
		lastGoodRotation = base.transform.localRotation;
		lastGoodPosition = base.transform.localPosition;
		try
		{
			GameObject.Find("seat driver(Clone)").AddComponent<SatsumaSeatsManager>();
			GameObject.Find("seat passenger(Clone)").AddComponent<SatsumaSeatsManager>();
		}
		catch (Exception ex)
		{
			ExceptionManager.New(ex, isCritical: true, "SATSUMA_SEAT_FIX_ERROR");
		}
		try
		{
			GameObject val = GameObject.Find("bucket seat driver(Clone)");
			GameObject val2 = GameObject.Find("bucket seat passenger(Clone)");
			if ((Object)(object)val == (Object)null)
			{
				val = Resources.FindObjectsOfTypeAll<GameObject>().First((GameObject g) => ((Object)g).name == "bucket seat driver(Clone)" && ((Object)((Component)g.transform.parent).gameObject).name == "Parts");
				val2 = Resources.FindObjectsOfTypeAll<GameObject>().First((GameObject g) => ((Object)g).name == "bucket seat passenger(Clone)" && ((Object)((Component)g.transform.parent).gameObject).name == "Parts");
			}
			if (val != null)
			{
				val.AddComponent<SatsumaSeatsManager>();
			}
			if (val2 != null)
			{
				val2.AddComponent<SatsumaSeatsManager>();
			}
		}
		catch (Exception ex2)
		{
			ExceptionManager.New(ex2, isCritical: true, "SATSUMA_BUCKET_SEAT_FIX_ERROR");
		}
		try
		{
			((Component)base.transform.Find("CarSimulation/MechanicalWear")).gameObject.GetComponent<PlayMakerFSM>().Fsm.RestartOnEnable = false;
		}
		catch (Exception ex3)
		{
			ExceptionManager.New(ex3, isCritical: true, "SATSUMA_MECHANICAL_WEAR_FIX_ERROR");
		}
		try
		{
			((Behaviour)GameObject.Find("HandBrake").GetComponent<PlayMakerFSM>()).enabled = true;
		}
		catch (Exception ex4)
		{
			ExceptionManager.New(ex4, isCritical: true, "SATSUMA_HANDBRAKE_ERROR");
		}
		try
		{
			base.transform.Find("MiscParts/HandBrake/handbrake(xxxxx)/handbrake lever").GetPlayMaker("Use").Fsm.RestartOnEnable = false;
		}
		catch
		{
			ExceptionManager.New(new Exception("handbrake lever fix"), isCritical: false, "Unable to fix handbrake lever.");
		}
		try
		{
			base.transform.Find("Wiring").GetPlayMaker("Status").GetState("Disable battery wires")
				.AddAction((FsmStateAction)(object)new CustomBatteryDisable());
		}
		catch
		{
			ExceptionManager.New(new Exception("battery terminal fix"), isCritical: false, "Unable to fix battery terminal wire.");
		}
		BoltsFix();
		try
		{
			base.transform.Find("Body/car body(xxxxx)").GetPlayMaker("Paint").Fsm.RestartOnEnable = false;
		}
		catch (Exception ex5)
		{
			ExceptionManager.New(ex5, isCritical: true, "SATSUMA_BODY_PAINT_FIX_ERROR");
		}
		GameObject[] array = (from obj in Resources.FindObjectsOfTypeAll<GameObject>()
			where ((Object)obj).name.ContainsAny("alternator belt(Clone)", "oil filter(Clone)", "spark plug(Clone)", "battery(Clone)")
			select obj).ToArray();
		foreach (GameObject val3 in array)
		{
			try
			{
				if (!(((Object)((Component)val3.transform.root).gameObject).name == "GAZ24(1420kg)"))
				{
					PlayMakerFSM playMaker = val3.GetPlayMaker("Use");
					FsmState state = playMaker.GetState("State 1");
					List<FsmStateAction> list = state.Actions.ToList();
					list.Insert(0, (FsmStateAction)(object)new CustomStop());
					state.Actions = list.ToArray();
					state.SaveActions();
					playMaker.GetState("Load").Fsm.RestartOnEnable = false;
				}
			}
			catch (Exception ex6)
			{
				ExceptionManager.New(ex6, isCritical: true, "SATSUMA_STATE1_WIPE_ERROR");
			}
		}
		try
		{
			Resources.FindObjectsOfTypeAll<GameObject>().First((GameObject g) => ((Object)g).name == "cd player(Clone)" && (Object)(object)g.GetComponent<PlayMakerFSM>() != (Object)null && (Object)(object)g.GetComponent<MeshRenderer>() != (Object)null).transform.Find("ButtonsCD/RadioVolume").GetPlayMaker("Knob").Fsm.RestartOnEnable = false;
		}
		catch
		{
			ExceptionManager.New(new Exception("FSM RadioCD Fix"), isCritical: false, "Unable to fix cd player(Clone).");
		}
		try
		{
			Resources.FindObjectsOfTypeAll<GameObject>().First((GameObject g) => ((Object)g).name == "radio(Clone)" && ((Object)((Component)g.transform.root).gameObject).name != "JAIL").transform.Find("ButtonsRadio/RadioVolume").GetPlayMaker("Knob").Fsm.RestartOnEnable = false;
		}
		catch
		{
			ExceptionManager.New(new Exception("FSM Radio Fix"), isCritical: false, "Unable to fix radio(Clone).");
		}
		try
		{
			Resources.FindObjectsOfTypeAll<GameObject>().First((GameObject g) => ((Object)g).name == "window grille(Clone)" && (Object)(object)g.GetPlayMaker("Paint") != (Object)null).GetPlayMaker("Paint")
				.Fsm.RestartOnEnable = false;
		}
		catch
		{
			ExceptionManager.New(new Exception("window grille fix"), isCritical: false, "Unable to fix window grille(Clone).");
		}
		try
		{
			GameFixes.Instance.HoodFix(base.transform.Find("Body/pivot_hood"), base.transform.Find("MiscParts/trigger_battery"), base.transform.Find("MiscParts/pivot_battery"));
		}
		catch (Exception ex7)
		{
			ExceptionManager.New(ex7, isCritical: true, "SATSUMA_HOOD_FIX_ERROR");
		}
		try
		{
			GameObject obj8 = GameObject.Find("bumper rear(Clone)");
			GameObject obj9 = GameObject.Find("Database/DatabaseBody/Bumper_Rear");
			obj9.SetActive(false);
			obj9.SetActive(true);
			RearBumperBehaviour behaviour = obj8.AddComponent<RearBumperBehaviour>();
			obj8.GetPlayMaker("Removal").GetState("Remove part").AddAction((FsmStateAction)(object)new CustomSatsumaBumperDetach(behaviour));
			base.transform.Find("Body/trigger_bumper_rear").GetPlayMaker("Assembly").GetState("Assemble 2")
				.AddAction((FsmStateAction)(object)new CustomSatsumaBumperAttach(behaviour));
		}
		catch (Exception ex8)
		{
			ExceptionManager.New(ex8, isCritical: true, "SATSUMA_REAR_BUMPER_DETACH_FIX_ERROR");
		}
		foreach (GameObject item in from g in Resources.FindObjectsOfTypeAll<GameObject>()
			where ((Object)g).name.ContainsAny("strut", "coil spring", "shock absorber") && (Object)(object)g.transform.root != (Object)null && (Object)(object)g.transform.root == (Object)(object)base.gameObject.transform
			select g)
		{
			try
			{
				item.AddComponent<SatsumaPartMassManager>();
			}
			catch
			{
				ExceptionManager.New(new Exception("SatsumaPartMassManager: Suspension"), isCritical: false, "SatsumaPartsMassManager: Adding to suspension parts");
			}
		}
		array = (from g in Resources.FindObjectsOfTypeAll<GameObject>()
			where ((Object)g).name.EqualsAny("grille gt(Clone)", "grille(Clone)", "subwoofer panel(Clone)", "seat rear(Clone)", "amplifier(Clone)", "rearlight(leftx)", "rearlight(right)", "racing radiator(xxxxx)", "radiator(xxxxx)", "radiator hose1(xxxxx)", "radiator hose3(xxxxx)", "marker light left(xxxxx)", "marker light right(xxxxx)", "antenna(leftx)", "antenna(right)", "dashboard(Clone)")
			select g).ToArray();
		foreach (GameObject val4 in array)
		{
			try
			{
				val4.AddComponent<SatsumaPartMassManager>();
			}
			catch
			{
				ExceptionManager.New(new Exception("SatsumaPartMassManager: Others"), isCritical: false, "SatsumaPartsMassManager: Others adding.");
			}
		}
		try
		{
			key = ((Component)Resources.FindObjectsOfTypeAll<GameObject>().First((GameObject g) => ((Object)g).name == "steering_column2" && (Object)(object)g.transform.root == (Object)(object)base.transform).transform.Find("Ignition/Keys/Key")).gameObject;
		}
		catch
		{
			ExceptionManager.New(new Exception("SatsumKey: Cannot Locate Key"), isCritical: false, "SatsumaPartsMassManager: Key Error");
		}
		try
		{
			cooldownTick = ((Component)GameObject.Find("block(Clone)").transform.Find("CooldownTick")).gameObject;
		}
		catch (Exception ex9)
		{
			ExceptionManager.New(ex9, isCritical: true, "SATSUMA_COOLDOWN_TICK_ERROR");
		}
		try
		{
			((Component)GameObject.Find("bootlid(Clone)").transform.Find("RegPlateRear")).gameObject.GetComponent<Renderer>().material.renderQueue = 100;
			((Component)GameObject.Find("bumper front(Clone)").transform.Find("RegPlateFront")).gameObject.GetComponent<Renderer>().material.renderQueue = 100;
			if (!RulesManager.Instance.SpecialRules.SatsumaIgnoreRenderers)
			{
				dashboardMaterials = new List<Material>
				{
					((Component)GameObject.Find("dashboard meters(Clone)").transform.Find("Gauges/Fuel/needle_small")).gameObject.GetComponent<Renderer>().material,
					((Component)GameObject.Find("dashboard meters(Clone)").transform.Find("Gauges/Temp/needle_small")).gameObject.GetComponent<Renderer>().material,
					((Component)GameObject.Find("dashboard meters(Clone)").transform.Find("Gauges/Speedometer/needle_large")).gameObject.GetComponent<Renderer>().material,
					((Component)GameObject.Find("rpm gauge(Clone)").transform.Find("Pivot/needle")).gameObject.GetComponent<Renderer>().material,
					((Component)GameObject.Find("clock gauge(Clone)").transform.Find("ClockCar/hour/needle_hour")).gameObject.GetComponent<Renderer>().material,
					((Component)GameObject.Find("clock gauge(Clone)").transform.Find("ClockCar/minute/needle_minute")).gameObject.GetComponent<Renderer>().material
				};
				foreach (Material dashboardMaterial in dashboardMaterials)
				{
					dashboardMaterial.renderQueue = 100;
				}
				lightSelection = ((Component)Resources.FindObjectsOfTypeAll<GameObject>().First((GameObject g) => ((Object)g).name == "dashboard meters(Clone)").transform.Find("Knobs/ButtonsDash/LightModes")).gameObject.GetComponent<PlayMakerFSM>().FsmVariables.GetFsmInt("Selection");
			}
		}
		catch
		{
		}
		try
		{
			GameObject.Find("door left(Clone)").AddComponent<SatsumaHingeManager>();
			GameObject.Find("door right(Clone)").AddComponent<SatsumaHingeManager>();
			GameObject.Find("bootlid(Clone)").AddComponent<SatsumaHingeManager>();
			GameObject.Find("door left(Clone)").GetPlayMaker("Paint").Fsm.RestartOnEnable = false;
			GameObject.Find("door right(Clone)").GetPlayMaker("Paint").Fsm.RestartOnEnable = false;
		}
		catch (Exception ex10)
		{
			ExceptionManager.New(ex10, isCritical: true, "SATSUMA_DOOR_FIX_ERROR");
		}
		try
		{
			satsumaOnActionObjects = new List<SatsumaOnActionObjects>
			{
				new SatsumaOnActionObjects(((Component)base.transform.Find("CarSimulation/MechanicalWear")).gameObject, SatsumaEnableOn.OnEngine),
				new SatsumaOnActionObjects(((Component)base.transform.Find("CarSimulation/Fixes")).gameObject, SatsumaEnableOn.OnEngine),
				new SatsumaOnActionObjects(((Component)base.transform.Find("CarSimulation/DynoDistance")).gameObject, SatsumaEnableOn.OnEngine),
				new SatsumaOnActionObjects(((Component)base.transform.Find("CarSimulation/RandomBolt")).gameObject, SatsumaEnableOn.OnEngine),
				new SatsumaOnActionObjects(((Component)base.transform.Find("RainScript")).gameObject, SatsumaEnableOn.OnPlayerClose),
				new SatsumaOnActionObjects(((Component)base.transform.Find("DriverHeadPivot")).gameObject, SatsumaEnableOn.OnPlayerClose),
				new SatsumaOnActionObjects(((Component)base.transform.Find("AirIntake")).gameObject, SatsumaEnableOn.OnPlayerClose),
				new SatsumaOnActionObjects(base.gameObject.GetPlayMaker("ButtonShifter"), SatsumaEnableOn.OnPlayerClose),
				new SatsumaOnActionObjects(((Component)base.transform.Find("Chassis")).gameObject, SatsumaEnableOn.OnPlayerFar)
			};
		}
		catch (Exception ex11)
		{
			ExceptionManager.New(ex11, isCritical: true, "SATSUMA_ON_ACTION_OBJECTS_ERROR");
		}
		try
		{
			FsmState state2 = GameObject.Find("block(Clone)").GetPlayMaker("BoltCheck").GetState("Bolts ON");
			FsmStateAction[] actions = state2.Actions;
			actions[1] = (FsmStateAction)(object)new MasterAudioAssembleCustom();
			state2.Actions = actions;
			state2.SaveActions();
		}
		catch (Exception ex12)
		{
			ExceptionManager.New(ex12, isCritical: true, "SATSUMA_BOLTS_AUDIO_ERROR");
		}
		try
		{
			base.gameObject.GetPlayMaker("Setup").Fsm.RestartOnEnable = false;
			MeshCollider component = ((Component)base.transform.Find("Colliders/collider_floor3")).gameObject.GetComponent<MeshCollider>();
			((Collider)component).isTrigger = false;
			((Collider)component).enabled = true;
		}
		catch (Exception ex13)
		{
			ExceptionManager.New(ex13, isCritical: true, "SATSUMA_COLLIDER_SETUP_ERROR");
		}
		try
		{
			((Component)base.transform.Find("DriverHeadPivot")).GetComponent<Rigidbody>().collisionDetectionMode = (CollisionDetectionMode)2;
		}
		catch (Exception ex14)
		{
			ExceptionManager.New(ex14, isCritical: true, "SATSUMA_DRIVER_HEAD_PIVOT_ERROR");
		}
		try
		{
			maskedElements = new Dictionary<GameObject, bool>();
			string[] array2 = maskedObjectNames;
			foreach (string obj2 in array2)
			{
				GameObject val5 = Resources.FindObjectsOfTypeAll<GameObject>().First((GameObject g) => ((Object)g).name == obj2);
				maskedElements.Add(val5, key.activeSelf);
			}
		}
		catch (Exception ex15)
		{
			ExceptionManager.New(ex15, isCritical: true, "SATSUMA_MASKED_ELEMENTS_ERROR");
		}
		try
		{
			drivingAI = base.transform.Find("AI")?.GetPlayMaker("Driving");
		}
		catch (Exception ex16)
		{
			ExceptionManager.New(ex16, isCritical: false, "SATSUMA_AI_ERROR");
		}
		try
		{
			GameObject val6 = Resources.FindObjectsOfTypeAll<GameObject>().First((GameObject g) => ((Object)g).name == "radiator hose3(xxxxx)");
			if ((val6 != null))
			{
				val6.AddComponent<SatsumaRadiatorHoseFix>();
			}
		}
		catch
		{
			throw new Exception("Radiator hose 3 error");
		}
		try
		{
			Transform obj15 = base.transform.Find("Body/Windshield");
			if (!(obj15 != null))
			{
				throw new Exception("Couldn't find Windscreen.");
			}
			SatsumaWindscreenFixer satsumaWindscreenFixer = ((Component)obj15).gameObject.AddComponent<SatsumaWindscreenFixer>();
			Transform val7 = GameObject.Find("REPAIRSHOP").transform.Find("Jobs/Windshield");
			if (!(val7 != null))
			{
				throw new Exception("Couldn't find windshield job.");
			}
			if (!((Component)val7.parent).gameObject.activeSelf)
			{
				((Component)val7.parent).gameObject.SetActive(true);
				((Component)val7.parent).gameObject.SetActive(false);
			}
			PlayMakerFSM component2 = ((Component)val7).gameObject.GetComponent<PlayMakerFSM>();
			List<FsmStateAction> list2 = component2.GetState("Wait1").Actions.ToList();
			list2.Insert(0, (FsmStateAction)(object)new WindscreenRepairJob(satsumaWindscreenFixer));
			component2.GetState("Wait1").Actions = list2.ToArray();
		}
		catch (Exception ex17)
		{
			ExceptionManager.New(ex17, isCritical: true, "WINDSCREEN REPAIR FIX ERROR");
		}
		try
		{
			PlayMakerFSM[] components = ((Component)base.transform.Find("Interior/fire extinguisher holder(xxxxx)")).gameObject.GetComponents<PlayMakerFSM>();
			for (int i = 0; i < components.Length; i++)
			{
				components[i].Fsm.RestartOnEnable = false;
			}
		}
		catch
		{
			throw new Exception("Fire extinguisher holder error");
		}
		try
		{
			GameObject val8 = GameObject.Find("dashboard meters(Clone)/Gauges/Odometer");
			if ((Object)(object)val8.GetComponent<PlayMakerFSM>() == (Object)null)
			{
				ModConsole.Log("[MOP] Can't reset Odometer FSM. Perhaps a mod has removed it?");
			}
			else
			{
				val8.GetComponent<PlayMakerFSM>().Fsm.RestartOnEnable = false;
			}
		}
		catch (Exception ex18)
		{
			ExceptionManager.New(ex18, isCritical: false, "SATS_ODOMETER_RESET_FIX_ERROR");
		}
		try
		{
			Transform obj17 = base.transform.Find("Chassis/sub frame(xxxxx)/Bolts");
			GameObject val9 = ((obj17 != null) ? ((Component)obj17).gameObject : null);
			Transform obj18 = base.transform.Find("Chassis/trigger_subframe");
			GameObject obj19 = ((obj18 != null) ? ((Component)obj18).gameObject : null);
			if ((Object)(object)obj19 == (Object)null || (Object)(object)val9 == (Object)null)
			{
				throw new MissingReferenceException("Could not find trigger_subframe or subframe.");
			}
			bool activeSelf = obj19.activeSelf;
			obj19.SetActive(true);
			PlayMakerFSM playMaker2 = obj19.GetPlayMaker("Assembly");
			if ((Object)(object)playMaker2 == (Object)null)
			{
				throw new MissingReferenceException("Could not find Assembly FSM.");
			}
			playMaker2.GetState("Assemble").AddAction((FsmStateAction)(object)new CustomToggleAllBoltsAction(val9, isEnabled: true));
			obj19.SetActive(activeSelf);
		}
		catch (Exception ex19)
		{
			ExceptionManager.New(ex19, isCritical: false, "SUBFRAME_BOLTS_ERROR");
		}
		try
		{
			((Component)base.transform.Find("MiscParts/pivot_exhaust_muffler")).gameObject.AddComponent<SatsumaExhaustMufflerFix>();
		}
		catch (Exception ex20)
		{
			ExceptionManager.New(ex20, isCritical: false, "EXHAUST_MUFFLER_FIX_ERROR");
		}
		try
		{
			GameObject.Find("block(Clone)").AddComponent<SatsumaHingeManager>();
		}
		catch (Exception ex21)
		{
			ExceptionManager.New(ex21, isCritical: false, "SATSUMA_BLOCK_FIND_FAILURE");
		}
		try
		{
			((Component)base.transform.Find("DriverHeadPivot")).gameObject.AddComponent<SatsumaHingeManager>();
		}
		catch (Exception ex22)
		{
			ExceptionManager.New(ex22, isCritical: false, "SATSUMA_DRIVER_HEAD_PIVOT_FAILURE");
		}
		// У WreckMP цикл MOP не вмикає транспорт назад, тому й не вимикаємо
		if (MopSettings.Mode != PerformanceMode.Safe && IsActive && !CompatibilityManager.IsWreckMP)
		{
			ForceToggleUnityCar(enabled: false);
		}
		if (MopSettings.GenerateToggledItemsListDebug)
		{
			ToggledItemsListGenerator.CreateSatsumaList(disableableObjects);
		}
		if (!CompatibilityManager.IsWreckMP)
		{
			rb.isKinematic = true;
		}
	}

	internal override void ToggleActive(bool enabled)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		if (IsPlayerInThisCar())
		{
			enabled = true;
		}
		if (!AfterFirstEnable && enabled)
		{
			AfterFirstEnable = true;
		}
		if ((Object)(object)drivingAI != (Object)null && ((Behaviour)drivingAI).enabled)
		{
			enabled = true;
		}
		if (IsSatsumaInParcFerme && !renderers[0].enabled)
		{
			RenderersCulling(enabled);
		}
		if (!RulesManager.Instance.SpecialRules.SatsumaIgnoreRenderers)
		{
			bool enabled2 = false;
			if (IsKeyInserted())
			{
				enabled2 = lightSelection != null && lightSelection.Value > 0;
			}
			ToggleDashIllumination(enabled2);
		}
		if ((Object)(object)base.gameObject == (Object)null || ((Component)disableableObjects[0]).gameObject.activeSelf == enabled)
		{
			return;
		}
		if (!enabled)
		{
			lastGoodRotation = base.transform.rotation;
			lastGoodPosition = base.transform.position;
		}
		if (!GameFixes.Instance.HoodFixDone)
		{
			enabled = true;
		}
		for (int i = 0; i < disableableObjects.Length; i++)
		{
			if (!((Object)(object)disableableObjects[i] == (Object)null))
			{
				bool active = IsSatsumaInParcFerme || enabled;
				((Component)disableableObjects[i]).gameObject.SetActive(active);
			}
		}
		RenderersCulling(enabled);
	}

	public override void ToggleUnityCar(bool enabled)
	{
		if ((!enabled && IsSatsumaInInspectionArea) || IsRopeHooked() || !IsOnGround())
		{
			enabled = true;
		}
		base.ToggleUnityCar(enabled);
		SaveCarPosition(enabled);
	}

	public override void ForceToggleUnityCar(bool enabled)
	{
		base.ForceToggleUnityCar(enabled);
		SaveCarPosition(enabled);
	}

	private void SaveCarPosition(bool enabled)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (!enabled && !lastGoodRotationSaved)
		{
			lastGoodRotationSaved = true;
			lastGoodRotation = base.transform.localRotation;
			lastGoodPosition = base.transform.localPosition;
		}
		if (enabled)
		{
			lastGoodRotationSaved = false;
		}
		rb.constraints = (RigidbodyConstraints)((!enabled) ? 14 : 0);
	}

	public override bool IsOnGround()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (!((Behaviour)wheel).enabled)
		{
			Vector3 velocity = rb.velocity;
			if ((velocity).magnitude > 0.2f)
			{
				framesLeftToSkipForGroundCheckDueToFlight = 30;
			}
			if (framesLeftToSkipForGroundCheckDueToFlight > 0)
			{
				framesLeftToSkipForGroundCheckDueToFlight--;
				return false;
			}
			if (drivetrain.torque == 0f)
			{
				velocity = rb.velocity;
				return (velocity).sqrMagnitude <= 0.2f;
			}
			return false;
		}
		return wheel.onGroundDown;
	}

	internal Transform[] GetDisableableChilds()
	{
		Transform[] array = (from t in base.gameObject.GetComponentsInChildren<Transform>(true)
			where ((Object)((Component)t).gameObject).name.ContainsAny(whiteList)
			select t).ToArray();
		if (RulesManager.Instance.GetList<IgnoreRule>().Count > 0)
		{
			array = array.Where((Transform t) => !RulesManager.Instance.IsObjectInIgnoreList(((Component)t).gameObject)).ToArray();
		}
		return array;
	}

	private bool IsHoodAttached()
	{
		return pivotHood.childCount > 0;
	}

	private void RenderersCulling(bool enabled)
	{
		if (RulesManager.Instance.SpecialRules.SatsumaIgnoreRenderers)
		{
			enabled = true;
		}
		for (int i = 0; i < renderers.Count; i++)
		{
			try
			{
				if (!((Object)(object)renderers[i] == (Object)null) && !((Object)(object)((Component)((Component)renderers[i]).transform.root).gameObject != (Object)(object)base.gameObject))
				{
					renderers[i].enabled = enabled;
				}
			}
			catch (Exception ex)
			{
				ExceptionManager.New(ex, isCritical: true, "SATSUMA_RENDERER_TOGGLE_ISSUE");
			}
		}
	}

	public void ForceRotation()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (MopSettings.Mode != PerformanceMode.Safe && !((Object)(object)carDynamics == (Object)null) && !IsPlayerInThisCar() && !IsRopeHooked() && !hasBeenMovedByFleetari && !((Behaviour)carDynamics).enabled)
		{
			base.transform.localRotation = lastGoodRotation;
			base.transform.localPosition = lastGoodPosition;
		}
	}

	public bool IsKeyInserted()
	{
		if ((Object)(object)key == (Object)null)
		{
			return true;
		}
		return key.activeSelf;
	}

	public void ToggleElements(float distance)
	{
		try
		{
			bool flag = distance < 2f;
			bool flag2 = distance <= 10f * MopSettings.ActiveDistanceMultiplicationValue;
			bool flag3 = distance <= 20f * MopSettings.ActiveDistanceMultiplicationValue;
			if (Toggle == new ToggleHandler(base.IgnoreToggle) || IsKeyInserted() || IsSatsumaInInspectionArea || IsMoving() || ((Object)(object)drivingAI != (Object)null && ((Behaviour)drivingAI).enabled))
			{
				flag = true;
				flag2 = true;
				flag3 = true;
			}
			for (int i = 0; i < this.satsumaOnActionObjects.Count; i++)
			{
				SatsumaOnActionObjects satsumaOnActionObjects = this.satsumaOnActionObjects[i];
				if (satsumaOnActionObjects == null)
				{
					continue;
				}
				PlayMakerFSM fSM = satsumaOnActionObjects.FSM;
				if ((Object)(object)fSM != (Object)null)
				{
					switch (satsumaOnActionObjects.EnableOn)
					{
					case SatsumaEnableOn.OnEngine:
						((Behaviour)fSM).enabled = flag;
						break;
					case SatsumaEnableOn.OnPlayerClose:
						((Behaviour)fSM).enabled = flag2;
						break;
					case SatsumaEnableOn.OnPlayerFar:
						((Behaviour)fSM).enabled = flag3;
						break;
					}
				}
				GameObject val = satsumaOnActionObjects.GameObject;
				if ((Object)(object)val != (Object)null)
				{
					switch (satsumaOnActionObjects.EnableOn)
					{
					case SatsumaEnableOn.OnEngine:
						val.SetActive(flag);
						break;
					case SatsumaEnableOn.OnPlayerClose:
						val.SetActive(flag2);
						break;
					case SatsumaEnableOn.OnPlayerFar:
						val.SetActive(flag3);
						break;
					}
				}
			}
			if (flag)
			{
				if (maskedFixStages < 2)
				{
					for (int j = 0; j < maskedElements.Count; j++)
					{
						GameObject val2 = maskedElements.ElementAt(j).Key;
						if (!((Object)(object)val2 == (Object)null))
						{
							switch (maskedFixStages)
							{
							case 0:
								val2.SetActive(true);
								break;
							case 1:
								val2.SetActive(maskedElements.ElementAt(j).Value);
								break;
							}
						}
					}
					maskedFixStages++;
				}
			}
			else
			{
				cooldownTick.SetActive(false);
			}
			if (flag2)
			{
				if (!renderersOnCloseEnabled)
				{
					renderersOnCloseEnabled = true;
					RenderersCulling(enabled: true);
				}
			}
			else
			{
				renderersOnCloseEnabled = false;
			}
			if (flag3)
			{
				hasBeenMovedByFleetari = false;
				UnglueAll();
			}
		}
		catch (Exception ex)
		{
			ExceptionManager.New(ex, isCritical: true, "SATSUMA_TOGGLE_ELEMENTS_ERROR");
		}
	}

	private void ToggleDashIllumination(bool enabled)
	{
		if (dashboardMaterials != null && (dashboardMaterials[0].GetFloat("_Intensity") != 0f || enabled) && !(dashboardMaterials[0].GetFloat("_Intensity") == 0.2f && enabled))
		{
			for (int i = 0; i < dashboardMaterials.Count; i++)
			{
				dashboardMaterials[i].SetFloat("_Intensity", enabled ? 0.2f : 0f);
			}
		}
	}

	public GameObject GetCarBody()
	{
		return ((Component)base.transform.Find("Body/car body(xxxxx)")).gameObject;
	}

	public void FleetariIsMovingCar()
	{
		hasBeenMovedByFleetari = true;
	}

	internal void AddPart(SatsumaBoltsAntiReload i)
	{
		satsumaBoltsAntiReloads.Add(i);
	}

	private void UnglueAll()
	{
		if (partsUnglued)
		{
			return;
		}
		partsUnglued = true;
		List<SatsumaBoltsAntiReload> list = new List<SatsumaBoltsAntiReload>();
		for (int i = 0; i < satsumaBoltsAntiReloads.Count; i++)
		{
			if ((Object)(object)satsumaBoltsAntiReloads[i] == (Object)null)
			{
				list.Add(satsumaBoltsAntiReloads[i]);
			}
			else
			{
				satsumaBoltsAntiReloads[i]?.Unglue();
			}
		}
		ModConsole.Log($"[MOP] Found {list.Count} broken SatsumaBoltsAntiReload.");
		foreach (SatsumaBoltsAntiReload item in list)
		{
			satsumaBoltsAntiReloads.Remove(item);
		}
	}

	public void OnSaveGlueAll()
	{
		for (int i = 0; i < satsumaBoltsAntiReloads.Count; i++)
		{
			if (!((Object)(object)satsumaBoltsAntiReloads[i] == (Object)null))
			{
				((Behaviour)satsumaBoltsAntiReloads[i]).enabled = true;
				satsumaBoltsAntiReloads[i].Glue();
				PlayMakerFSM playMaker = ((Component)satsumaBoltsAntiReloads[i]).gameObject.GetPlayMaker("Removal");
				if ((playMaker != null))
				{
					Object.Destroy((Object)(object)playMaker);
				}
			}
		}
		ModConsole.Log("[MOP] Glued all Satsuma parts.");
	}

	private List<Renderer> GetRenderersToDisable()
	{
		List<Renderer> list = (from r in ((Component)base.gameObject.transform).GetComponentsInChildren<Renderer>(true)
			where !((Object)((Component)r).gameObject).name.ContainsAny(ignoredRendererNames)
			select r).ToList();
		if (RulesManager.Instance.GetList<IgnoreRule>().Count > 0)
		{
			list = list.Where((Renderer r) => !RulesManager.Instance.IsObjectInIgnoreList(((Component)r).gameObject)).ToList();
		}
		List<Renderer> list2 = new List<Renderer>();
		foreach (Renderer item in list)
		{
			try
			{
				MeshFilter component = ((Component)item).GetComponent<MeshFilter>();
				if (!(component != null) || !(((Object)component.sharedMesh).name == "Cube") || component.mesh.subMeshCount != 1 || component.mesh.vertexCount != 24)
				{
					list2.Add(item);
				}
			}
			catch
			{
			}
		}
		return list2;
	}

	protected override void ApplyHingeManager()
	{
	}

	private void BoltsFix()
	{
		satsumaBoltsAntiReloads = new List<SatsumaBoltsAntiReload>();
		GameObject[] array = (from obj in Resources.FindObjectsOfTypeAll<GameObject>()
			where ((Object)obj).name == "BoltPM"
			select obj).ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			Transform val = array[i].transform.parent;
			if (((Object)val).name.EqualsAny("Bolts", "_Motor", "water_pump_pulley_mesh", "Hooks", "hooks"))
			{
				val = ((!((Object)((Component)val.parent).gameObject).name.EqualsAny("water_pump_pulley_mesh", "Hooks", "hooks")) ? val.parent : val.parent.parent);
			}
			else if (((Object)val).name.ContainsAny("Masked", "ValveAdjust"))
			{
				val = val.parent.parent;
			}
			else if (((Object)val).name.StartsWith("IK_wishbone_"))
			{
				string text = ((Object)((Component)val).gameObject).name.Replace("IK_wishbone_", "");
				val = val.Find("wishbone " + text + "(xxxxx)");
			}
			if (!((Object)val).name.ContainsAny("bolts_shock", "shock_bottom", "halfshaft_", "pivot_steering_arm_", "OFFSET", "pivot_shock_") && (!(((Object)val).name == "Pivot") || !((Object)((Component)val.parent).gameObject).name.StartsWith("alternator")) && !(((Object)((Component)val).gameObject).name == "hood(Clone)") && (Object)(object)((Component)val).gameObject.GetComponent<SatsumaBoltsAntiReload>() == (Object)null)
			{
				((Component)val).gameObject.AddComponent<SatsumaBoltsAntiReload>();
			}
		}
		array = (from g in Resources.FindObjectsOfTypeAll<GameObject>()
			where ((Object)g).name == "halfshaft(xxxxx)"
			select g).ToArray();
		foreach (GameObject val2 in array)
		{
			if ((Object)(object)val2.GetComponent<SatsumaBoltsAntiReload>() == (Object)null)
			{
				val2.AddComponent<SatsumaBoltsAntiReload>();
			}
		}
		GameObject.Find("block(Clone)").AddComponent<SatsumaBoltsAntiReload>();
		((Component)base.transform.Find("Chassis/steering rod fr(xxxxx)")).gameObject.AddComponent<SatsumaBoltsAntiReload>();
		((Component)base.transform.Find("Chassis/steering rod fl(xxxxx)")).gameObject.AddComponent<SatsumaBoltsAntiReload>();
		((Component)base.transform.Find("MiscParts/fuel line(xxxxx)")).gameObject.AddComponent<SatsumaBoltsAntiReload>();
		ModConsole.Log($"[MOP] Found {satsumaBoltsAntiReloads.Count} bolts.");
		if (satsumaBoltsAntiReloads.Count < 163)
		{
			ModConsole.Log($"<color=yellow>[MOP] Only {satsumaBoltsAntiReloads.Count} out of expected {163} have been reset!</color>");
		}
	}

	protected override void LoadColliders()
	{
	}
}
}
