using System;
using UnityEngine;

namespace MOP.Helpers
{
internal class MopPauseMenuHandler : MonoBehaviour
{
	private void OnEnable()
	{
		GC.Collect();
	}

	private void OnDisable()
	{
		GC.Collect();
	}
}
}
