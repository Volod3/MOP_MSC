using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HutongGames.PlayMaker;
using MOP.Common;
using MOP.Common.Enumerations;
using MOP.DebugTools;
using MOP.FSM.Actions;
using MOP.Helpers;
using MOP.Items;
using MOP.Managers;
using MOP.Rules;
using MOP.Rules.Types;
using MOP.Vehicles;
using MOP.Vehicles.Cases;
using MOP.WorldObjects;
using MOP.FSM;
using MSCLoader;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MOP
{
internal class Hypervisor : MonoBehaviour
{
	private static Hypervisor instance;

	private Transform player;

	private PlaceManager placeManager;

	private WorldObjectManager worldObjectManager;

	private bool isPlayerAtYard;

	private Vector3 lastPlayerPosition;

	private bool hasLastPlayerPosition;

	// Стрибок позиції гравця між двома тіками (0.7 с) більший за це значення вважається телепортом.
	private const float TeleportDistance = 100f;

	private bool inSectorMode;

	private readonly CharacterController playerController;

	private bool itemInitializationDelayDone;

	private bool isFinishedCheckingSatsuma;

	private const int WaitForPhysicsToSettleTime = 2;

	private const int WaitForSatsumaCheckTime = 10;

	private const int LoadScreenWorkaroundTime = 20;

	private readonly LoadScreen loadScreen;

	private readonly Queue<ItemBehaviour> itemsToRemove = new Queue<ItemBehaviour>();

	private readonly Queue<ItemBehaviour> itemsToEnable = new Queue<ItemBehaviour>();

	private GameObject computerSystem;

	private float distance;

	private float toggleDistance;

	private readonly string[] trafficVehicleRoots = new string[3] { "NPC_CARS", "TRAFFIC", "RALLY" };

	private GameObject traffic;

	private GameObject trafficHighway;

	private GameObject trafficDirt;

	private GameObject dumbObjectsParent;

	private IEnumerator currentDelayedSaveRoutine;

	private IEnumerator currentLoop;

	private const int MinimumItemDistance = 10;

	private const int MinimumItemOutsideDistance = 30;

	private const int DefaultItemToggleDistance = 75;

	private const int DummyItemDistane = 200;

	private const int MinimumVehicleDistance = 20;

	private const int MinimumVehicleOutsideDistance = 50;

	private const int DefaultVehicleDistance = 125;

	private const int PerformanceModeVehicleDistance = 30;

	private const int MinimumPlaceDistance = 175;

	private int ticks;

	private int lastTick;

	private int retries;

	private const int MaxRetries = 3;

	private bool restartSucceedMessaged;

	private IEnumerator currentControlCoroutine;

	private readonly IEnumerator loadScreenWorkaround;

	public static Hypervisor Instance => instance;

	public string[] TrafficVehicleRoots => trafficVehicleRoots;

	public int Tick => ticks;

	public Transform DumbObjectParent => dumbObjectsParent.transform;

	private Hypervisor()
	{
		instance = this;
		if (RulesManager.Instance == null)
		{
			ModConsole.LogError("[MOP] Rule Files haven't been loaded! Please exit to the main menu and start the game again.");
			return;
		}
		MopSettings.LoadedOnce = true;
		try
		{
			GameObject val = Object.Instantiate<GameObject>(MOP.LoadAssetBundle());
			loadScreen = val.AddComponent<LoadScreen>();
			loadScreen.Activate();
			loadScreenWorkaround = InfiniteLoadscreenWorkaround();
			((MonoBehaviour)this).StartCoroutine(loadScreenWorkaround);
		}
		catch (Exception ex)
		{
			ExceptionManager.New(ex, isCritical: false, "LOAD_SCREEN_ERROR");
		}
		playerController = GameObject.Find("PLAYER").GetComponent<CharacterController>();
		((Collider)playerController).enabled = false;
		FsmManager.PlayerInMenu = true;
		if (!RulesManager.Instance.LoadRules)
		{
			RulesManager.Instance.ResetLists();
		}
		ExceptionManager.SessionTimeStart = DateTime.Now;
		((MonoBehaviour)this).StartCoroutine(DelayedInitializaitonRoutine());
	}

	private IEnumerator DelayedInitializaitonRoutine()
	{
		int j;
		for (j = 0; j < 200; j++)
		{
			yield return null;
		}
		CompatibilityManager.RefreshWreckMP();
		CheckIfSatsumaIsLoaded();
		j = 0;
		while (j < 10 && !isFinishedCheckingSatsuma)
		{
			yield return (object)new WaitForSeconds(1f);
			int num = j + 1;
			j = num;
		}
		Initialize();
	}

	private void CheckIfSatsumaIsLoaded()
	{
		bool flag = false;
		if (CompatibilityManager.IsWreckMP)
		{
			// WreckMP-safe: не перезапускаємо сцену і не перевіряємо збереження Satsuma
			isFinishedCheckingSatsuma = true;
			return;
		}
		if (SaveManager.IsCarAssembledWithMSCEditor())
		{
			ModUI.ShowMessage("MSCEditor (or another third-party software) has been used to assemble the car. This might cause MOP to not work as intended.", "MOP - Warning");
		}
		else
		{
			try
			{
				flag = SaveManager.IsSatsumaLoadedCompletely();
			}
			catch (Exception ex)
			{
				ExceptionManager.New(ex, isCritical: true, "SATSUMA_IS_LOADED_ERROR");
			}
			if (MopSettings.ForceLoadRestart)
			{
				flag = false;
			}
			if (!flag)
			{
				if (MopSettings.GameFixStatus == GameFixStatus.None)
				{
					((MonoBehaviour)this).StartCoroutine(GameRestartCoroutine());
					return;
				}
				ModUI.ShowMessage("Satsuma has not been fully loaded by the game!\n\nConsider restarting the game in order to avoid any issues.", "MOP");
			}
		}
		isFinishedCheckingSatsuma = true;
	}

	private IEnumerator GameRestartCoroutine()
	{
		GameObject mscloaderLoadscreen = ((Component)GameObject.Find("MSCLoader Canvas loading").transform.Find("MSCLoader loading dialog")).gameObject;
		ModConsole.Log("[MOP] Waiting for the MSCLoader to finish to load...");
		while (mscloaderLoadscreen.activeSelf)
		{
			yield return null;
		}
		yield return null;
		MopSettings.GameFixStatus = GameFixStatus.DoFix;
		ModConsole.Log("[MOP] Attempting to restart the scene...");
		Application.LoadLevel(1);
	}

	private void Initialize()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0513: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_067d: Unknown result type (might be due to invalid IL or missing references)
		ModConsole.Log("[MOP] Loading MOP...");
		dumbObjectsParent = new GameObject("MOP_DumbObjects");
		dumbObjectsParent.transform.SetParent(((Component)this).transform);
		worldObjectManager = new WorldObjectManager();
		player = GameObject.Find("PLAYER").transform;
		try
		{
			((Component)this).gameObject.AddComponent<GameFixes>();
		}
		catch (Exception ex)
		{
			ExceptionManager.New(ex, isCritical: false, $"GAME_FIXES_INITIALIZAITON | {ex}");
		}
		try
		{
			VehicleManager.Instance.Initialize();
		}
		catch (Exception exVm)
		{
			ExceptionManager.New(exVm, isCritical: false, "VEHICLE_MANAGER_INIT_ERROR");
		}
		try
		{
			worldObjectManager.Add("CABIN", DisableOn.Distance).MinimumToggleDistance = 300;
			worldObjectManager.Add("COTTAGE", DisableOn.Distance, 400).MinimumToggleDistance = 400;
			worldObjectManager.Add("DANCEHALL", DisableOn.Distance, 500);
			worldObjectManager.Add("PERAJARVI", DisableOn.IgnoreInQualityMode, 600).MinimumToggleDistance = 600;
			worldObjectManager.Add("SOCCER", DisableOn.Distance);
			worldObjectManager.Add("WATERFACILITY", DisableOn.Distance, 300).MinimumToggleDistance = 300;
			worldObjectManager.Add("StrawberryField", DisableOn.Distance, 400);
			worldObjectManager.Add("MAP/Buildings/DINGONBIISI", DisableOn.IgnoreInBalancedAndAbove, 400);
			worldObjectManager.Add("RALLY/PartsSalesman", DisableOn.Distance, 400);
			worldObjectManager.Add("LakeSmallBottom1", DisableOn.Distance, 500);
			worldObjectManager.Add("machine", DisableOn.Distance, 200, ToggleModes.Simple, silent: true);
			SkidmarkObject generic = new SkidmarkObject(GameObject.Find("Skidmarks"), 0);
			worldObjectManager.Add(generic);
			ModConsole.Log("[MOP] World objects (1) loaded");
		}
		catch (Exception ex2)
		{
			ExceptionManager.New(ex2, isCritical: false, "WORLD_OBJECTS_1_INITIALIZAITON_FAIL");
		}
		placeManager = new PlaceManager();
		try
		{
			GameFixes.Instance.MainFixes();
		}
		catch (Exception exGf)
		{
			ExceptionManager.New(exGf, isCritical: false, "MAIN_FIXES_ERROR");
		}
		try
		{
			worldObjectManager.Add("NPC_CARS", DisableOn.PlayerInHome);
			worldObjectManager.Add("TRAFFIC", DisableOn.PlayerInHome);
			worldObjectManager.Add("VehiclesHighway", DisableOn.PlayerInHome | DisableOn.DoNotEnableWhenLeavingHome);
			worldObjectManager.Add("VehiclesDirtRoad", DisableOn.PlayerInHome);
			worldObjectManager.Add("TRAIN", DisableOn.PlayerInHome | DisableOn.IgnoreInQualityMode);
			worldObjectManager.Add("Buildings", DisableOn.PlayerInHome);
			worldObjectManager.Add("TrafficSigns", DisableOn.PlayerInHome);
			worldObjectManager.Add("StreetLights", DisableOn.PlayerInHome);
			worldObjectManager.Add("HUMANS", DisableOn.PlayerInHome);
			worldObjectManager.Add("TRACKFIELD", DisableOn.PlayerInHome);
			worldObjectManager.Add("SkijumpHill", DisableOn.PlayerInHome | DisableOn.IgnoreInQualityMode);
			worldObjectManager.Add("Factory", DisableOn.PlayerInHome);
			worldObjectManager.Add("WHEAT", DisableOn.PlayerInHome);
			worldObjectManager.Add("RAILROAD", DisableOn.PlayerInHome);
			worldObjectManager.Add("AIRPORT", DisableOn.PlayerInHome);
			worldObjectManager.Add("RAILROAD_TUNNEL", DisableOn.PlayerInHome);
			worldObjectManager.Add("PierDancehall", DisableOn.PlayerInHome);
			worldObjectManager.Add("PierRiver", DisableOn.PlayerInHome);
			worldObjectManager.Add("PierStore", DisableOn.PlayerInHome);
			worldObjectManager.Add("BRIDGE_dirt", DisableOn.PlayerInHome);
			worldObjectManager.Add("BRIDGE_highway", DisableOn.PlayerInHome);
			worldObjectManager.Add("BirdTower", DisableOn.Distance, 400);
			worldObjectManager.Add("RYKIPOHJA", DisableOn.PlayerInHome);
			worldObjectManager.Add("COMPUTER", DisableOn.PlayerAwayFromHome, 200, ToggleModes.Simple, silent: true);
			ModConsole.Log("[MOP] World objects (2) loaded");
		}
		catch (Exception ex3)
		{
			ExceptionManager.New(ex3, isCritical: false, "WORLD_OBJECTS_2_INITIALIZAITON_FAIL");
		}
		try
		{
			GameObject.Find("INSPECTION").AddComponent<SatsumaInArea>().Initialize(new Vector3(20f, 20f, 20f));
		}
		catch (Exception ex4)
		{
			ExceptionManager.New(ex4, isCritical: false, "SATSUMA_AREA_CHECK_INSPECTION_FAIL");
		}
		try
		{
			GameObject.Find("REPAIRSHOP/Lifter/Platform").AddComponent<SatsumaInArea>().Initialize(new Vector3(5f, 5f, 5f));
		}
		catch (Exception ex5)
		{
			ExceptionManager.New(ex5, isCritical: false, "SATSUMA_AREA_CHECK_REPAIRSHOP_FAIL");
		}
		try
		{
			GameObject val = new GameObject("MOP_ParcFermeTrigger");
			val.transform.parent = GameObject.Find("RALLY").transform.Find("Scenery");
			val.transform.position = new Vector3(-1383f, 3f, 1260f);
			val.AddComponent<SatsumaInArea>().Initialize(new Vector3(41f, 12f, 35f));
		}
		catch (Exception ex6)
		{
			ExceptionManager.New(ex6, isCritical: false, "PARC_FERME_TRIGGER_FAIL");
		}
		ModConsole.Log("[MOP] Satsuma triggers loaded");
		try
		{
			if ((GameObject.Find("tv(Clo01)") != null))
			{
				string[] array = new string[11]
				{
					"tv(Clo01)", "chair(Clo02)", "chair(Clo05)", "bench(Clo01)", "bench(Clo02)", "table(Clo02)", "table(Clo03)", "table(Clo04)", "table(Clo05)", "desk(Clo01)",
					"arm chair(Clo01)"
				};
				for (int i = 0; i < array.Length; i++)
				{
					GameObject val2 = GameObject.Find(array[i]);
					if ((val2 != null))
					{
						val2.transform.parent = null;
						worldObjectManager.Add(val2, DisableOn.Distance, 100, ToggleModes.Renderer);
					}
				}
				ModConsole.Log("[MOP] Jokke's furnitures found and loaded");
			}
		}
		catch (Exception ex7)
		{
			ExceptionManager.New(ex7, isCritical: false, "JOKKE_FURNITURE_ERROR");
		}
		try
		{
			GameObject val3 = GameObject.Find("JOBS/HayBales");
			if ((Object)(object)val3 != (Object)null)
			{
				val3.GetComponent<PlayMakerFSM>().Fsm.RestartOnEnable = false;
				foreach (Transform componentInChild in ((Component)val3.transform).GetComponentInChildren<Transform>())
				{
					((Component)componentInChild).gameObject.AddComponent<ItemBehaviour>();
				}
			}
		}
		catch (Exception ex8)
		{
			ExceptionManager.New(ex8, isCritical: false, "HAYBALES_FIX_ERROR");
		}
		try
		{
			foreach (GameObject item in from g in Resources.FindObjectsOfTypeAll<GameObject>()
				where ((Object)g).name == "LogwallLarge"
				select g)
			{
				worldObjectManager.Add(item, DisableOn.Distance, 300).MinimumToggleDistance = 200;
			}
		}
		catch (Exception ex9)
		{
			ExceptionManager.New(ex9, isCritical: false, "LOGWALL_LOAD_ERROR");
		}
		try
		{
			if (MopSettings.Mode != 0)
			{
				GameObject gameObject = ((Component)GameObject.Find("PERAJARVI").transform.Find("CHURCH")).gameObject;
				gameObject.transform.parent = null;
				GameObject gameObject2 = ((Component)gameObject.transform.Find("LOD")).gameObject;
				((Behaviour)gameObject.GetComponent<PlayMakerFSM>()).enabled = false;
				worldObjectManager.Add(gameObject2, DisableOn.Distance, 300).MinimumToggleDistance = 200;
			}
		}
		catch (Exception ex10)
		{
			ExceptionManager.New(ex10, isCritical: false, "CHURCH_LOD_ERROR");
		}
		try
		{
			if (MopSettings.Mode == PerformanceMode.Quality)
			{
				((Component)GameObject.Find("PERAJARVI").transform.Find("TerraceHouse")).transform.parent = null;
			}
		}
		catch (Exception ex11)
		{
			ExceptionManager.New(ex11, isCritical: false, "LAKE_HOUSE_ERROR");
		}
		try
		{
			Transform vehiclesHighway = GameObject.Find("TRAFFIC").transform.Find("VehiclesHighway");
			foreach (Transform item2 in from f in ((Component)vehiclesHighway).GetComponentsInChildren<Transform>(true)
				where (Object)(object)f.parent == (Object)(object)vehiclesHighway
				select f)
			{
				worldObjectManager.Add(((Component)item2).gameObject, DisableOn.Distance, 600, ToggleModes.MultipleRenderers).MinimumToggleDistance = 400;
			}
			((Component)vehiclesHighway).gameObject.SetActive(true);
		}
		catch (Exception ex12)
		{
			ExceptionManager.New(ex12, isCritical: false, "TRAFFIC_VEHICLES_ERROR");
		}
		try
		{
			worldObjectManager.Add(((Component)GameObject.Find("TRAFFIC").transform.Find("VehiclesDirtRoad/Rally/FITTAN")).gameObject, DisableOn.Distance, 600, ToggleModes.MultipleRenderers).MinimumToggleDistance = 400;
		}
		catch (Exception ex13)
		{
			ExceptionManager.New(ex13, isCritical: false, "FITTAN_RENDERERS_ERROR");
		}
		try
		{
			if (MopSettings.Mode >= PerformanceMode.Quality)
			{
				Transform transform = GameObject.Find("CABIN").transform;
				transform.Find("Cabin").parent = null;
				transform.Find("BurntHouse").parent = null;
			}
		}
		catch (Exception ex14)
		{
			ExceptionManager.New(ex14, isCritical: false, "CABIN_DETAILS_QUALITY");
		}
		try
		{
			if (MopSettings.Mode >= PerformanceMode.Balanced)
			{
				GameObject.Find("COTTAGE").transform.Find("MESH").parent = null;
			}
		}
		catch (Exception ex15)
		{
			ExceptionManager.New(ex15, isCritical: false, "COTTAGE_DETAILS_QUALITY");
		}
		try
		{
			if (MopSettings.Mode >= PerformanceMode.Balanced)
			{
				GameObject.Find("DANCEHALL").transform.Find("Building").parent = null;
			}
		}
		catch (Exception ex16)
		{
			ExceptionManager.New(ex16, isCritical: false, "DANCEHALL_BULDINGS_VISIBILITY_ERROR");
		}
		try
		{
			ItemsManager.Instance.Initialize();
			ModConsole.Log("[MOP] Items class initialized");
		}
		catch (Exception ex17)
		{
			ExceptionManager.New(ex17, isCritical: true, "ITEMS_CLASS_ERROR");
		}
		HookPreSaveGame();
		ModConsole.Log("[MOP] Loading rules...");
		int missingToggleObjects = 0;
		List<string> missingToggleNames = new List<string>();
		foreach (ToggleRule item3 in RulesManager.Instance.GetList<ToggleRule>())
		{
			try
			{
				GameObject val4 = GameObject.Find(item3.ObjectName);
				if ((Object)(object)val4 == (Object)null)
				{
					if (CompatibilityManager.IsWreckMP)
					{
						missingToggleObjects++;
						if (missingToggleNames.Count < 15)
						{
							missingToggleNames.Add(item3.ToggleMode + " " + item3.ObjectName);
						}
					}
					else
					{
						ModConsole.LogError($"[MOP] Couldn't find {item3.ToggleMode} {item3.ObjectName}");
					}
				}
				else if (item3.ToggleMode == ToggleModes.Simple || item3.ToggleMode == ToggleModes.Renderer)
				{
					worldObjectManager.Add(val4, DisableOn.Distance, 200, item3.ToggleMode);
				}
				else if (item3.ToggleMode == ToggleModes.Item)
				{
					if ((Object)(object)val4.GetComponent<ItemBehaviour>() == (Object)null)
					{
						val4.AddComponent<ItemBehaviour>();
					}
				}
				else if (item3.ToggleMode == ToggleModes.Vehicle || item3.ToggleMode == ToggleModes.VehiclePhysics)
				{
					Vehicle vehicle = new Vehicle(item3.ObjectName);
					VehicleManager.Instance.Add(vehicle);
					if (item3.ToggleMode == ToggleModes.VehiclePhysics)
					{
						vehicle.Toggle = vehicle.ToggleUnityCar;
					}
				}
			}
			catch (Exception ex18)
			{
				ExceptionManager.New(ex18, isCritical: false, "TOGGLE_RULES_LOAD_ERROR");
			}
		}
		if (missingToggleObjects > 0)
		{
			ModConsole.LogWarning("[MOP] WreckMP: " + missingToggleObjects + " toggle-rule objects were not found (skipped). First ones: " + string.Join(", ", missingToggleNames.ToArray()));
		}
		foreach (ChangeParentRule item4 in RulesManager.Instance.GetList<ChangeParentRule>())
		{
			try
			{
				GameObject val5 = GameObject.Find(item4.ObjectName);
				if ((Object)(object)val5 == (Object)null)
				{
					throw new Exception("Object " + item4.ObjectName + " doesn't exist.");
				}
				if (item4.NewParentName.ToLower() == "null")
				{
					val5.transform.parent = null;
					continue;
				}
				GameObject val6 = GameObject.Find(item4.NewParentName);
				if ((Object)(object)val6 == (Object)null)
				{
					throw new Exception("Parent " + item4.NewParentName + " doesn't exist.");
				}
				val5.transform.parent = val6.transform;
			}
			catch (Exception ex19)
			{
				ExceptionManager.New(ex19, isCritical: false, "CHANGE_PARENT_RULE_ERROR");
			}
		}
		ModConsole.Log("[MOP] Rules loading complete!");
		try
		{
			((Component)this).gameObject.AddComponent<SectorManager>();
		}
		catch (Exception ex20)
		{
			ExceptionManager.New(ex20, isCritical: true, "SECTOR_MANAGER_ERROR");
		}
		try
		{
			((Component)this).gameObject.AddComponent<DynamicDrawDistance>();
		}
		catch (Exception ex21)
		{
			ExceptionManager.New(ex21, isCritical: false, "DYNAMIC_DRAW_DISTANCE_LOAD_ERROR");
		}
		if (MopSettings.Mode != PerformanceMode.Safe)
		{
			try
			{
				ToggleAll(enabled: false, ToggleAllMode.OnLoad);
			}
			catch (Exception ex22)
			{
				ExceptionManager.New(ex22, isCritical: false, "TOGGLING_ALL_ERROR");
			}
		}
		try
		{
			GameObject val7 = Resources.FindObjectsOfTypeAll<GameObject>().FirstOrDefault((GameObject g) => ((Object)g).name == "COMPUTER");
			if ((Object)(object)val7 != (Object)null)
			{
				computerSystem = ((Component)val7.transform.Find("SYSTEM")).gameObject;
				((Component)GameObject.Find("Systems").transform.Find("OptionsMenu")).gameObject.AddComponent<MopPauseMenuHandler>();
			}
		}
		catch (Exception ex23)
		{
			ExceptionManager.New(ex23, isCritical: false, "COMPUTER_SYSTEM_ERROR");
		}
		try
		{
			traffic = worldObjectManager.Get("TRAFFIC");
			trafficDirt = worldObjectManager.Get("VehiclesDirtRoad");
			trafficHighway = worldObjectManager.Get("VehiclesHighway");
		}
		catch (Exception ex24)
		{
			ExceptionManager.New(ex24, isCritical: false, "TRAFFIC_LOOKUP_ERROR");
		}
		Startup();
		if (MopSettings.GenerateToggledItemsListDebug)
		{
			ToggledItemsListGenerator.CreateWorldList(WorldObjectManager.Instance.GetAll);
			ToggledItemsListGenerator.CreateVehicleList(VehicleManager.Instance.GetAll);
			ToggledItemsListGenerator.CreateItemsList(ItemsManager.Instance.GetAll);
			ToggledItemsListGenerator.CreatePlacesList(PlaceManager.Instance.GetAll);
		}
	}

	public void Startup()
	{
		currentLoop = LoopRoutine();
		((MonoBehaviour)this).StartCoroutine(currentLoop);
		currentControlCoroutine = ControlCoroutine();
		((MonoBehaviour)this).StartCoroutine(currentControlCoroutine);
		ModConsole.Log("<color=green>[MOP] MOD LOADED SUCCESFULLY!</color>");
		Resources.UnloadUnusedAssets();
		GC.Collect();
	}

	private void HookPreSaveGame()
	{
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			IEnumerable<GameObject> source = from obj in Resources.FindObjectsOfTypeAll<GameObject>()
				where ((Object)obj).name.Contains("SAVEGAME")
				select obj;
			int i;
			for (i = 0; i < source.Count(); i++)
			{
				bool flag = false;
				bool flag2 = false;
				GameObject val = source.ElementAt(i);
				if (!val.activeSelf)
				{
					flag = true;
					val.SetActive(true);
				}
				if ((Object)(object)val.transform.parent != (Object)null && ((Object)val.transform.parent).name == "JAIL" && !((Component)val.transform.parent).gameObject.activeSelf)
				{
					flag = true;
					flag2 = true;
					((Component)val.transform.parent).gameObject.SetActive(true);
				}
				val.FsmInject("Mute audio", PreSaveGame);
				val.FsmInject("Wait for click", SaveManager.RemoveReadOnlyAttribute);
				if (flag)
				{
					if (flag2)
					{
						((Component)val.transform.parent).gameObject.SetActive(false);
					}
					else
					{
						val.SetActive(false);
					}
				}
			}
			GameObject val2 = new GameObject("MOP_OnDeathSave");
			val2.transform.parent = GameObject.Find("Systems").transform.Find("Death/GameOverScreen");
			val2.AddComponent<OnDeathBehaviour>().Initialize(OnPlayerDeath);
			i++;
			GameObject val3 = GameObject.Find("Telephone");
			if ((Object)(object)val3 != (Object)null)
			{
				PlayMakerExtensions.GetState(((Component)val3.transform.Find("Logic/UseHandle")).GetComponent<PlayMakerFSM>(), "Pick phone").InsertAction(0, (FsmStateAction)(object)new CustomSuskiLargeFlip());
				i++;
			}
			ModConsole.Log($"[MOP] Hooked {i} save points!");
		}
		catch (Exception ex)
		{
			ExceptionManager.New(ex, isCritical: true, "SAVE_HOOK_ERROR");
		}
	}

	// Смерть гравця. В одиночній грі після смерті йде збереження і вихід у меню, тож робимо PreSaveGame.
	// У мультиплеєрі (WreckMP) сцена НЕ перезавантажується: PreSaveGame зупиняв би цикл MOP назавжди,
	// і після респавну/телепорту частина світу (двір, будинок) лишалась вимкненою.
	public void OnPlayerDeath()
	{
		if (CompatibilityManager.IsWreckMP)
		{
			ModConsole.Log("[MOP] Player died (multiplayer) - MOP keeps running");
			hasLastPlayerPosition = false;
			return;
		}
		PreSaveGame();
	}

	// Синхронізація секторів із позицією гравця; викликається на початку кожного тіка.
	private void SyncPlayerState()
	{
		try
		{
			if ((Object)(object)player == (Object)null || SectorManager.Instance == null)
			{
				return;
			}
			Vector3 position = player.position;
			bool flag = hasLastPlayerPosition && Vector3.Distance(position, lastPlayerPosition) > 100f;
			lastPlayerPosition = position;
			hasLastPlayerPosition = true;
			if (SectorManager.Instance.SyncWithPlayer(position, flag) || flag)
			{
				ModConsole.Log(flag ? "[MOP] Teleport detected - world state refreshed" : "[MOP] Sector state corrected");
			}
		}
		catch (Exception ex)
		{
			ExceptionManager.New(ex, isCritical: false, "PLAYER_SYNC_ERROR");
		}
	}

	public void PreSaveGame()
	{
		ModConsole.Log("[MOP] Initializing Pre-Save Actions...");
		SaveManager.ReleaseSave();
		MopSettings.IsModActive = false;
		((MonoBehaviour)this).StopCoroutine(currentLoop);
		((MonoBehaviour)this).StopCoroutine(currentControlCoroutine);
		SaveManager.RemoveReadOnlyAttribute();
		ItemsManager.Instance.OnSave();
		ToggleAll(enabled: true, ToggleAllMode.OnSave);
		ModConsole.Log("[MOP] Pre-Save Actions Completed!");
	}

	public void DelayedPreSave()
	{
		if (currentDelayedSaveRoutine != null)
		{
			((MonoBehaviour)this).StopCoroutine(currentDelayedSaveRoutine);
		}
		currentDelayedSaveRoutine = DelayedSaveRoutine();
		((MonoBehaviour)this).StartCoroutine(currentDelayedSaveRoutine);
	}

	private IEnumerator DelayedSaveRoutine()
	{
		yield return (object)new WaitForSeconds(1f);
		if (FsmManager.IsSuskiLargeCall())
		{
			PreSaveGame();
		}
	}

	private IEnumerator LoopRoutine()
	{
		MopSettings.IsModActive = true;
		int waitTimer = 0;
		while (MopSettings.IsModActive)
		{
			ticks++;
			if (!IsItemInitializationDone())
			{
				waitTimer++;
				if (waitTimer >= 2)
				{
					FinishLoading();
				}
			}
			SyncPlayerState();
			isPlayerAtYard = ((MOP.ActiveDistance.GetValue() <= 1) ? (Vector3.Distance(player.position, placeManager[0].transform.position) < 100f) : (Vector3.Distance(player.position, placeManager[0].transform.position) < 100f * MopSettings.ActiveDistanceMultiplicationValue));
			if (SectorManager.Instance.IsPlayerInSector())
			{
				inSectorMode = true;
				isPlayerAtYard = true;
			}
			else
			{
				inSectorMode = false;
			}
			yield return null;
			long half2 = worldObjectManager.Count >> 1;
			int j = 0;
			while (j < worldObjectManager.Count)
			{
				if (j == half2)
				{
					yield return null;
				}
				try
				{
					GenericObject genericObject = worldObjectManager[j];
					GameObject gameObject = genericObject.GameObject;
					if ((Object)(object)gameObject == (Object)null)
					{
						worldObjectManager.Remove(genericObject);
					}
					else
					{
						string name = ((Object)gameObject).name;
						if (SectorManager.Instance.IsPlayerInSector() && SectorManager.Instance.SectorRulesContains(name))
						{
							gameObject.SetActive(true);
						}
						else if (CustomExtensions.HasFlag(genericObject.DisableOn, DisableOn.PlayerAwayFromHome) || CustomExtensions.HasFlag(genericObject.DisableOn, DisableOn.PlayerInHome))
						{
							if ((!(name == "NPC_CARS") || !inSectorMode) && (!(name == "COMPUTER") || !computerSystem.activeSelf))
							{
								bool flag = (CustomExtensions.HasFlag(genericObject.DisableOn, DisableOn.PlayerAwayFromHome) ? isPlayerAtYard : (!isPlayerAtYard));
								if (!(CustomExtensions.HasFlag(genericObject.DisableOn, DisableOn.DoNotEnableWhenLeavingHome) && flag) || isPlayerAtYard)
								{
									genericObject.Toggle(CustomExtensions.HasFlag(genericObject.DisableOn, DisableOn.PlayerAwayFromHome) ? isPlayerAtYard : (!isPlayerAtYard));
								}
							}
						}
						else if (CustomExtensions.HasFlag(genericObject.DisableOn, DisableOn.Distance))
						{
							genericObject.Toggle(IsGenericObjectEnabled(genericObject));
						}
					}
				}
				catch (Exception ex)
				{
					ExceptionManager.New(ex, isCritical: false, "WORLD_OBJECT_TOGGLE_ERROR");
				}
				int num = j + 1;
				j = num;
			}
			if (MopSettings.Mode == PerformanceMode.Safe)
			{
				yield return (object)new WaitForSeconds(0.7f);
				continue;
			}
			half2 = ItemsManager.Instance.Count >> 1;
			j = 0;
			while (!CompatibilityManager.IsWreckMP && j < ItemsManager.Instance.Count)
			{
				if (j == half2)
				{
					yield return null;
				}
				if (j >= ItemsManager.Instance.Count)
				{
					break;
				}
				try
				{
					ItemBehaviour itemBehaviour = ItemsManager.Instance[j];
					if ((Object)(object)itemBehaviour == (Object)null || (Object)(object)((Component)itemBehaviour).gameObject == (Object)null)
					{
						itemsToRemove.Enqueue(itemBehaviour);
					}
					else
					{
						float num2 = Vector3.Distance(player.position, ((Component)itemBehaviour).transform.position);
						if ((MopSettings.Mode != 0) ? IsEnabled(num2) : IsEnabled(num2, (FsmManager.IsPlayerInCar() && !isPlayerAtYard) ? 20 : 50))
						{
							itemBehaviour.ToggleChangeFix();
							if (ticks > 1 && !itemBehaviour.WasTransformLoaded)
							{
								itemBehaviour.LoadTransform();
							}
							if (!itemBehaviour.ActiveSelf)
							{
								itemsToEnable.Enqueue(itemBehaviour);
								goto IL_04bd;
							}
						}
						else
						{
							if (itemBehaviour.LodObject != null)
							{
								itemBehaviour.ToggleLOD(num2 < itemBehaviour.LodObject.ToggleDistance);
							}
							if (itemBehaviour.ActiveSelf)
							{
								itemBehaviour.Toggle(enabled: false);
								goto IL_04bd;
							}
						}
					}
					goto end_IL_03b1;
					IL_04bd:
					if ((Object)(object)itemBehaviour.rb != (Object)null && itemBehaviour.rb.IsSleeping() && !CompatibilityManager.IsInBackpack(itemBehaviour))
					{
						itemBehaviour.rb.isKinematic = true;
					}
					end_IL_03b1:;
				}
				catch (Exception ex2)
				{
					ExceptionManager.New(ex2, isCritical: false, "ITEM_TOGGLE_GATHER_ERROR");
				}
				int num = j + 1;
				j = num;
			}
			half2 = VehicleManager.Instance.Count >> 1;
			j = 0;
			while (!CompatibilityManager.IsWreckMP && j < VehicleManager.Instance.Count)
			{
				if (j == half2)
				{
					yield return null;
				}
				try
				{
					Vehicle vehicle = VehicleManager.Instance[j];
					if (vehicle == null)
					{
						VehicleManager.Instance.RemoveAt(j);
					}
					else
					{
						distance = Vector3.Distance(((Component)player).transform.position, vehicle.transform.position);
						toggleDistance = ((MOP.ActiveDistance.GetValue() <= 1) ? 5f : (5f * MopSettings.ActiveDistanceMultiplicationValue));
						switch (vehicle.VehicleType)
						{
						case VehiclesTypes.Satsuma:
							Satsuma.Instance.ToggleElements(distance);
							vehicle.ToggleEventSounds(distance < 3f);
							break;
						case VehiclesTypes.Jonnez:
							vehicle.ToggleEventSounds(distance < 2f);
							break;
						}
						bool flag2 = IsVehicleEnabled(distance);
						vehicle.ToggleUnityCar(IsVehiclePhysicsEnabled(distance, toggleDistance));
						vehicle.Toggle(flag2);
						if (!flag2)
						{
							vehicle.ToggleLOD(distance < 300f);
						}
						else
						{
							vehicle.ToggleLOD(enabled: false);
						}
					}
				}
				catch (Exception ex3)
				{
					ExceptionManager.New(ex3, isCritical: false, $"VEHICLE_TOGGLE_ERROR_{j}");
				}
				int num = j + 1;
				j = num;
			}
			while (itemsToEnable.Count > 0)
			{
				try
				{
					ItemBehaviour itemBehaviour2 = itemsToEnable.Dequeue();
					itemBehaviour2.Toggle(enabled: true);
					itemBehaviour2.ToggleLOD(enabled: false);
				}
				catch (Exception ex4)
				{
					ExceptionManager.New(ex4, isCritical: false, "ITEM_TOGGLE_ENABLE_ERROR");
				}
			}
			int full = placeManager.Count;
			half2 = full >> 1;
			j = 0;
			while (j < full)
			{
				if (j == half2)
				{
					yield return null;
				}
				try
				{
					if (!SectorManager.Instance.IsPlayerInSector() || !SectorManager.Instance.SectorRulesContains(placeManager[j].GetName()))
					{
						placeManager[j].ToggleActive(IsPlaceEnabled(placeManager[j].transform, placeManager[j].GetToggleDistance()));
					}
				}
				catch (Exception ex5)
				{
					ExceptionManager.New(ex5, isCritical: false, $"PLACE_TOGGLE_ERROR_{j}");
				}
				int num = j + 1;
				j = num;
			}
			while (itemsToRemove.Count > 0)
			{
				ItemsManager.Instance.Remove(itemsToRemove.Dequeue());
			}
			yield return (object)new WaitForSeconds(0.7f);
			if (retries > 0 && !restartSucceedMessaged)
			{
				restartSucceedMessaged = true;
				ModConsole.Log("<color=green>[MOP] Restart succeeded!</color>");
			}
		}
	}

	private void Update()
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (!MopSettings.IsModActive)
		{
			return;
		}
		Satsuma.Instance?.ForceRotation();
		if (MopSettings.Mode <= PerformanceMode.Performance || !traffic.activeSelf || (!trafficHighway.activeSelf && !trafficDirt.activeSelf))
		{
			return;
		}
		for (int i = 0; i < VehicleManager.Instance.Count; i++)
		{
			if (VehicleManager.Instance[i] != null && VehicleManager.Instance[i].IsActive && !(Vector3.Distance(Vector3.zero, VehicleManager.Instance[i].transform.position) < 1000f) && VehicleManager.Instance[i].IsTrafficCarInArea())
			{
				VehicleManager.Instance[i].ToggleUnityCar(enabled: true);
			}
		}
	}

	private bool IsEnabled(float distance, float toggleDistance = 75f)
	{
		if (toggleDistance == 0f)
		{
			return false;
		}
		if (inSectorMode)
		{
			toggleDistance = 20f;
		}
		toggleDistance *= MopSettings.ActiveDistanceMultiplicationValue;
		if (inSectorMode)
		{
			if (toggleDistance < 10f)
			{
				toggleDistance = 10f;
			}
		}
		else if (toggleDistance < 30f)
		{
			toggleDistance = 30f;
		}
		return distance < toggleDistance;
	}

	private bool IsGenericObjectEnabled(GenericObject obj)
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (obj.Distance == -1)
		{
			return false;
		}
		float num = obj.Distance;
		if (CustomExtensions.HasFlag(obj.DisableOn, DisableOn.AlwaysUse1xDistance))
		{
			num *= ((MOP.ActiveDistance.GetValue() <= 0) ? 0.5f : 0.1f);
			return Vector3.Distance(((Component)player).transform.position, obj.transform.position) < num;
		}
		if (inSectorMode)
		{
			num *= ((MOP.ActiveDistance.GetValue() <= 0) ? 0.5f : 0.1f);
		}
		num *= MopSettings.ActiveDistanceMultiplicationValue;
		if (num < (float)obj.MinimumToggleDistance && !inSectorMode)
		{
			num = obj.MinimumToggleDistance;
		}
		return Vector3.Distance(((Component)player).transform.position, obj.transform.position) < num;
	}

	private bool IsVehicleEnabled(float distance, float toggleDistance = 125f)
	{
		if (inSectorMode)
		{
			toggleDistance = 20f;
		}
		else if (MopSettings.Mode == PerformanceMode.Performance)
		{
			toggleDistance = 30f;
		}
		toggleDistance *= MopSettings.ActiveDistanceMultiplicationValue;
		if (inSectorMode)
		{
			if (toggleDistance < 20f)
			{
				toggleDistance = 20f;
			}
		}
		else if (toggleDistance < 50f)
		{
			toggleDistance = 50f;
		}
		return distance < toggleDistance;
	}

	private bool IsVehiclePhysicsEnabled(float distance, float toggleDistance = 200f)
	{
		return distance < toggleDistance;
	}

	private bool IsPlaceEnabled(Transform target, float toggleDistance = 200f)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		toggleDistance *= MopSettings.ActiveDistanceMultiplicationValue;
		if (toggleDistance < 175f)
		{
			toggleDistance = 175f;
		}
		return Vector3.Distance(((Component)player).transform.position, target.position) < toggleDistance;
	}

	private IEnumerator ControlCoroutine()
	{
		while (MopSettings.IsModActive)
		{
			yield return (object)new WaitForSeconds(10f);
			if (lastTick == ticks)
			{
				if (retries >= 3)
				{
					ModConsole.LogError("[MOP] Restart attempt failed. Enabling Safe Mode.");
					ModConsole.LogError("[MOP] Please contact mod developer. Please use \"I Found a Bug\" button in MOP settings!");
					try
					{
						ToggleAll(enabled: true);
					}
					catch
					{
					}
					MopSettings.EnableSafeMode();
					break;
				}
				retries++;
				restartSucceedMessaged = false;
				ModConsole.LogWarning($"[MOP] MOP has stopped working! Restart attempt {retries}/{3}...");
				((MonoBehaviour)this).StopCoroutine(currentLoop);
				currentLoop = LoopRoutine();
				((MonoBehaviour)this).StartCoroutine(currentLoop);
			}
			else
			{
				lastTick = ticks;
			}
		}
	}

	public void ToggleAll(bool enabled, ToggleAllMode mode = ToggleAllMode.Default)
	{
		ModConsole.Log("[MOP] Toggling all to " + enabled.ToString().ToUpper() + " in mode " + mode.ToString().ToUpper());
		for (int i = 0; i < worldObjectManager.Count; i++)
		{
			try
			{
				worldObjectManager[i]?.Toggle(enabled);
			}
			catch (Exception ex)
			{
				ExceptionManager.New(ex, isCritical: false, "TOGGLE_ALL_WORLD_OBJECTS_ERROR");
			}
		}
		ModConsole.Log("[MOP] Toggled WORLD OBJECTS");
		if (MopSettings.Mode == PerformanceMode.Safe || CompatibilityManager.IsWreckMP) // WreckMP-safe
		{
			return;
		}
		for (int j = 0; j < ItemsManager.Instance.Count && j < ItemsManager.Instance.Count; j++)
		{
			try
			{
				ItemBehaviour itemBehaviour = ItemsManager.Instance[j];
				itemBehaviour.Toggle(enabled);
				if (mode == ToggleAllMode.OnSave)
				{
					((Component)itemBehaviour).gameObject.SetActive(true);
					itemBehaviour.Freeze();
					itemBehaviour.SaveGame();
					itemBehaviour.ToggleLOD(enabled: false);
				}
			}
			catch (Exception ex2)
			{
				ExceptionManager.New(ex2, isCritical: false, "TOGGLE_ALL_ITEMS_ERROR");
			}
		}
		ModConsole.Log("[MOP] Toggled ITEMS");
		try
		{
			foreach (GameObject item in from g in Resources.FindObjectsOfTypeAll<GameObject>()
				where ((Object)g).name.ContainsAny("kilju", "emptyca", "empty plastic can")
				select g)
			{
				item.GetComponent<ItemBehaviour>()?.ResetKiljuContainer();
				if (mode == ToggleAllMode.OnSave)
				{
					item.SetActive(true);
					item.GetComponent<ItemBehaviour>()?.SaveGame();
				}
			}
		}
		catch (Exception ex3)
		{
			ExceptionManager.New(ex3, isCritical: false, "KILJU_RESET_FORCE_ERROR");
		}
		ModConsole.Log("[MOP] Toggled KILJU");
		for (int k = 0; k < VehicleManager.Instance.Count; k++)
		{
			try
			{
				VehicleManager.Instance[k].Toggle(enabled);
				switch (mode)
				{
				case ToggleAllMode.OnLoad:
					VehicleManager.Instance[k].ForceToggleUnityCar(enabled: false);
					break;
				case ToggleAllMode.OnSave:
					VehicleManager.Instance[k].ToggleUnityCar(enabled);
					VehicleManager.Instance[k].Freeze();
					break;
				}
			}
			catch (Exception ex4)
			{
				ExceptionManager.New(ex4, isCritical: false, $"TOGGLE_ALL_VEHICLE_ERROR_{k}");
			}
		}
		try
		{
			if (mode == ToggleAllMode.OnSave)
			{
				Satsuma.Instance.OnSaveGlueAll();
			}
		}
		catch (Exception ex5)
		{
			ExceptionManager.New(ex5, isCritical: false, "TOGGLE_SATSUMA_GLUE_ALL_ERROR");
		}
		ModConsole.Log("[MOP] Toggled VEHICLES");
		for (int l = 0; l < placeManager.Count; l++)
		{
			try
			{
				placeManager[l].ToggleActive(enabled);
			}
			catch (Exception ex6)
			{
				ExceptionManager.New(ex6, isCritical: false, $"TOGGLE_ALL_PLACES_{l}");
			}
		}
		ModConsole.Log("[MOP] Toggled PLACES");
		try
		{
			if (mode == ToggleAllMode.OnSave)
			{
				GameObject canTrigger = ItemsManager.Instance.GetCanTrigger();
				if ((canTrigger != null))
				{
					if (!((Component)canTrigger.transform.parent).gameObject.activeSelf)
					{
						((Component)canTrigger.transform.parent).gameObject.SetActive(true);
					}
					canTrigger.GetComponent<PlayMakerFSM>().SendEvent("STOP");
				}
			}
		}
		catch (Exception ex7)
		{
			ExceptionManager.New(ex7, isCritical: false, "TOGGLE_ALL_JOBS_DRUNK");
		}
		ModConsole.Log("[MOP] Toggled KILJU TELEPORT");
		try
		{
			if (mode == ToggleAllMode.OnSave)
			{
				Satsuma.Instance.ToggleElements(0f);
			}
			else
			{
				Satsuma.Instance.ToggleElements((!enabled) ? 10000 : 0);
			}
		}
		catch (Exception ex8)
		{
			ExceptionManager.New(ex8, isCritical: false, "TOGGLE_ALL_SATSUMA_TOGGLE_ELEMENTS");
		}
		ModConsole.Log("[MOP] Toggled SATSUMA ELEMENTS");
		ModConsole.Log("[MOP] Toggle done!");
	}

	public Transform GetPlayer()
	{
		return player;
	}

	public bool IsInSector()
	{
		return inSectorMode;
	}

	public bool IsItemInitializationDone()
	{
		return itemInitializationDelayDone;
	}

	private void FinishLoading()
	{
		if (loadScreenWorkaround != null)
		{
			((MonoBehaviour)this).StopCoroutine(loadScreenWorkaround);
		}
		itemInitializationDelayDone = true;
		loadScreen?.Deactivate();
		((Collider)playerController).enabled = true;
		FsmManager.PlayerInMenu = false;
		GameObject val = GameObject.Find("VehiclesHighway");
		if ((val != null))
		{
			val.SetActive(false);
		}
	}

	private IEnumerator InfiniteLoadscreenWorkaround()
	{
		yield return (object)new WaitForSeconds(20f);
		if (FsmManager.PlayerInMenu)
		{
			ModConsole.LogError("[MOP] MOP failed to load in time. Please go into MOP settings and use \"I found a bug\" button.");
			FinishLoading();
			Satsuma.Instance?.ToggleActive(enabled: true);
			Satsuma.Instance?.ForceToggleUnityCar(enabled: true);
			FsmManager.PlayerInMenu = false;
		}
	}

	internal void ToggleDebugMode()
	{
		if ((Object)(object)((Component)this).GetComponent<DebugMonitor>() == (Object)null)
		{
			((Component)this).gameObject.AddComponent<DebugMonitor>();
		}
		else
		{
			Object.Destroy((Object)(object)((Component)this).GetComponent<DebugMonitor>());
		}
	}
}
}
