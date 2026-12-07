using System;
using MOP.Common.Enumerations;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MOP.WorldObjects
{
internal class RendererToggle : GenericObject
{
	private Renderer renderer;

	public RendererToggle(GameObject gameObject, DisableOn disableOn, int distance = 200)
		: base(gameObject, distance, disableOn)
	{
		renderer = base.gameObject.GetComponent<Renderer>();
		if ((Object)(object)renderer == (Object)null)
		{
			throw new Exception("[MOP] Couldn't find the renderer of " + ((Object)gameObject).name);
		}
	}

	public override void Toggle(bool enabled)
	{
		if (((Component)renderer).gameObject.activeSelf && renderer.enabled != enabled)
		{
			renderer.enabled = enabled;
		}
	}
}
}
