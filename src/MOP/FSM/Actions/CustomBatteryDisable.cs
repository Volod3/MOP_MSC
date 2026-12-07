using HutongGames.PlayMaker;
using UnityEngine;

namespace MOP.FSM.Actions
{
public class CustomBatteryDisable : FsmStateAction
{
	private FsmBool fsmBoolInstalled;

	private GameObject batteryTerminalMinus;

	public CustomBatteryDisable()
	{
		fsmBoolInstalled = GameObject.Find("Database/DatabaseWiring/WiringBatteryMinus").GetPlayMaker("Data").FsmVariables.FindFsmBool("Installed");
		batteryTerminalMinus = ((Component)GameObject.Find("SATSUMA(557kg, 248)").transform.Find("Wiring/Parts/battery_terminal_minus(xxxxx)")).gameObject;
	}

	public override void OnEnter()
	{
		batteryTerminalMinus.SetActive(fsmBoolInstalled.Value);
		((FsmStateAction)this).Finish();
	}
}
}
