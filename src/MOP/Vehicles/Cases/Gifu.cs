using MOP.Common.Enumerations;
using MOP.FSM;
using MOP.Vehicles.Managers;
using UnityEngine;

namespace MOP.Vehicles.Cases
{
internal class Gifu : Vehicle
{
	public Gifu(string gameObjectName)
		: base(gameObjectName)
	{
		vehicleType = VehiclesTypes.Gifu;
		PlayMakerFSM[] componentsInChildren = ((Component)base.gameObject.transform.Find("Dashboard/Knobs")).GetComponentsInChildren<PlayMakerFSM>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].Fsm.RestartOnEnable = false;
		}
		((Component)base.gameObject.transform.Find("ShitTank")).gameObject.GetComponent<PlayMakerFSM>().Fsm.RestartOnEnable = false;
		((Component)base.transform.Find("Dashboard/Odometer")).gameObject.GetComponent<PlayMakerFSM>().Fsm.RestartOnEnable = false;
		base.transform.Find("Simulation/Airbrakes").GetPlayMaker("Air Pressure").Fsm.RestartOnEnable = false;
		base.gameObject.AddComponent<GifuHandThrottle>();
	}
}
}
