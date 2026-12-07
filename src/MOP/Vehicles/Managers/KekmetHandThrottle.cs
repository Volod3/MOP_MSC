using System;
using System.Collections.Generic;
using System.Linq;
using HutongGames.PlayMaker;
using MSCLoader;
using UnityEngine;
using MOP.FSM.Actions;
using MOP.FSM;

namespace MOP.Vehicles.Managers
{
internal class KekmetHandThrottle : HandThrottle
{
	private const float MaxMinimumRPM = 500f;

	private float MinRPM
	{
		set
		{
			if (value > 500f)
			{
				value = 500f;
			}
			drivetrain.minRPM = value;
		}
	}

	public KekmetHandThrottle()
		: base("LOD/Dashboard/Throttle")
	{
		try
		{
			GameObject gameObject = ((Component)((Component)this).transform.Find("Simulation/Starter")).gameObject;
			gameObject.FsmInject("Start engine", (Action)base.Invoke);
			gameObject.FsmInject("State 1", (Action)((MonoBehaviour)this).CancelInvoke);
			Invoke();
			PlayMakerFSM playMaker = PlayMakerExtensions.GetPlayMaker(gameObject, "Starter");
			List<FsmStateAction> list = PlayMakerExtensions.GetState(playMaker, "Start engine").Actions.ToList();
			list.RemoveAt(3);
			PlayMakerExtensions.GetState(playMaker, "Start engine").Actions = list.ToArray();
			List<FsmStateAction> list2 = PlayMakerExtensions.GetState(playMaker, "State 1").Actions.ToList();
			list2.RemoveAt(1);
			PlayMakerExtensions.GetState(playMaker, "State 1").Actions = list2.ToArray();
		}
		catch
		{
			throw new Exception("KekmetHandThrottle: Invokers error.");
		}
	}

	protected override void ThrottleUpdate()
	{
		base.ThrottleUpdate();
		MinRPM = base.IdleThrottle * 2500f;
	}
}
}
