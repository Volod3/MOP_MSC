using System;
using UnityEngine;

namespace MOP.Vehicles.Managers
{
internal class GifuHandThrottle : HandThrottle
{
	private readonly GameObject key;

	private bool isInvoked;

	public GifuHandThrottle()
		: base("LOD/Dashboard/ButtonHandThrottle")
	{
		try
		{
			key = ((Component)((Component)this).transform.Find("LOD/Dashboard/KeyHole/Keys/Key")).gameObject;
			handThrottleValue.Value = 0.13f;
		}
		catch
		{
			throw new Exception("GifuHandThrottle: Key not found.");
		}
	}

	private void Update()
	{
		if (isInvoked && !key.activeSelf)
		{
			isInvoked = false;
			((MonoBehaviour)this).CancelInvoke();
		}
		else if (!isInvoked && key.activeSelf)
		{
			isInvoked = true;
			Invoke();
		}
	}
}
}
