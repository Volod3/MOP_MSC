using System.Reflection;
using HutongGames.PlayMaker;
using MOP.Common.Enumerations;
using MOP.Managers;
using MOP.FSM;
using UnityEngine;

namespace MOP
{
internal static class FsmManager
{
	private static FsmInt uncleStage;

	private static FsmBool gtGrilleInstalled;

	private static FsmBool order;

	private static FsmString playerCurrentVehicle;

	private static FsmInt farmJobStage;

	private static FsmBool hoodBolted;

	private static FsmBool fiberHoodBolted;

	private static GameObject triggerHood;

	private static GameObject triggerBumperRear;

	private static GameObject kekmetTrailerRemove;

	private static FsmFloat battery1;

	private static FsmFloat battery2;

	private static FsmBool playerHelmet;

	private static FsmFloat drawDistance;

	private static FsmBool suskiLarge;

	private static FsmBool playerInMenu;

	private static FsmBool playerComputer;

	private static FsmBool shadowsHouse;

	private static FsmFloat hour;

	public static bool PlayerInMenu
	{
		get
		{
			if (playerInMenu == null)
			{
				playerInMenu = PlayMakerGlobals.Instance.Variables.GetFsmBool("PlayerInMenu");
			}
			return playerInMenu.Value;
		}
		set
		{
			if (playerInMenu == null)
			{
				playerInMenu = PlayMakerGlobals.Instance.Variables.GetFsmBool("PlayerInMenu");
			}
			playerInMenu.Value = value;
		}
	}

	public static bool PlayerComputer
	{
		get
		{
			if (playerComputer == null)
			{
				playerComputer = PlayMakerGlobals.Instance.Variables.GetFsmBool("PlayerComputer");
			}
			return playerComputer.Value;
		}
	}

	public static bool ShadowsHouse
	{
		get
		{
			if (shadowsHouse == null)
			{
				shadowsHouse = GameObject.Find("Systems").transform.Find("Options").GetPlayMaker("GFX").FsmVariables.GetFsmBool("ShadowsHouse");
			}
			return shadowsHouse.Value;
		}
	}

	public static int Hour
	{
		get
		{
			if (hour == null)
			{
				hour = GameObject.Find("MAP/SUN/Pivot/SUN").GetPlayMaker("Clock").FsmVariables.GetFsmFloat("Hours");
			}
			return (int)hour.Value;
		}
	}

	public static void ResetAll()
	{
		FieldInfo[] fields = typeof(FsmManager).GetFields();
		foreach (FieldInfo obj in fields)
		{
			obj.SetValue(obj, null);
		}
	}

	public static bool PlayerHasHayosikoKey()
	{
		if (uncleStage == null)
		{
			uncleStage = GameObject.Find("UNCLE").GetComponent<PlayMakerFSM>().FsmVariables.GetFsmInt("UncleStage");
		}
		return uncleStage.Value == 5;
	}

	public static bool IsGTGrilleInstalled()
	{
		if (gtGrilleInstalled == null)
		{
			gtGrilleInstalled = ((Component)GameObject.Find("Database").transform.Find("DatabaseOrders/GrilleGT")).gameObject.GetComponent<PlayMakerFSM>().FsmVariables.GetFsmBool("Installed");
		}
		return gtGrilleInstalled.Value;
	}

	public static bool IsRepairshopJobOrdered()
	{
		if (order == null)
		{
			order = GameObject.Find("REPAIRSHOP/Order").GetComponent<PlayMakerFSM>().FsmVariables.GetFsmBool("_Order");
		}
		return order.Value;
	}

	public static bool IsPlayerInSatsuma()
	{
		if (playerCurrentVehicle == null)
		{
			playerCurrentVehicle = PlayMakerGlobals.Instance.Variables.FindFsmString("PlayerCurrentVehicle");
		}
		return playerCurrentVehicle.Value == "Satsuma";
	}

