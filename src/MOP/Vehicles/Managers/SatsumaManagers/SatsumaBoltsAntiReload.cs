using System;
using MOP.Common;
using MOP.FSM;
using MOP.Vehicles.Cases;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MOP.Vehicles.Managers.SatsumaManagers
{
internal class SatsumaBoltsAntiReload : MonoBehaviour
{
	private readonly PlayMakerFSM fsm;

	private readonly float breakForce;

	private readonly float breakTorque;

	private readonly FixedJoint fixedJoint;

	private readonly HingeJoint hingeJoint;

	private bool glued;

	public SatsumaBoltsAntiReload()
	{
		Satsuma.Instance.AddPart(this);
		try
		{
			string name = ((((Component)this).gameObject.GetPlayMaker("BoltCheck") != null) ? "BoltCheck" : "Use");
			fsm = ((Component)this).gameObject.GetPlayMaker(name);
			if (!((Object)(object)fsm == (Object)null))
			{
				fsm.Fsm.RestartOnEnable = false;
				fixedJoint = ((Component)this).gameObject.GetComponent<FixedJoint>();
				hingeJoint = ((Component)this).gameObject.GetComponent<HingeJoint>();
				if ((fixedJoint != null))
				{
					breakTorque = ((Joint)fixedJoint).breakTorque;
					breakForce = ((Joint)fixedJoint).breakForce;
				}
				else if ((hingeJoint != null))
				{
					breakTorque = ((Joint)hingeJoint).breakTorque;
					breakForce = ((Joint)hingeJoint).breakForce;
				}
				if ((Object)(object)((Component)this).transform.root == (Object)(object)Satsuma.Instance.transform)
				{
					glued = true;
				}
			}
		}
		catch (Exception ex)
		{
			ExceptionManager.New(ex, isCritical: true, "BOLTS_ANTI_LOAD_SCRIPT_ERROR_" + ((Component)this).gameObject.Path());
		}
	}

	private void Update()
	{
		if (glued)
		{
			if ((fixedJoint != null))
			{
				GlueFixedJoint();
			}
			else if ((hingeJoint != null))
			{
				GlueHingeJoint();
			}
		}
	}

	private void GlueFixedJoint()
	{
		((Joint)fixedJoint).breakTorque = float.PositiveInfinity;
		((Joint)fixedJoint).breakForce = float.PositiveInfinity;
	}

	private void GlueHingeJoint()
	{
		((Joint)hingeJoint).breakTorque = float.PositiveInfinity;
		((Joint)hingeJoint).breakForce = float.PositiveInfinity;
	}

	public void Unglue()
	{
		glued = false;
		if ((hingeJoint != null))
		{
			((Joint)hingeJoint).breakForce = breakForce;
			((Joint)hingeJoint).breakTorque = breakTorque;
		}
		else if ((fixedJoint != null))
		{
			((Joint)fixedJoint).breakForce = breakForce;
			((Joint)fixedJoint).breakTorque = breakTorque;
		}
		if ((Object)(object)this != (Object)null)
		{
			((Behaviour)this).enabled = false;
		}
	}

	public void Glue()
	{
		if ((hingeJoint != null))
		{
			GlueHingeJoint();
		}
		if ((fixedJoint != null))
		{
			GlueFixedJoint();
		}
	}
}
}
