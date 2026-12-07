using System;
using System.Collections.Generic;
using MOP.Common.Enumerations;
using MOP.FSM;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MOP.Vehicles.Cases
{
internal class Hayosiko : Vehicle
{
	private readonly string[] partialDisableItemNames = new string[19]
	{
		"CoG", "FuelTank", "HookFront", "HookRear", "RadioPivot", "Odometer", "LOD", "wheelFL", "wheelFR", "wheelRL",
		"wheelRR", "StagingWheel", "DriverDoors", "RearDoor", "SideDoor", "body", "GetInPivot", "Colliders", "Starter"
	};

	private readonly GameObject[] partialDisableItems;

	public Hayosiko(string gameObjectName = "HAYOSIKO(1500kg, 250)")
		: base(gameObjectName)
	{
		vehicleType = VehiclesTypes.Hayosiko;
		((Component)base.transform.Find("Odometer")).gameObject.GetComponent<PlayMakerFSM>().Fsm.RestartOnEnable = false;
		try
		{
			List<GameObject> list = new List<GameObject>();
			string[] array = partialDisableItemNames;
			foreach (string text in array)
			{
				Transform val = base.transform.Find(text);
				if ((val != null))
				{
					list.Add(((Component)val).gameObject);
				}
			}
			partialDisableItems = list.ToArray();
		}
		catch
		{
			throw new Exception("Couldn't find partial disable items.");
		}
		Toggle = ToggleFull;
	}

	public void ToggleFull(bool enabled)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (!FsmManager.PlayerHasHayosikoKey())
		{
			TogglePartial(enabled);
			return;
		}
		TogglePartial(enabled: true);
		if (!enabled)
		{
			MoveNonDisableableObjects(temporaryParent);
			colliders.parent = temporaryParent;
		}
		base.gameObject.SetActive(enabled);
		if (enabled)
		{
			MoveNonDisableableObjects(null);
			colliders.parent = base.transform;
			colliders.localPosition = colliderPosition;
		}
	}

	public void TogglePartial(bool enabled)
	{
		if (partialDisableItems[0].activeSelf != enabled)
		{
			for (int i = 0; i < partialDisableItems.Length; i++)
			{
				partialDisableItems[i].SetActive(enabled);
			}
		}
	}
}
}
