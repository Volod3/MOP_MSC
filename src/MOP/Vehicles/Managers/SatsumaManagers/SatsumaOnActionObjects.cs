using MOP.Common.Enumerations;
using UnityEngine;

namespace MOP.Vehicles.Managers.SatsumaManagers
{
internal class SatsumaOnActionObjects
{
	public GameObject GameObject;

	public PlayMakerFSM FSM;

	public SatsumaEnableOn EnableOn;

	public SatsumaOnActionObjects(GameObject GameObject, SatsumaEnableOn EnableOn)
	{
		this.GameObject = GameObject;
		this.EnableOn = EnableOn;
	}

	public SatsumaOnActionObjects(PlayMakerFSM FSM, SatsumaEnableOn EnableOn)
	{
		this.FSM = FSM;
		this.EnableOn = EnableOn;
	}
}
}
