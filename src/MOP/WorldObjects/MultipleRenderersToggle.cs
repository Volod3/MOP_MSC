using System;
using System.Linq;
using MOP.Common.Enumerations;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MOP.WorldObjects
{
internal class MultipleRenderersToggle : GenericObject
{
	private Renderer[] renderers;

	public MultipleRenderersToggle(GameObject gameObject, DisableOn disableOn = DisableOn.Distance, int distance = 200)
		: base(gameObject, distance, disableOn)
	{
		renderers = gameObject.GetComponentsInChildren<Renderer>(true).ToArray();
		if (renderers.Length == 0)
		{
			throw new Exception("[MOP] (RenderersToggle) Couldn't find the renderers of " + ((Object)gameObject).name);
		}
	}

	public override void Toggle(bool enabled)
	{
		if (renderers[0].enabled == enabled)
		{
			return;
		}
		for (int i = 0; i < renderers.Length; i++)
		{
			if (((Component)renderers[i]).gameObject.activeSelf)
			{
				renderers[i].enabled = enabled;
			}
		}
	}
}
}
