using System.Collections.Generic;
using System.Linq;
using HutongGames.PlayMaker;
using MOP.FSM;
using MOP.FSM.Actions;
using MOP.Managers;
using UnityEngine;

namespace MOP.Vehicles.Managers.SatsumaManagers
{
internal class SatsumaRadiatorHoseFix : MonoBehaviour
{
	private void Start()
	{
		PlayMakerFSM playMaker = ((Component)this).gameObject.GetPlayMaker("Removal");
		GameObject radiatorHose = ItemsManager.Instance.GetRadiatorHose3();
		playMaker.FsmVariables.FindFsmGameObject("Part").Value = ItemsManager.Instance.GetRadiatorHose3();
		List<FsmStateAction> list = playMaker.GetState("Remove part").Actions.ToList();
		CustomCreateObject item = new CustomCreateHose(((Component)this).gameObject, radiatorHose);
		list.Insert(0, (FsmStateAction)(object)item);
		playMaker.GetState("Remove part").Actions = list.ToArray();
	}
}
}
