using MOP.Common.Enumerations;
using UnityEngine;

namespace MOP.Vehicles.Cases
{
internal class Jonnez : Vehicle
{
	public Jonnez(string gameObjectName)
		: base(gameObjectName)
	{
		vehicleType = VehiclesTypes.Jonnez;
		((Component)base.gameObject.transform.Find("Kickstand")).GetComponent<PlayMakerFSM>().Fsm.RestartOnEnable = false;
		Transform[] componentsInChildren = ((Component)base.transform.Find("Wheels")).GetComponentsInChildren<Transform>();
		foreach (Transform val in componentsInChildren)
		{
			if (((Object)((Component)val).gameObject).name.StartsWith("Moped_wheel"))
			{
				((Component)val).gameObject.GetComponent<PlayMakerFSM>().Fsm.RestartOnEnable = false;
			}
		}
		((Component)base.gameObject.transform.Find("LOD/PlayerTrigger")).GetComponent<PlayMakerFSM>().Fsm.RestartOnEnable = false;
	}

	public override bool IsOnGround()
	{
		return drivetrain.torque == 0f;
	}
}
}
