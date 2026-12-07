using System.Collections;
using System.Linq;
using HutongGames.PlayMaker;
using MOP.FSM;
using MOP.FSM.Actions;
using UnityEngine;

namespace MOP.Items.Helpers
{
internal class CashRegisterBehaviour : MonoBehaviour
{
	private IEnumerator packagesRoutine;

	public void Packages()
	{
		if (packagesRoutine != null)
		{
			((MonoBehaviour)this).StopCoroutine(packagesRoutine);
		}
		packagesRoutine = PackagesCoroutine();
		((MonoBehaviour)this).StartCoroutine(packagesRoutine);
	}

	private IEnumerator PackagesCoroutine()
	{
		yield return (object)new WaitForSeconds(2f);
		GameObject[] array = (from g in GameObject.FindGameObjectsWithTag("ITEM")
			where ((Object)g).name == "amis-auto ky package(xxxxx)" && g.activeSelf
			select g).ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			array[i].AddComponent<ItemBehaviour>();
			array[i].GetPlayMaker("Use").GetState("State 1").AddAction((FsmStateAction)(object)new CustomPackageHandler(array[i]));
		}
	}
}
}
