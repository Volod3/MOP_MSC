using System;
using System.Linq;
using HutongGames.PlayMaker;
using MOP.Common;
using MOP.FSM;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MOP.Places
{
internal class Yard : Place
{
	public static Yard Instance;

	private readonly string[] blackList = new string[157]
	{
		"YARD", "Spawn", "VenttiPigHouse", "Capsule", "Target", "Pivot", "skeleton", "bodymesh", "COPS", "Trigger",
		"Cop", "Collider", "thig", "pelvis", "knee", "ankle", "spine", "PlayerMailBox", "mailbox", "envelope",
		"Envelope", "Letter", "Ad", "UNCLE", "Uncle", "GifuKeys", "key", "anim", "Pos", "GraveYardSpawn",
		"HOUSEFIRE", "Livingroom", "Fire", "0", "1", "2", "Particle", "smoke", "Flame", "livingroom",
		"Kitchen", "kitchen", "Bathroom", "bathroom", "Bedroom", "bedroom", "Sauna", "sauna", "COMPUTER", "SYSTEM",
		"Computer", "TriggerPlayMode", "Meshes", "386", "monitor", "mouse", "cord", "Button", "Sound", "led",
		"DiskDrive", "Sled", "disk", "Power", "power", "Floppy", "LCD", "Screen", "Memory", "Mesh",
		"Dynamics", "Light", "Electric", "KWH", "kwh", "Clock", "Program", "program", "Buzz", "switch",
		"Switch", "Fines", "Colliders", "coll", "Shower", "Water", "Tap", "Valve", "Telephone", "Cord",
		"Socket", "Logic", "Phone", "table", "MAP", "Darts", "Booze", "Shit", "Wood", "Grandma",
		"SAVEGAME", "Shelf", "shelf", "Garage", "Building", "LIVINGROOM", "BEDROOM1", "Table", "boybed", "KITCHEN",
		"Fridge", "bench", "wood", "Pantry", "Glass", "closet", "Numbers", "Ring", "log", "washingmachine",
		"lauteet", "MIDDLEROOM", "BeerCamp", "Chair", "TablePlastic", "LOD_middleroom", "hotwaterkeeper", "house_roof", "WC", "Hallway",
		"Entry", "ContactPivot", "DoorRight", "DoorLeft", "GarageDoors", "BatteryCharger", "Clamps", "ChargerPivot", "Clamp", "BatteryPivot",
		"battery_charger", "Wire", "cable", "TriggerCharger", "tvtable", "VHS_Screen", "tv_table(Clone)", "scart_con", "Haybale", "Combine",
		"UncleWalking", "LOD", "house_wall_brick", "houseuncle_roof", "houseuncle_walls", "fuse holder(Clone)", "SAUNA"
	};

	private const float ChillDistance = 0.45f;

	private readonly Transform chillPoint;

	private readonly FsmBool fridgeRunning;

	private GameObject sauna;

	private GameObject saumaSimulation;

	private readonly FsmFloat saunaStoveHeat;

	private const float StoveOnSimulationPoint = 35f;

	public Yard()
		: base("YARD")
	{
		Instance = this;
		RemoveComputerFromHome();
		FixGarageDoors();
		try
		{
			Transform[] array = (from t in ((Component)base.transform).GetComponentsInChildren<Transform>()
				where (Object)(object)t.root == (Object)(object)base.transform && ((Object)((Component)t).gameObject).name.Contains("Door") && (Object)(object)t.Find("Pivot") != (Object)null
				select t).ToArray();
			foreach (Transform val in array)
			{
				if ((Object)(object)val.Find("Pivot/Handle") != (Object)null)
				{
					((Component)val.Find("Pivot/Handle")).gameObject.GetComponent<PlayMakerFSM>().Fsm.RestartOnEnable = false;
				}
			}
		}
		catch (Exception ex)
		{
			ExceptionManager.New(ex, isCritical: false, "FRIDGE_DOORHANDLE_ERROR");
		}
		GameObjectBlackList.AddRange(blackList);
		DisableableChilds = GetDisableableChilds();
		Transform item = DisableableChilds.Find((Transform w) => ((Object)w).name == "mesh" && ((Object)((Component)w).transform.parent).name == "Fridge");
		DisableableChilds.Remove(item);
		((Component)base.transform.Find("UNCLE")).GetComponent<PlayMakerFSM>().Fsm.RestartOnEnable = false;
		Compress();
		FixSaunaSimulation();
		chillPoint = base.transform.Find("Building/KITCHEN/Fridge/FridgePoint/ChillArea");
		try
		{
			GameObject val2 = Resources.FindObjectsOfTypeAll<GameObject>().FirstOrDefault((GameObject g) => ((Object)g).name == "FridgePoint");
			if ((val2 != null))
			{
				PlayMakerFSM playMaker = val2.GetPlayMaker("Chilling");
				fridgeRunning = ((playMaker != null) ? playMaker.FsmVariables.GetFsmBool("Kitchen") : null);
			}
		}
		catch (Exception ex2)
		{
			ExceptionManager.New(ex2, isCritical: false, "FRIDGE_RUNNING_FAILURE");
		}
		try
		{
			Transform obj = base.transform.Find("Building/SAUNA");
			sauna = ((obj != null) ? ((Component)obj).gameObject : null);
			if ((Object)(object)sauna != (Object)null)
			{
				Transform obj2 = sauna.transform.Find("Sauna/Simulation");
				saumaSimulation = ((obj2 != null) ? ((Component)obj2).gameObject : null);
				if ((Object)(object)saumaSimulation != (Object)null)
				{
					saunaStoveHeat = saumaSimulation.GetPlayMaker("Time").FsmVariables.GetFsmFloat("StoveHeat");
				}
			}
		}
		catch (Exception ex3)
		{
			ExceptionManager.New(ex3, isCritical: false, "SAUNA_STOVE_SIMULATION_FAILURE");
		}
		LightSources = GetLightSources();
	}

	private static void FixGarageDoors()
	{
		GameObject val = GameObject.Find("GarageDoors");
		if ((val != null))
		{
			((Component)val.transform.Find("DoorLeft/Coll")).GetComponent<PlayMakerFSM>().Fsm.RestartOnEnable = false;
			((Component)val.transform.Find("DoorRight/Coll")).GetComponent<PlayMakerFSM>().Fsm.RestartOnEnable = false;
		}
	}

	private static void RemoveComputerFromHome()
	{
		GameObject val = GameObject.Find("COMPUTER");
		if ((Object)(object)val != (Object)null)
		{
			val.transform.parent = null;
		}
	}

	public bool IsItemInFridge(GameObject item)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (fridgeRunning == null)
		{
			return false;
		}
		if (!fridgeRunning.Value)
		{
			return false;
		}
		return Vector3.Distance(item.transform.position, chillPoint.position) < 0.45f;
	}

	private void FixSaunaSimulation()
	{
		if ((Object)(object)base.transform.Find("Building/SAUNA") != (Object)null)
		{
			((Component)base.transform.Find("Building/SAUNA/Sauna/Kiuas/ButtonPower")).GetComponent<PlayMakerFSM>().Fsm.RestartOnEnable = false;
			((Component)base.transform.Find("Building/SAUNA/Sauna/Kiuas/ButtonTime")).GetComponent<PlayMakerFSM>().Fsm.RestartOnEnable = false;
			((Component)base.transform.Find("Building/SAUNA/Sauna/Kiuas/StoveTrigger")).GetComponent<PlayMakerFSM>().Fsm.RestartOnEnable = false;
			((Component)base.transform.Find("Building/SAUNA/Sauna/Simulation")).GetComponent<PlayMakerFSM>().Fsm.RestartOnEnable = false;
		}
	}

	public override void ToggleActive(bool enabled)
	{
		if (isActive == enabled)
		{
			return;
		}
		isActive = enabled;
		for (int i = 0; i < DisableableChilds.Count; i++)
		{
			if (!((Object)(object)DisableableChilds[i] == (Object)null))
			{
				((Component)DisableableChilds[i]).gameObject.SetActive(enabled);
			}
		}
		if (PlayMakers.Count > 0)
		{
			for (int j = 0; j < PlayMakers.Count; j++)
			{
				if (!((Object)(object)PlayMakers[j] == (Object)null))
				{
					((Behaviour)PlayMakers[j]).enabled = enabled;
				}
			}
		}
		if (LightSources.Count > 0 && FsmManager.ShadowsHouse)
		{
			for (int k = 0; k < LightSources.Count; k++)
			{
				LightSources[k].shadows = (LightShadows)(enabled ? 1 : 0);
			}
		}
		if ((Object)(object)sauna != (Object)null)
		{
			if (saunaStoveHeat.Value > 35f)
			{
				sauna.SetActive(true);
				saumaSimulation.SetActive(true);
			}
			else
			{
				sauna.SetActive(enabled);
				saumaSimulation.SetActive(enabled);
			}
		}
	}
}
}
