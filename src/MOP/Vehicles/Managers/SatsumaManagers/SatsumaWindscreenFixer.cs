using UnityEngine;

namespace MOP.Vehicles.Managers.SatsumaManagers
{
internal class SatsumaWindscreenFixer : MonoBehaviour
{
	private bool fixWindscreen;

	private PlayMakerFSM fsm;

	private void Awake()
	{
		fsm = ((Component)this).GetComponent<PlayMakerFSM>();
	}

	private void OnEnable()
	{
		if (fixWindscreen)
		{
			fsm.SendEvent("REPAIR");
			fixWindscreen = false;
		}
	}

	internal void FixWindscreen()
	{
		fixWindscreen = true;
	}
}
}
