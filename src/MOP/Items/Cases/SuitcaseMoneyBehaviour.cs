using UnityEngine;

namespace MOP.Items.Cases
{
internal class SuitcaseMoneyBehaviour : MonoBehaviour
{
	private bool triggered;

	private void OnEnable()
	{
		if (!triggered)
		{
			((Component)this).GetComponent<PlayMakerFSM>().Fsm.RestartOnEnable = false;
			triggered = true;
		}
	}
}
}
