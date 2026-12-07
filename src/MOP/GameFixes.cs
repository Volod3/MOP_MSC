using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HutongGames.PlayMaker;
using MOP.Common;
using MOP.Common.Enumerations;
using MOP.FSM.Actions;
using MOP.Helpers;
using MOP.Managers;
using MOP.Vehicles.Cases;
using MOP.Vehicles.Managers;
using MOP.Vehicles.Managers.SatsumaManagers;
using MOP.FSM;
using MSCLoader;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MOP
{
internal class GameFixes : MonoBehaviour
{
	private static GameFixes instance;

	public static GameFixes Instance => instance;

	public bool HoodFixDone { get; private set; }

	public GameFixes()
	{
		instance = this;
	}

	public void MainFixes()
	{
		//IL_061c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0621: Unknown result type (might be due to invalid IL or missing references)
		//IL_0636: Unknown result type (might be due to invalid IL or missing references)
		//IL_0640: Unknown result type (might be due to invalid IL or missing references)
		//IL_0655: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			PlayMakerFSM[] components = GameObject.Find("grille gt(Clone)").GetComponents<PlayMakerFSM>();
			for (int i = 0; i < components.Length; i++)
			{
				components[i].Fsm.RestartOnEnable = false;
			}
		}
		catch (Exception ex)
		{
			ExceptionManager.New(ex, isCritical: false, "GT_GRILLE_ERROR");
		}
		Transform val = null;
		Transform val2 = null;
		try
		{
			val = GameObject.Find("Buildings").transform;
			val2 = GameObject.Find("PERAJARVI").transform;
		}
		catch (Exception ex2)
		{
			ExceptionManager.New(ex2, isCritical: true, "PERAJARVI_FIXES_BUILDINGS_FIND_ERROR");
		}
		if ((Object)(object)val != (Object)null && (Object)(object)val2 != (Object)null)
		{
			SetParent(val2, val, "HouseRintama3");
			SetParent(val2, val, "HouseSmall3");
			SetParent(null, "CHURCHWALL");
			SetParent(null, "DINGONBIISI");
			Transform[] componentsInChildren = ((Component)val2).GetComponentsInChildren<Transform>();
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				if (!((Object)(object)componentsInChildren[j] == (Object)null))
				{
					string name = ((Object)((Component)componentsInChildren[j]).gameObject).name;
					if (name.Contains("silo") || name == "MailBox" || name == "Greenhouse")
					{
						SetParent(val, componentsInChildren[j]);
					}
				}
			}
			while ((Object)(object)((Component)val2).transform.Find("TerraceHouse/diskette(itemx)") != (Object)null)
			{
				Transform val3 = ((Component)val2).transform.Find("TerraceHouse/diskette(itemx)");
				if ((Object)(object)val3 != (Object)null && (Object)(object)val3.parent != (Object)null)
				{
					SetParent(null, val3);
				}
			}
			SetParent(val2, null, "TerraceHouse/Colliders");
		}
		try
		{
			{ var _go = GameObject.Find("coffee pan(itemx)"); if (_go != null) _go.transform.parent = null; }
			{ var _go = GameObject.Find("lantern(itemx)"); if (_go != null) _go.transform.parent = null; }
			{ var _go = GameObject.Find("coffee cup(itemx)"); if (_go != null) _go.transform.parent = null; }
			{ var _go = GameObject.Find("camera(itemx)"); if (_go != null) _go.transform.parent = null; }
			{ var _go = GameObject.Find("fireworks bag(itemx)"); if (_go != null) _go.transform.parent = null; }
			{ var _go = GameObject.Find("FishAreaAVERAGE"); if (_go != null) _go.transform.parent = null; }
			{ var _go = GameObject.Find("FishAreaBAD"); if (_go != null) _go.transform.parent = null; }
			{ var _go = GameObject.Find("FishAreaGOOD"); if (_go != null) _go.transform.parent = null; }
			{ var _go = GameObject.Find("FishAreaGOOD2"); if (_go != null) _go.transform.parent = null; }
			{ var _cot = GameObject.Find("COTTAGE"); if (_cot != null) { var _ch = _cot.transform.Find("MESH/Cottage_chimney"); if ((object)_ch != null) _ch.parent = null; } }
		}
		catch (Exception ex3)
		{
			ExceptionManager.New(ex3, isCritical: false, "ITEMS_FIXES_ERROR");
		}
		try
		{
			GameObject fittan = ((Component)GameObject.Find("TRAFFIC").transform.Find("VehiclesDirtRoad/Rally/FITTAN")).gameObject;
			GameObject kuski = ((Component)GameObject.Find("NPC_CARS").transform.Find("KUSKI")).gameObject;
			((Component)fittan.transform.Find("PlayerTrigger/DriveTrigger")).gameObject.FsmInject("Player in car", (Action)delegate
			{
				fittan.transform.parent = null;
			});
			((Component)kuski.transform.Find("PlayerTrigger/DriveTrigger")).gameObject.FsmInject("Player in car", (Action)delegate
			{
				kuski.transform.parent = null;
			});
		}
		catch (Exception ex4)
		{
			ExceptionManager.New(ex4, isCritical: true, "TAXI_MANAGERS_ERROR");
		}
		Transform transform = GameObject.Find("CABIN").transform;
		try
		{
			PlayMakerExtensions.GetPlayMaker(transform.Find("Cabin/Ventti/Table/GameManager"), "Use").Fsm.RestartOnEnable = false;
		}
		catch (Exception ex5)
		{
			ExceptionManager.New(ex5, isCritical: false, "VENTII_FIX_ERROR");
		}
		try
		{
			((Component)transform.Find("Cabin/Door/Pivot/Handle")).gameObject.GetComponent<PlayMakerFSM>().Fsm.RestartOnEnable = false;
		}
		catch (Exception ex6)
		{
			ExceptionManager.New(ex6, isCritical: false, "CABIN_DOOR_RESET_FIX_ERROR");
		}
		int k = 1;
		try
		{
			for (; (Object)(object)GameObject.Find($"JunkCar{k}") != (Object)null; k++)
			{
				GameObject val4 = GameObject.Find($"JunkCar{k}");
				val4.GetComponent<PlayMakerFSM>().Fsm.RestartOnEnable = false;
				WorldObjectManager.Instance.Add(val4, DisableOn.Distance);
			}
		}
		catch (Exception ex7)
		{
			ExceptionManager.New(ex7, isCritical: false, $"JUNK_CARS_{k}_ERROR");
		}
		try
		{
			GameObject humans = GameObject.Find("HUMANS");
			foreach (Transform item in from t in GameObject.Find("HUMANS").GetComponentsInChildren<Transform>()
				where (Object)(object)t.parent == (Object)(object)humans.transform
				select t)
			{
				if (!((Object)((Component)item).gameObject).name.EqualsAny("HUMANS", "Fighter2", "Farmer", "FighterPub"))
				{
					WorldObjectManager.Instance.Add(((Component)item).gameObject, DisableOn.Distance).MinimumToggleDistance = 150;
				}
			}
		}
		catch (Exception ex8)
		{
			ExceptionManager.New(ex8, isCritical: false, "HUMANS_ERROR");
		}
		try
		{
			GameObject[] array = (from g in Resources.FindObjectsOfTypeAll<GameObject>()
				where ((Object)g).name == "WaspHive"
				select g).ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].GetComponent<PlayMakerFSM>().Fsm.RestartOnEnable = false;
			}
		}
		catch (Exception ex9)
		{
			ExceptionManager.New(ex9, isCritical: false, "WASPHIVES_ERROR");
		}
		try
		{
			PlayMakerFSM playMaker = PlayMakerExtensions.GetPlayMaker(GameObject.Find("PLAYER/Pivot/AnimPivot/Camera/FPSCamera/1Hand_Assemble/Hand"), "PickUp");
			PlayMakerExtensions.GetState(playMaker, "Drop part").RemoveAction(0);
			PlayMakerExtensions.GetState(playMaker, "Drop part 2").RemoveAction(0);
			PlayMakerExtensions.GetState(playMaker, "Tool picked").RemoveAction(2);
			PlayMakerExtensions.GetState(playMaker, "Drop tool").RemoveAction(0);
		}
		catch (Exception ex10)
		{
			ExceptionManager.New(ex10, isCritical: true, "SATSUMA_HAND_BS_FIX");
		}
		try
		{
			Transform val5 = GameObject.Find("DINGONBIISI").transform.Find("mattres");
			if ((Object)(object)val5 != (Object)null)
			{
				val5.parent = null;
			}
		}
		catch (Exception ex11)
		{
			ExceptionManager.New(ex11, isCritical: false, "MANSION_MATTRES_ERROR");
		}
		try
		{
			GameObject val6 = new GameObject("MOP_ItemAntiClip");
			val6.transform.position = new Vector3(-848.3f, -5.4f, 505.5f);
			val6.transform.eulerAngles = new Vector3(0f, 343.0013f, 0f);
			val6.AddComponent<ItemAntiClip>();
		}
		catch (Exception ex12)
		{
			ExceptionManager.New(ex12, isCritical: true, "ITEM_ANTICLIP_ERROR");
		}
		try
		{
			GameObject val7 = GameObject.Find("PLAYER");
			if ((val7 != null))
			{
				Transform val8 = val7.transform.Find("Pivot/AnimPivot/Camera/FPSCamera/FPSCamera/Watch/Animate/BreathAnim/WristwatchHand/Clock/Pivot/Hour/hour");
				if ((val8 != null))
				{
					((Component)val8).GetComponent<Renderer>().material.renderQueue = 3001;
				}
				Transform val9 = val7.transform.Find("Pivot/AnimPivot/Camera/FPSCamera/FPSCamera/Watch/Animate/BreathAnim/WristwatchHand/Clock/Pivot/Minute/minute");
				if ((val9 != null))
				{
					((Component)val9).GetComponent<Renderer>().material.renderQueue = 3002;
				}
			}
		}
		catch (Exception ex13)
		{
			ExceptionManager.New(ex13, isCritical: false, "HANDWATCH_RENDERER_QUEUE_ERROR");
		}
		try
		{
			GameObject val10 = GameObject.Find("BUS");
			if ((val10 != null))
			{
				val10.AddComponent<BusRollFix>();
			}
		}
		catch (Exception ex14)
		{
			ExceptionManager.New(ex14, isCritical: false, "BUS_ROLL_FIX_ERROR");
		}
		try
		{
			Transform val11 = GameObject.Find("YARD").transform.Find("Building/BEDROOM1/trigger_window_wrap");
			if ((Object)(object)val11 != (Object)null)
			{
				((Component)val11).GetComponent<PlayMakerFSM>().Fsm.RestartOnEnable = false;
			}
		}
		catch (Exception ex15)
		{
			ExceptionManager.New(ex15, isCritical: false, "TRIGGER_WINDOW_WRAP_ERROR");
		}
		try
		{
			GameObject val12 = Resources.FindObjectsOfTypeAll<GameObject>().FirstOrDefault((GameObject g) => ((Object)g).name == "TriggerDiskette");
			if ((Object)(object)val12 != (Object)null)
			{
				PlayMakerExtensions.GetPlayMaker(val12, "Assembly").Fsm.RestartOnEnable = false;
			}
			else
			{
				ModConsole.Log("[MOP] Trigger diskette was null");
			}
		}
		catch (Exception ex16)
		{
			ExceptionManager.New(ex16, isCritical: false, "TRIGGER_DISKETTE_ERROR");
		}
		try
		{
			if ((Object)(object)Resources.FindObjectsOfTypeAll<GameObject>().FirstOrDefault((GameObject g) => ((Object)g).name == "TriggerPlayMode") != (Object)null)
			{
				PlayMakerExtensions.GetPlayMaker(Resources.FindObjectsOfTypeAll<GameObject>().First((GameObject g) => ((Object)g).name == "TriggerPlayMode"), "PlayerTrigger")
					.Fsm.RestartOnEnable = false;
			}
			else
			{
				ModConsole.Log("[MOP] Trigger play mode was null");
			}
		}
		catch (Exception ex17)
		{
			ExceptionManager.New(ex17, isCritical: false, "TRIGGER_PLAY_MODE_ERROR");
		}
		try
		{
			((Component)GameObject.Find("JOBS").transform.Find("StrawberryField")).gameObject.GetComponent<PlayMakerFSM>().Fsm.RestartOnEnable = false;
		}
		catch (Exception ex18)
		{
			ExceptionManager.New(ex18, isCritical: false, "STRAWBERRY_FIELD_FSM");
		}
		try
		{
			GameObject val13 = GameObject.Find("GrannyHiker");
			if ((val13 != null))
			{
				GameObject gameObject = ((Component)val13.transform.Find("Char/skeleton")).gameObject;
				PlayMakerFSM playMaker2 = PlayMakerExtensions.GetPlayMaker(val13, "Logic");
				FsmState state = PlayMakerExtensions.GetState(playMaker2, "Open door");
				List<FsmStateAction> list = state.Actions.ToList();
				list.Add((FsmStateAction)(object)new GrandmaHiker(gameObject, toEnable: false));
				state.Actions = list.ToArray();
				FsmState state2 = PlayMakerExtensions.GetState(playMaker2, "Set mass 2");
				List<FsmStateAction> list2 = state2.Actions.ToList();
				list2.Add((FsmStateAction)(object)new GrandmaHiker(gameObject, toEnable: true));
				state2.Actions = list2.ToArray();
			}
		}
		catch (Exception ex19)
		{
			ExceptionManager.New(ex19, isCritical: false, "GRANDMA_HIKER_FIXES");
		}
		try
		{
			Transform val14 = GameObject.Find("PERAJARVI").transform.Find("ConstructionSite");
			if ((val14 != null))
			{
				val14.parent = null;
			}
		}
		catch (Exception ex20)
		{
			ExceptionManager.New(ex20, isCritical: false, "PERAJARVI_CONSTRUCTION_ERROR");
		}
		try
		{
			((Component)this).gameObject.AddComponent<SatsumaTriggerFixer>();
		}
		catch (Exception ex21)
		{
			ExceptionManager.New(ex21, isCritical: false, "SATSUMA_TRIGGER_FIXER_ERROR");
		}
		try
		{
			foreach (GameObject item2 in from g in Resources.FindObjectsOfTypeAll<GameObject>()
				where ((Object)g).name == "MailBox"
				select g)
			{
				Transform val15 = item2.transform.Find("BoxHatch");
				if ((val15 != null))
				{
					((Component)val15).GetComponent<PlayMakerFSM>().Fsm.RestartOnEnable = false;
				}
			}
		}
		catch (Exception ex22)
		{
			ExceptionManager.New(ex22, isCritical: false, "MAILBOX_ERROR");
		}
		ModConsole.Log("[MOP] Finished applying fixes");
	}

	public void HoodFix(Transform hoodPivot, Transform batteryPivot, Transform batteryTrigger)
	{
		((MonoBehaviour)this).StartCoroutine(HoodFixCoroutine(hoodPivot, batteryPivot, batteryTrigger));
	}

	private IEnumerator HoodFixCoroutine(Transform hoodPivot, Transform batteryPivot, Transform batteryTrigger)
	{
		yield return (object)new WaitForSeconds(2f);
		Transform hood = Resources.FindObjectsOfTypeAll<GameObject>().First((GameObject g) => ((Object)g).name == "hood(Clone)").transform;
		CustomPlayMakerFixedUpdate hoodFixedUpdate = ((Component)hood).gameObject.AddComponent<CustomPlayMakerFixedUpdate>();
		GameObject fiberHood = Resources.FindObjectsOfTypeAll<GameObject>().First((GameObject obj) => ((Object)obj).name == "fiberglass hood(Clone)" && (Object)(object)obj.GetComponent<PlayMakerFSM>() != (Object)null && (Object)(object)obj.GetComponent<MeshCollider>() != (Object)null);
		int retries2 = 0;
		if (FsmManager.IsStockHoodBolted() && (Object)(object)hood.parent != (Object)(object)hoodPivot)
		{
			((Component)hood).gameObject.SetActive(true);
			while ((Object)(object)hood.parent != (Object)(object)hoodPivot)
			{
				if (!((Component)hoodPivot).gameObject.activeSelf)
				{
					yield break;
				}
				FsmManager.ForceHoodAssemble();
				yield return null;
				retries2++;
				if (retries2 == 10)
				{
					break;
				}
			}
		}
		hoodFixedUpdate.StartFixedUpdate();
		if ((Object)(object)fiberHood != (Object)null && FsmManager.IsFiberHoodBolted() && (Object)(object)fiberHood.transform.parent != (Object)(object)hoodPivot)
		{
			retries2 = 0;
			while ((Object)(object)fiberHood.transform.parent != (Object)(object)hoodPivot)
			{
				if (!((Component)hoodPivot).gameObject.activeSelf)
				{
					Satsuma.Instance.AfterFirstEnable = false;
					yield break;
				}
				FsmManager.ForceHoodAssemble();
				yield return null;
				retries2++;
				if (retries2 == 60)
				{
					break;
				}
			}
		}
		((Component)hood).gameObject.AddComponent<SatsumaBoltsAntiReload>();
		fiberHood.gameObject.AddComponent<SatsumaBoltsAntiReload>();
		if ((Object)(object)((Component)hood).gameObject.GetComponent<DelayedHingeManager>() == (Object)null)
		{
			((Component)hood).gameObject.AddComponent<DelayedHingeManager>();
		}
		if ((Object)(object)((Component)hood).gameObject.GetComponent<SatsumaCustomHoodUse>() == (Object)null)
		{
			((Component)hood).gameObject.AddComponent<SatsumaCustomHoodUse>();
		}
		if (FsmManager.IsBatteryInstalled() && (Object)(object)batteryPivot.parent == (Object)null)
		{
			((Component)batteryTrigger).gameObject.SetActive(true);
			((Component)batteryTrigger).gameObject.GetComponent<PlayMakerFSM>().SendEvent("ASSEMBLE");
		}
		HoodFixDone = true;
	}

	internal void ForceDetachTrailer()
	{
		((MonoBehaviour)this).StartCoroutine(ForceDetachTrailerRoutine());
	}

	private IEnumerator ForceDetachTrailerRoutine()
	{
		while (!MopSettings.IsModActive)
		{
			yield return null;
		}
		for (int i = 0; i < 10; i++)
		{
			PlayMakerFSM.BroadcastEvent("TRAILERDETACH");
			yield return null;
		}
	}

	private void SetParent(Transform root, Transform newParent, string objectName)
	{
		try
		{
			root.Find(objectName).parent = newParent;
		}
		catch (Exception ex)
		{
			ExceptionManager.New(ex, isCritical: false, "GAMEFIXES_PARENTCHANGING\n" + ((Object)((Component)root).gameObject).name + " => " + objectName + " => " + (((Object)(object)newParent == (Object)null) ? "null" : ((Object)((Component)newParent).gameObject).name));
		}
	}

	private void SetParent(Transform newParent, string objectName)
	{
		try
		{
			GameObject.Find(objectName).transform.parent = newParent;
		}
		catch (Exception ex)
		{
			ExceptionManager.New(ex, isCritical: false, "GAMEFIXES_PARENTCHANGING_" + objectName);
		}
	}

	private void SetParent(Transform newParent, Transform obj)
	{
		try
		{
			obj.parent = newParent;
		}
		catch (Exception ex)
		{
			ExceptionManager.New(ex, isCritical: false, "GAMEFIXES_PARENTCHANGING_UNKNOWN_TRANSFORM");
		}
	}
}
}