	public static bool IsPlayerInCar()
	{
		if (playerCurrentVehicle == null)
		{
			playerCurrentVehicle = PlayMakerGlobals.Instance.Variables.FindFsmString("PlayerCurrentVehicle");
		}
		return playerCurrentVehicle.Value.Length > 0;
	}

	public static bool IsCombineAvailable()
	{
		if (farmJobStage == null)
		{
			farmJobStage = GameObject.Find("JOBS/Farm/Job").GetComponent<PlayMakerFSM>().FsmVariables.GetFsmInt("JobStage");
		}
		return farmJobStage.Value >= 3;
	}

	public static bool IsStockHoodBolted()
	{
		if (hoodBolted == null)
		{
			hoodBolted = GameObject.Find("Database/DatabaseBody/Hood").GetComponent<PlayMakerFSM>().FsmVariables.GetFsmBool("Bolted");
		}
		return hoodBolted.Value;
	}

	public static bool IsFiberHoodBolted()
	{
		if (fiberHoodBolted == null)
		{
			fiberHoodBolted = GameObject.Find("Database/DatabaseOrders/Fiberglass Hood").GetComponent<PlayMakerFSM>().FsmVariables.GetFsmBool("Bolted");
		}
		return fiberHoodBolted.Value;
	}

	public static void ForceHoodAssemble()
	{
		if ((Object)(object)triggerHood == (Object)null)
		{
			triggerHood = ((Component)VehicleManager.Instance.GetVehicle(VehiclesTypes.Satsuma).transform.Find("Body/trigger_hood")).gameObject;
		}
		triggerHood.SetActive(true);
		triggerHood.GetComponent<PlayMakerFSM>().SendEvent("ASSEMBLE");
	}

	public static void ForceRearBumperAssemble()
	{
		if ((Object)(object)triggerBumperRear == (Object)null)
		{
			triggerBumperRear = ((Component)VehicleManager.Instance.GetVehicle(VehiclesTypes.Satsuma).transform.Find("Body/trigger_bumper_rear")).gameObject;
		}
		triggerBumperRear.SetActive(true);
		triggerBumperRear.GetComponent<PlayMakerFSM>().SendEvent("ASSEMBLE");
	}

	public static bool IsTrailerAttached()
	{
		if ((Object)(object)kekmetTrailerRemove == (Object)null)
		{
			kekmetTrailerRemove = ((Component)VehicleManager.Instance.GetVehicle(VehiclesTypes.Kekmet).transform.Find("Trailer/Remove")).gameObject;
		}
		return kekmetTrailerRemove.activeSelf;
	}

	public static bool IsBatteryInstalled()
	{
		if (battery1 == null)
		{
			battery1 = GameObject.Find("Database/PartsStatus/Battery").GetComponent<PlayMakerFSM>().FsmVariables.GetFsmFloat("Bolt1");
		}
		if (battery2 == null)
		{
			battery2 = GameObject.Find("Database/PartsStatus/Battery").GetComponent<PlayMakerFSM>().FsmVariables.GetFsmFloat("Bolt2");
		}
		if (!(battery1.Value > 0f))
		{
			return battery2.Value > 0f;
		}
		return true;
	}

	public static bool PlayerHelmetOn()
	{
		if (playerHelmet == null)
		{
			playerHelmet = PlayMakerGlobals.Instance.Variables.GetFsmBool("PlayerHelmet");
		}
		return playerHelmet.Value;
	}

	public static float GetDrawDistance()
	{
		if (drawDistance == null)
		{
			drawDistance = GameObject.Find("Systems/Options").GetPlayMaker("GFX").FsmVariables.GetFsmFloat("DrawDistance");
		}
		return drawDistance.Value;
	}

	public static bool IsSuskiLargeCall()
	{
		if (suskiLarge == null)
		{
			suskiLarge = GameObject.Find("Telephone/Logic/UseHandle").GetComponent<PlayMakerFSM>().FsmVariables.GetFsmBool("SuskiLarge");
		}
		return suskiLarge.Value;
	}
}
}
