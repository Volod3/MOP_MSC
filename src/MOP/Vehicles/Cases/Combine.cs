using MOP.Common.Enumerations;
using MOP.FSM;
using MOP.Rules;
using MOP.Rules.Types;
using UnityEngine;

namespace MOP.Vehicles.Cases
{
internal class Combine : Vehicle
{
	public Combine(string gameObjectName)
		: base(gameObjectName)
	{
		vehicleType = VehiclesTypes.Combine;
		Toggle = ToggleCombineActive;
		IgnoreRule ignoreRule = RulesManager.Instance.GetList<IgnoreRule>().Find((IgnoreRule v) => v.ObjectName == ((Object)base.gameObject).name);
		if (ignoreRule != null)
		{
			Toggle = base.IgnoreToggle;
			if (ignoreRule.TotalIgnore)
			{
				IsActive = false;
			}
		}
	}

	public void ToggleCombineActive(bool enabled)
	{
		if (FsmManager.IsCombineAvailable())
		{
			ToggleActive(enabled);
		}
	}
}
}
