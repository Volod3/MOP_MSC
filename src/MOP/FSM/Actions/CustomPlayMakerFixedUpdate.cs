using MOP.Common;
using MSCLoader;
using UnityEngine;

namespace MOP.FSM.Actions
{
internal class CustomPlayMakerFixedUpdate : MonoBehaviour
{
	private readonly PlayMakerFSM[] fsms;

	private bool isRunning;

	public CustomPlayMakerFixedUpdate()
	{
		if (!((Object)((Component)this).gameObject).name.Contains("wheel"))
		{
			Component componentByName = ((Component)this).gameObject.GetComponentByName("PlayMakerFixedUpdate");
			if ((Object)(object)componentByName == (Object)null)
			{
				ModConsole.LogError("[MOP] No PlayMakerFixedUpdate component found in " + ((Object)((Component)this).gameObject).name + ".");
				return;
			}
			Object.Destroy((Object)(object)componentByName);
		}
		fsms = ((Component)this).GetComponents<PlayMakerFSM>();
	}

	private void FixedUpdate()
	{
		if (!isRunning)
		{
			return;
		}
		for (int i = 0; i < fsms.Length; i++)
		{
			if (fsms[i].Active && fsms[i].Fsm.HandleFixedUpdate)
			{
				fsms[i].Fsm.FixedUpdate();
			}
		}
	}

	public void StartFixedUpdate()
	{
		isRunning = true;
	}
}
}
