using System;
using MOP.Rules;
using MOP.Vehicles.Cases;
using MSCLoader;
using UnityEngine;
using MOP.FSM.Actions;
using MOP.FSM;
using Object = UnityEngine.Object;

namespace MOP.Places
{
internal class RepairShop : Place
{
	private readonly string[] blackList = new string[67]
	{
		"REPAIRSHOP", "JunkCar", "sats_burn_masse", "TireOld(Clone)", "Order", "JunkYardJob", "BoozeJob", "Spawn", "SatsumaSpawns", "SeatPivot",
		"DistanceTarget", "SpawnToRepair", "PartsDistanceTarget", "JunkCarSpawns", "Parts", "wheel_regul", "rpm gauge(Clone)", "Hook", "Jobs", "GearRatios",
		"Fix", "fix", "Job", "Polish", "Wheel", "Fill", "Rollcage", "Adjust", "GearLinkage", "Paintjob",
		"Windshield", "ToeAdjust", "Brakes", "Lifter", "Audio", "roll", "TireCatcher", "Ropes", "Note", "note",
		"inspection_desk 1", "Office", "Furniture", "Building", "office_floor", "coll", "wall_base", "JunkYardJob", "PayMoney", "100mk",
		"GaugeMeshTach", "gauge_glass_fbx", "Pivot", "needle", "Bolt", "bolt", "grille", "wheel_steel5", "gear_stick", "Platform",
		"Coll", "Buy", "Product", "Key(Clone)", "LOD", "repair_shop_walls", "repair_shop_roof_metal"
	};

	private Transform cashRegister;

	public RepairShop()
		: base("REPAIRSHOP", 250f)
	{
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 1; (Object)(object)base.transform.Find($"JunkCar{i}") != (Object)null; i++)
		{
			Transform val = base.transform.Find($"JunkCar{i}");
			if ((Object)(object)val != (Object)null)
			{
				val.parent = null;
			}
		}
		GameObjectBlackList.AddRange(blackList);
		DisableableChilds = GetDisableableChilds();
		foreach (Transform item in DisableableChilds.FindAll((Transform t) => ((Object)t).name == "mesh" && ((Object)t.parent).name.Contains("Product")))
		{
			DisableableChilds.Remove(item);
		}
		SphereCollider component = ((Component)base.transform.Find("LOD/Store/ShopCashRegister/Register")).gameObject.GetComponent<SphereCollider>();
		component.radius = 70f;
		Vector3 center = component.center;
		center.x = 5f;
		component.center = center;
		if (!RulesManager.Instance.SpecialRules.SkipFuryColliderFix)
		{
			BoxCollider obj = ((Component)base.transform.Find("LOD/Vehicle/FURY")).gameObject.AddComponent<BoxCollider>();
			BoxCollider val2 = ((Component)base.transform.Find("LOD/Vehicle/FURY")).gameObject.AddComponent<BoxCollider>();
			obj.center = new Vector3(0f, 0f, -0.2f);
			obj.size = new Vector3(2.2f, 1.3f, 5f);
			val2.center = new Vector3(0f, 0f, -0.25f);
			val2.size = new Vector3(1.4f, 2.3f, 1.1f);
		}
		try
		{
			if (Satsuma.Instance != null)
				((Component)base.transform.Find("Order")).gameObject.FsmInject("Move Satsuma", (Action)Satsuma.Instance.FleetariIsMovingCar);
		}
		catch (Exception ex_repair)
		{
			ModConsole.LogError("[MOP] RepairShop/Order FsmInject skipped: " + ex_repair.Message);
		}
		((Component)base.transform.Find("LOD/Door/Handle")).gameObject.GetComponent<PlayMakerFSM>().Fsm.RestartOnEnable = false;
		cashRegister = GameObject.Find("REPAIRSHOP").transform.Find("LOD/Store/ShopCashRegister");
		Compress();
	}

	public Transform GetCashRegister()
	{
		return cashRegister;
	}
}
}
