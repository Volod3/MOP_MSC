using MOP.Common.Enumerations;
using UnityEngine;

namespace MOP.WorldObjects
{
internal abstract class GenericObject
{
	protected GameObject gameObject;

	private readonly int distance;

	private readonly DisableOn disableOn;

	public GameObject GameObject => gameObject;

	public int Distance => distance;

	public Transform transform => gameObject.transform;

	public DisableOn DisableOn => disableOn;

	public int MinimumToggleDistance { get; set; }

	public GenericObject(GameObject gameObject, int distance = 200, DisableOn disableOn = DisableOn.Distance)
	{
		this.gameObject = gameObject;
		this.distance = distance;
		this.disableOn = disableOn;
	}

	public abstract void Toggle(bool enabled);

	public string GetName()
	{
		return ((Object)gameObject).name;
	}
}
}
