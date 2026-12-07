using System.Collections;
using MOP.Common;
using UnityEngine;

namespace MOP.Vehicles.Managers
{
internal class BusRollFix : MonoBehaviour
{
	private IEnumerator currentPositionFixRoutine;

	private void OnEnable()
	{
		if (currentPositionFixRoutine != null)
		{
			((MonoBehaviour)this).StopCoroutine(currentPositionFixRoutine);
			currentPositionFixRoutine = null;
		}
		currentPositionFixRoutine = PositionFixRoutine();
		((MonoBehaviour)this).StartCoroutine(currentPositionFixRoutine);
	}

	private IEnumerator PositionFixRoutine()
	{
		while (MopSettings.IsModActive)
		{
			yield return (object)new WaitForSeconds(5f);
			if (((Component)this).transform.localEulerAngles.z > 20f && ((Component)this).transform.localEulerAngles.z < 340f && !(Vector3.Distance(Hypervisor.Instance.GetPlayer().position, ((Component)this).transform.position) < 300f))
			{
				Vector3 localEulerAngles = ((Component)this).transform.localEulerAngles;
				localEulerAngles.z = 0f;
				((Component)this).transform.localEulerAngles = localEulerAngles;
			}
		}
	}
}
}
