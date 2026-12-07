using System.Collections;
using UnityEngine;

namespace MOP.Vehicles.Managers.SatsumaManagers
{
internal class SatsumaExhaustMufflerFix : MonoBehaviour
{
	private GameObject triggerMufflers;

	private IEnumerator currentWaitTrigger;

	private void Awake()
	{
		triggerMufflers = ((Component)((Component)this).transform.root.Find("MiscParts/Triggers Mufflers")).gameObject;
		if (((Component)this).transform.childCount > 0)
		{
			StartEnumerator();
		}
	}

	private void OnTransformChildrenChanged()
	{
		StartEnumerator();
	}

	private void StartEnumerator()
	{
		if (currentWaitTrigger == null)
		{
			currentWaitTrigger = WaitTriggerCheck();
			((MonoBehaviour)this).StartCoroutine(currentWaitTrigger);
		}
	}

	private IEnumerator WaitTriggerCheck()
	{
		while (((Component)this).transform.childCount > 0)
		{
			yield return (object)new WaitForSeconds(2f);
		}
		yield return (object)new WaitForSeconds(2f);
		if (((Component)this).transform.childCount == 0)
		{
			triggerMufflers.SetActive(true);
		}
		currentWaitTrigger = null;
	}
}
}
