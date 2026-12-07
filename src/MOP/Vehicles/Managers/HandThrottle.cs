using System;
using HutongGames.PlayMaker;
using MOP.FSM;
using UnityEngine;

namespace MOP.Vehicles.Managers
{
internal class HandThrottle : MonoBehaviour
{
	protected Drivetrain drivetrain;

	protected AxisCarController axisCarController;

	protected FsmFloat handThrottleValue;

	private const float ThrottleMax = 1f;

	protected float Throttle
	{
		get
		{
			return drivetrain.throttle;
		}
		set
		{
			if (value > 1f)
			{
				value = 1f;
			}
			drivetrain.throttle = value;
		}
	}

	protected float IdleThrottle
	{
		get
		{
			return drivetrain.idlethrottle;
		}
		set
		{
			drivetrain.idlethrottle = value;
		}
	}

	public HandThrottle(string throttlePath)
	{
		try
		{
			drivetrain = ((Component)this).gameObject.GetComponent<Drivetrain>();
			axisCarController = ((Component)this).gameObject.GetComponent<AxisCarController>();
		}
		catch
		{
			throw new Exception("HandThrottle: Components not found.");
		}
		try
		{
			Transform t = ((Component)this).transform.Find(throttlePath);
			handThrottleValue = t.GetPlayMaker("Use").FsmVariables.GetFsmFloat("Throttle");
			((Behaviour)t.GetPlayMaker("Throttle")).enabled = false;
		}
		catch
		{
			throw new Exception("HandThrottle: FSM tweaks issue.");
		}
	}

	protected void Invoke()
	{
		((MonoBehaviour)this).InvokeRepeating("ThrottleUpdate", 0f, 1.5E-05f);
	}

	protected virtual void ThrottleUpdate()
	{
		IdleThrottle = handThrottleValue.Value;
		Throttle = ((CarController)axisCarController).throttle + IdleThrottle;
	}
}
}
