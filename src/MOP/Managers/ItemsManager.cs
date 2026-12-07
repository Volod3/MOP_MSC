using System;
using System.Collections.Generic;
using System.Linq;
using HutongGames.PlayMaker;
using MOP.Common;
using MOP.Common.Interfaces;
using MOP.FSM.Actions;
using MOP.Helpers;
using MOP.Items;
using MOP.Items.Cases;
using MOP.Items.Helpers;
using MOP.FSM;
using MSCLoader;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MOP.Managers
{
internal class ItemsManager : IManager<ItemBehaviour>
{
	private static ItemsManager instance;

	private readonly string[] nameList = new string[261]
	{
		"airfilter", "alternator", "alternator belt", "amplifier", "antenna", "ax", "back panel", "basketball", "battery", "beer case",
		"berry box", "block", "bootlid", "booze", "box", "brake fluid", "brake lining", "brake master cylinder", "bucket", "bucket lid",
		"bucket seat driver", "bucket seat passenger", "bumper front", "bumper rear", "camera", "camshaft", "camshaft gear", "car jack", "carburator", "cd player",
		"center console gt", "cigarettes", "clock gauge", "clutch cover plate", "clutch disc", "clutch lining", "clutch master cylinder", "clutch pressure plate", "coffee cup", "coffee pan",
		"coil spring", "coolant", "crankshaft", "crankshaft pulley", "cylinder head", "dash cover leopard", "dash cover plush", "dash cover suomi", "dash cover zebra", "dashboard",
		"dashboard meters", "diesel", "digging bar", "dipper", "disc brake", "diskette", "distributor", "door left", "door right", "drive gear",
		"drum brake", "electrics", "empty", "empty plastic can", "engine plate", "exhaust dual tip", "exhaust muffler", "exhaust pipe", "extra gauges", "fender flare fl",
		"fender flare fr", "fender flare rl", "fender flare rr", "fender flare spoiler", "fender flares", "fender left", "fender right", "fiberglass hood", "fire extinguisher", "fire extinguisher holder",
		"firewood", "fireworks bag", "fish trap", "flashlight", "floor jack", "flywheel", "football", "front spoiler", "fuel mixture gauge", "fuel pump",
		"fuel strainer", "fuel tank", "fuel tank pipe", "fur dices", "garbage barrel", "gasoline", "gear linkage", "gear stick", "gearbox", "grill",
		"grill charcoal", "grille", "grille gt", "grilled pike", "ground coffee", "gt steering wheel", "halfshaft", "handbrake", "head gasket", "headers",
		"headlight left", "headlight right", "helmet", "hood", "hubcap", "inspection cover", "juice", "lantern", "light bulb", "log",
		"long coil spring", "main bearing1", "main bearing2", "main bearing3", "marker light left", "marker light right", "marker lights", "mosquito spray", "motor hoist", "motor oil",
		"mudflap fl", "mudflap fr", "mudflap rl", "mudflap rr", "n2o bottle", "n2o bottle holder", "n2o button panel", "n2o injectors", "n2o kit", "notepad",
		"oil filter", "oilpan", "parts magazine", "piston1", "piston2", "piston3", "piston4", "racing carburators", "racing exhaust", "racing flywheel",
		"racing harness", "racing muffler", "racing radiator", "radar buster", "radiator", "radiator hose1", "radiator hose2", "radiator hose3", "radio", "rally coil spring",
		"rally shock absorber", "rally steering wheel", "rally strut fl", "rally strut fr", "rally suspension kit", "ratchet set", "rear light left", "rear light right", "rear spoiler", "rear spoiler2",
		"register plate", "rocker cover", "rocker cover gt", "rocker shaft", "rpm gauge", "ruler", "sausages", "screwdriver", "seat cover leopard", "seat cover plush",
		"seat cover suomi", "seat cover zebra", "seat driver", "seat passenger", "seat rear", "shock absorber", "shopping bag", "side skirt left", "side skirt right", "sledgehammer",
		"sofa", "spanner set", "spark plug", "spark plug box", "sparkplug socket", "sparkplug wrench", "spindle fl", "spindle fr", "spirit", "sport steering wheel",
		"spray can", "starter", "steel headers", "steering column", "steering rack", "steering rod fl", "steering rod fr", "stock steering wheel", "strut fl", "strut fr",
		"sub frame", "subwoofer left", "subwoofer panel", "subwoofer right", "subwoofers", "sugar", "suitcase", "table", "tachometer", "teimo advert pile",
		"timing chain", "timing cover", "trail arm rl", "trail arm rr", "turbo", "tv remote control", "twin carburators", "two stroke fuel", "warning triangle", "water bucket",
		"water pump", "water pump pulley", "wheel cover leopard", "wheel cover plush", "wheel cover suomi", "wheel cover zebra", "wheelset hayosiko", "wheelset octo", "wheelset racing", "wheelset rally",
		"wheelset slot", "wheelset spoke", "wheelset steelwide", "wheelset turbine", "window grille", "windows black wrap", "wiring mess", "wishbone fl", "wishbone fr", "wood carrier",
		"xmas lights", "yeast", "pike", "macaron box", "milk", "potato chips", "pizza", "kilju", "fuse holder", "fuse package",
		"fuse"
	};

	private readonly List<ItemBehaviour> itemHooks = new List<ItemBehaviour>();

	private Transform lostSpawner;

	private Transform landfillSpawn;

	private PlayMakerFSM radiatorHose3Database;

	private GameObject realRadiatorHose;

	private GameObject canTrigger;

	private ItemBehaviour bucket;

	public static ItemsManager Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new ItemsManager();
			}
			return instance;
		}
	}

	public ItemBehaviour this[int index] => itemHooks[index];

	public int Count => itemHooks.Count;

	public Transform LostSpawner => lostSpawner;

	public Transform LandfillSpawn => landfillSpawn;

	public List<ItemBehaviour> GetAll => itemHooks;

	public int EnabledCount
	{
		get
		{
			int num = 0;
			foreach (ItemBehaviour item in GetAll)
			{
				if (item.ActiveSelf)
				{
					num++;
				}
			}
			return num;
		}
	}

	private ItemsManager()
	{
	}

	internal void Initialize()
	{
		lostSpawner = GameObject.Find("LostSpawner").transform;
		landfillSpawn = GameObject.Find("LANDFILL").transform.Find("LandfillSpawn");
		Transform transform = GameObject.Find("Spawner").transform;
		InjectSpawnScripts(((Component)transform.Find("CreateItems")).gameObject);
		InjectSpawnScripts(((Component)transform.Find("CreateSpraycans")).gameObject);
		InjectSpawnScripts(((Component)transform.Find("CreateShoppingbag")).gameObject);
		InjectSpawnScripts(((Component)transform.Find("CreateMooseMeat")).gameObject);
		InjectSpawnScripts(((Component)GameObject.Find("fish trap(itemx)").transform.Find("Spawn")).gameObject);
		GetCanTrigger();
		LoadStoreHook();
		InitializeList();
		HookThrowableBottles();
		HookFirewood();
		HookPrefabLog();
		CreateRadiatorHoseFix();
	}

	private void CreateRadiatorHoseFix()
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		radiatorHose3Database = PlayMakerExtensions.GetPlayMaker(GameObject.Find("Database/DatabaseMechanics/RadiatorHose3"), "Data");
		GameObject obj = Resources.FindObjectsOfTypeAll<GameObject>().First((GameObject g) => ((Object)g).name == "radiator hose3(xxxxx)");
		realRadiatorHose = Resources.FindObjectsOfTypeAll<GameObject>().First((GameObject g) => ((Object)g).name == "radiator hose3(Clone)");
		GameObject obj2 = Object.Instantiate<GameObject>(realRadiatorHose);
		Object.Destroy((Object)(object)obj2.GetComponent<ItemBehaviour>());
		obj2.SetActive(false);
		((Object)obj2).name = ((Object)obj2).name.Replace("(Clone)(Clone)", "(Clone)");
		Transform radiatorHose3Transform = SaveManager.GetRadiatorHose3Transform();
		if (!obj.activeSelf)
		{
			realRadiatorHose.transform.position = radiatorHose3Transform.position;
			realRadiatorHose.transform.rotation = radiatorHose3Transform.rotation;
			realRadiatorHose.SetActive(true);
		}
		radiatorHose3Database.FsmVariables.GameObjectVariables.First((FsmGameObject g) => ((NamedVariable)g).Name == "SpawnThis").Value = realRadiatorHose;
	}

	private static void HookPrefabLog()
	{
		GameObject obj = Resources.FindObjectsOfTypeAll<GameObject>().FirstOrDefault((GameObject f) => ((Object)f).name.EqualsAny("log") && (Object)(object)f.GetComponent<PlayMakerFSM>() == (Object)null);
		GameObject val = ((obj != null) ? obj.gameObject : null);
		if ((Object)(object)val != (Object)null)
		{
			val.AddComponent<ItemBehaviour>();
			((Component)val.transform.Find("log(Clone)")).gameObject.AddComponent<ItemBehaviour>();
		}
		foreach (GameObject item in from g in Resources.FindObjectsOfTypeAll<GameObject>()
			where ((Object)g).name == "log(Clone)"
			select g)
		{
			item.AddComponent<ItemBehaviour>();
		}
	}

	private static void HookFirewood()
	{
		GameObject gameObject = Resources.FindObjectsOfTypeAll<GameObject>().FirstOrDefault((GameObject f) => ((Object)f).name.EqualsAny("firewood") && (Object)(object)f.GetComponent<PlayMakerFSM>() == (Object)null).gameObject;
		if (gameObject != null)
		{
			gameObject.AddComponent<ItemBehaviour>();
		}
	}

	private static void HookThrowableBottles()
	{
		Dictionary<string, string> names = new Dictionary<string, string>
		{
			{ "BottleBeerFly", "empty bottle(Clone)" },
			{ "BottleBoozeFly", "empty bottle(Clone)" },
			{ "BottleSpiritFly", "empty bottle(Clone)" },
			{ "CoffeeFly", "empty cup(Clone)" },
			{ "MilkFly", "empty pack(Clone)" },
			{ "VodkaShotFly", "empty glass(Clone)" }
		};
		foreach (GameObject item in from obj in Resources.FindObjectsOfTypeAll<GameObject>()
			where names.ContainsKey(((Object)obj).name) && (Object)(object)obj.GetComponent<PlayMakerFSM>() != (Object)null
			select obj)
		{
			item.AddComponent<ThrowableJunkBehaviour>();
		}
	}

	private static void LoadStoreHook()
	{
		GameObject gameObject = ((Component)GameObject.Find("STORE").transform.Find("LOD")).gameObject;
		GameObject gameObject2 = ((Component)gameObject.transform.Find("ActivateStore")).gameObject;
		bool activeSelf = gameObject.activeSelf;
		bool activeSelf2 = gameObject2.activeSelf;
		gameObject.SetActive(true);
		gameObject2.SetActive(true);
		GameObject gameObject3 = ((Component)GameObject.Find("STORE").transform.Find("LOD/ActivateStore/PostOffice/PostOrderBuy")).gameObject;
		bool activeSelf3 = gameObject3.activeSelf;
		gameObject3.SetActive(true);
		gameObject3.FsmInject("State 3", (Action)GameObject.Find("STORE/StoreCashRegister/Register").AddComponent<CashRegisterBehaviour>().Packages);
		gameObject3.SetActive(activeSelf3);
		gameObject.SetActive(activeSelf);
		gameObject2.SetActive(activeSelf2);
	}

	public ItemBehaviour Add(ItemBehaviour newHook)
	{
		itemHooks.Add(newHook);
		return newHook;
	}

	public void Remove(ItemBehaviour objectHook)
	{
		if (itemHooks.Contains(objectHook))
		{
			itemHooks.Remove(objectHook);
		}
	}

	public void RemoveAt(int index)
	{
		if (itemHooks.Contains(itemHooks[index]))
		{
			itemHooks.Remove(itemHooks[index]);
		}
	}

	private void InitializeList()
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		(from gm in Object.FindObjectsOfType<GameObject>()
			where ((Object)gm).name.ContainsAny(nameList) && ((Object)gm).name.ContainsAny("(itemx)", "(Clone)") && (Object)(object)gm.GetComponent<ItemBehaviour>() == (Object)null
			select gm).All((GameObject gm) => (gm.AddComponent<ItemBehaviour>() != null));
		if (CompatibilityManager.FindMod("CDPlayer") != null)
		{
			GameObject[] array = (from gm in Resources.FindObjectsOfTypeAll<GameObject>()
				where ((Object)gm).name.ContainsAny("cd case(itemy)", "CD Rack(itemy)", "cd(itemy)") && gm.activeSelf
				select gm).ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].AddComponent<ItemBehaviour>();
			}
			GameObject val = new GameObject("MOP_ItemAreaCheck");
			val.transform.localPosition = new Vector3(-1551.303f, 4.883998f, 1182.904f);
			val.transform.localEulerAngles = new Vector3(0f, 58.00043f, 0f);
			val.transform.localScale = new Vector3(1f, 1f, 1f);
			val.AddComponent<ShopModItemSpawnCheck>();
		}
		else
		{
			GameObject[] array2 = (from g in Resources.FindObjectsOfTypeAll<GameObject>()
				where ((Object)g).name.ContainsAny("cd case(item", "cd(item")
				select g).ToArray();
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j].AddComponent<ItemBehaviour>();
			}
		}
		GameObject val2 = GameObject.Find("ITEMS");
		for (int k = 0; k < val2.transform.childCount; k++)
		{
			GameObject gameObject = ((Component)val2.transform.GetChild(k)).gameObject;
			if (((Object)gameObject).name == "CDs")
			{
				continue;
			}
			try
			{
				if ((Object)(object)gameObject.GetComponent<ItemBehaviour>() == (Object)null)
				{
					gameObject.AddComponent<ItemBehaviour>();
				}
			}
			catch (Exception ex)
			{
				ExceptionManager.New(ex, isCritical: false, "ITEM_LIST_AT_ITEMS_LOAD_ERROR");
			}
		}
		val2.GetComponent<PlayMakerFSM>().Fsm.RestartOnEnable = false;
		foreach (GameObject item in from gm in Object.FindObjectsOfType<GameObject>()
			where ((Object)gm).name.EqualsAny("wheel_regula", "wheel_offset") && gm.activeSelf
			select gm)
		{
			item.AddComponent<ItemBehaviour>();
		}
		GameObject val3 = new GameObject("MOP_WheelTrigger");
		val3.transform.localPosition = new Vector3(1555.49f, 4.8f, 737f);
		val3.transform.localEulerAngles = new Vector3(1.16f, 335f, 1.16f);
		val3.AddComponent<WheelRepairJobTrigger>();
		foreach (GameObject item2 in from g in Resources.FindObjectsOfTypeAll<GameObject>()
			where ((Object)g).name.EqualsAny("envelope(xxxxx)", "lottery ticket(xxxxx)")
			select g)
		{
			item2.AddComponent<ItemBehaviour>();
		}
		Transform val4 = GameObject.Find("ITEMS").transform.Find("CDs");
		if ((val4 != null))
		{
			for (int l = 0; l < val4.childCount; l++)
			{
				val4.GetChild(l).parent = null;
			}
		}
		GameObject obj = Resources.FindObjectsOfTypeAll<GameObject>().FirstOrDefault((GameObject g) => ((Object)g).name == "beer case(itemx)" && (Object)(object)g.GetComponent<ItemBehaviour>() == (Object)null);
		if (obj != null)
		{
			obj.AddComponent<ItemBehaviour>();
		}
	}

	public GameObject GetCanTrigger()
	{
		if (!(canTrigger != null))
		{
			canTrigger = Resources.FindObjectsOfTypeAll<GameObject>().FirstOrDefault((GameObject g) => ((Object)g).name == "CanTrigger");
		}
		return canTrigger;
	}

	internal void SetCurrentRadiatorHose(GameObject g)
	{
		realRadiatorHose = g;
	}

	internal GameObject GetRadiatorHose3()
	{
		return realRadiatorHose;
	}

	internal void OnSave()
	{
		try
		{
			if ((radiatorHose3Database != null))
			{
				radiatorHose3Database.FsmVariables.GameObjectVariables.First((FsmGameObject g) => ((NamedVariable)g).Name == "SpawnThis").Value = realRadiatorHose;
			}
		}
		catch (Exception ex)
		{
			ExceptionManager.New(ex, isCritical: true, "RADIATOR_HOSE_3_DB_ERROR");
		}
	}

	private void InjectSpawnScripts(GameObject gm)
	{
		PlayMakerFSM[] components = gm.GetComponents<PlayMakerFSM>();
		for (int i = 0; i < components.Length; i++)
		{
			try
			{
				PlayMakerFSM val = components[i];
				FsmState state = PlayMakerExtensions.GetState(val, "Create");
				if (state == null)
				{
					state = PlayMakerExtensions.GetState(val, "Create product");
				}
				if (state == null)
				{
					ModConsole.LogError($"[MOP] FSM {i} has no Create or Create product");
					continue;
				}
				FsmGameObject fsmGameObject = val.FsmVariables.GetFsmGameObject("New");
				state.AddAction((FsmStateAction)(object)new CustomAddItemBehaviour(fsmGameObject));
			}
			catch (Exception ex)
			{
				ExceptionManager.New(ex, isCritical: false, "INJECT_SPAWN_SCRIPTS_ERROR");
			}
		}
	}

	public ItemBehaviour GetBucket()
	{
		if ((Object)(object)bucket == (Object)null)
		{
			bucket = itemHooks.First((ItemBehaviour g) => ((Object)g).name == "bucket(itemx)");
		}
		return bucket;
	}

	public bool IsVanillaItem(ItemBehaviour item)
	{
		if (((Object)((Component)item).gameObject).name.Contains("haybale"))
		{
			return true;
		}
		return nameList.Contains(((Object)((Component)item).gameObject).name.Replace("(itemx)", "").Replace("(Clone)", ""));
	}
}
}
