using System;
using System.Collections.Generic;
using System.Linq;
using HutongGames.PlayMaker;
using MOP.Common;
using MOP.FSM;
using MOP.Vehicles.Cases;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MOP.Vehicles.Managers.SatsumaManagers
{
internal class SatsumaPartMassManager : MonoBehaviour
{
	private float objectMass;

	private FsmFloat carMass;

	private bool isClean;

	private void Awake()
	{
		if ((Object)(object)((Component)this).transform.root != (Object)(object)((Component)this).transform && !((Object)((Component)((Component)this).transform.root).gameObject).name.EqualsAny("SATSUMA(557kg, 248)", "CARPARTS"))
		{
			Object.Destroy((Object)(object)this);
		}
	}

	private void OnEnable()
	{
		if (!isClean)
		{
			isClean = true;
			try
			{
				PlayMakerFSM playMaker = ((Component)this).gameObject.GetPlayMaker("Removal");
				if (!(playMaker != null))
				{
					throw new Exception("SatsumaPartMassManager: " + ((Object)((Component)this).gameObject).name + " - Removal PlayMakerFSM is missing!\n\nPath: " + ((Component)this).gameObject.Path());
				}
				objectMass = playMaker.FsmVariables.GetFsmFloat("Mass").Value;
				carMass = PlayMakerGlobals.Instance.Variables.FindFsmFloat("CarMass");
				if (((Object)((Component)this).gameObject).name.ContainsAny("strut", "antenna", "marker light"))
				{
					FsmState obj = playMaker.GetState("Disable trigger") ?? throw new Exception("SatsumaPartMassManager: " + ((Object)((Component)this).gameObject).name + " - disableTrigger is null or empty.");
					List<FsmStateAction> list = obj.Actions.ToList();
					if (list == null)
					{
						throw new Exception("SatsumaPartMassManager: " + ((Object)((Component)this).gameObject).name + " - actionList is null or empty.");
					}
					list.RemoveAt(0);
					obj.Actions = list.ToArray();
					FsmState obj2 = playMaker.GetState("Remove part") ?? throw new Exception("SatsumaPartMassManager: " + ((Object)((Component)this).gameObject).name + " - removePart is null or empty.");
					List<FsmStateAction> list2 = obj2.Actions.ToList();
					if (list2 == null)
					{
						throw new Exception("SatsumaPartMassManager: " + ((Object)((Component)this).gameObject).name + " - rpActionList is null or empty.");
					}
					list2.RemoveAt(9);
					obj2.Actions = list2.ToArray();
				}
				else
				{
					FsmState obj3 = playMaker.GetState("Add mass") ?? throw new Exception("SatsumaPartMassManager: " + ((Object)((Component)this).gameObject).name + " - disableTrigger is null or empty.");
					List<FsmStateAction> list3 = obj3.Actions.ToList();
					if (list3 == null)
					{
						throw new Exception("SatsumaPartMassManager: " + ((Object)((Component)this).gameObject).name + " - actionList is null or empty.");
					}
					list3.RemoveAt(0);
					obj3.Actions = list3.ToArray();
					FsmState obj4 = playMaker.GetState("Remove part") ?? throw new Exception("SatsumaPartMassManager: " + ((Object)((Component)this).gameObject).name + " - removePart(2) is null or empty.");
					List<FsmStateAction> list4 = obj4.Actions.ToList();
					if (list4 == null)
					{
						throw new Exception("SatsumaPartMassManager: " + ((Object)((Component)this).gameObject).name + " - rpActionList(2) is null or empty.");
					}
					list4.RemoveAt(7);
					obj4.Actions = list4.ToArray();
				}
				if (((Component)this).gameObject.activeSelf)
				{
					FsmFloat obj5 = carMass;
					obj5.Value -= objectMass;
				}
			}
			catch (Exception ex)
			{
				ExceptionManager.New(ex, isCritical: true, "There was an error with SatsumaPartMassManager: " + ((Component)this).gameObject.Path());
			}
		}
		if ((Object)(object)((Component)((Component)this).gameObject.transform.root).gameObject == (Object)(object)Satsuma.Instance.gameObject)
		{
			FsmFloat obj6 = carMass;
			obj6.Value += objectMass;
		}
	}

	private void OnDisable()
	{
		if ((Object)(object)((Component)((Component)this).gameObject.transform.root).gameObject == (Object)(object)Satsuma.Instance.gameObject)
		{
			FsmFloat obj = carMass;
			obj.Value -= objectMass;
		}
	}
}
}
