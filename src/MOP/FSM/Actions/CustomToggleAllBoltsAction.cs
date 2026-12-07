using System.Collections.Generic;
using HutongGames.PlayMaker;
using UnityEngine;

namespace MOP.FSM.Actions
{
internal class CustomToggleAllBoltsAction : FsmStateAction
{
	private List<GameObject> bolts;

	private bool isEnabled;

	public CustomToggleAllBoltsAction(GameObject boltsParent, bool isEnabled)
	{
		this.isEnabled = isEnabled;
		bolts = new List<GameObject>();
		bolts.Add(boltsParent.gameObject);
		Transform[] componentsInChildren = boltsParent.GetComponentsInChildren<Transform>();
		foreach (Transform val in componentsInChildren)
		{
			bolts.Add(((Component)val).gameObject);
		}
	}

	public override void OnEnter()
	{
		foreach (GameObject bolt in bolts)
		{
			bolt.SetActive(isEnabled);
		}
		((FsmStateAction)this).Finish();
	}
}
}
