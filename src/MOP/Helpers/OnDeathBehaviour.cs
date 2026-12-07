using System;
using UnityEngine;

namespace MOP.Helpers
{
internal class OnDeathBehaviour : MonoBehaviour
{
	private Action action;

	public void Initialize(Action action)
	{
		this.action = action;
	}

	private void OnEnable()
	{
		action();
	}
}
}
