using MOP.Common;
using MOP.Common.Enumerations;
using UnityEngine;

namespace MOP.WorldObjects
{
internal class SimpleObjectToggle : GenericObject
{
	public SimpleObjectToggle(GameObject gameObject, DisableOn disableOn = DisableOn.Distance, int distance = 200)
		: base(gameObject, distance, disableOn)
	{
	}

	public override void Toggle(bool enabled)
	{
		if (CustomExtensions.HasFlag(base.DisableOn, DisableOn.IgnoreInQualityMode) && MopSettings.Mode == PerformanceMode.Quality)
		{
			enabled = true;
		}
		if (CustomExtensions.HasFlag(base.DisableOn, DisableOn.IgnoreInBalancedAndAbove) && MopSettings.Mode >= PerformanceMode.Balanced)
		{
			enabled = true;
		}
		if ((Object)(object)gameObject != (Object)null && gameObject.activeSelf != enabled)
		{
			gameObject.SetActive(enabled);
		}
	}
}
}
