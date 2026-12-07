using MOP.Common;
using MOP.Common.Enumerations;
using MOP.Common.Interfaces;
using UnityEngine;

namespace MOP.WorldObjects
{
internal class SkidmarkObject : GenericObject, IDisableUnderCondition
{
	public SkidmarkObject(GameObject gameObject, int distance = 200, DisableOn disableOn = DisableOn.Distance)
		: base(gameObject, distance, disableOn)
	{
	}

	public bool IsConditionMet()
	{
		if (MopSettings.Mode == PerformanceMode.Performance)
		{
			return true;
		}
		if (MOP.AlwaysDisableSkidmarks.GetValue() || MopSettings.LowEnd)
		{
			return true;
		}
		return false;
	}

	public override void Toggle(bool enabled)
	{
		gameObject.SetActive(!IsConditionMet());
	}
}
}
