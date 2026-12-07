using HutongGames.PlayMaker;
using MOP.FSM;
using UnityEngine;

namespace MOP.Vehicles.Managers.SatsumaManagers
{
internal class SatsumaSeatsManager : MonoBehaviour
{
	private Rigidbody rb;

	private FsmFloat tightness;

	private float defaultMass;

	private float lastTightnessValue;

	private void Awake()
	{
		rb = ((Component)this).GetComponent<Rigidbody>();
		tightness = ((Component)this).gameObject.GetPlayMaker("BoltCheck").FsmVariables.GetFsmFloat("Tightness");
		defaultMass = rb.mass;
		lastTightnessValue = tightness.Value;
		rb.mass = ((tightness.Value > 7f) ? defaultMass : 1f);
	}

	private void Update()
	{
		if (lastTightnessValue != tightness.Value)
		{
			rb.mass = ((tightness.Value > 7f) ? defaultMass : 1f);
			lastTightnessValue = tightness.Value;
		}
	}
}
}
