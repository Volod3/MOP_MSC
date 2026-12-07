using System.Collections;
using System.Collections.Generic;
using MOP.FSM;
using MOP.Vehicles.Cases;
using UnityEngine;

namespace MOP.Items.Cases
{
internal class RearBumperBehaviour : MonoBehaviour
{
	private Collider coll;

	private List<Collider> ignored;

	private bool seekColliders;

	private PlayMakerFSM fsm;

	private void Start()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		coll = ((Component)this).GetComponent<Collider>();
		ignored = new List<Collider>();
		fsm = ((Component)this).gameObject.GetPlayMaker("BoltCheck");
		seekColliders = (Object)(object)((Component)this).transform.root == (Object)(object)Satsuma.Instance.transform;
		if (!seekColliders)
		{
			return;
		}
		Collider[] array = Physics.OverlapSphere(((Component)this).transform.position, 5f);
		foreach (Collider val in array)
		{
			if ((Object)(object)((Component)val).transform.root == (Object)(object)Satsuma.Instance.transform)
			{
				Physics.IgnoreCollision(coll, val);
				ignored.Add(val);
			}
		}
		((MonoBehaviour)this).StartCoroutine(ReloadBolts());
	}

	private IEnumerator ReloadBolts()
	{
		fsm.Fsm.RestartOnEnable = true;
		yield return null;
		fsm.Fsm.RestartOnEnable = false;
	}

	private void OnCollisionEnter(Collision other)
	{
		if (seekColliders && (Object)(object)other.transform.root == (Object)(object)Satsuma.Instance.transform && !ignored.Contains(other.collider))
		{
			Physics.IgnoreCollision(coll, other.collider);
			ignored.Add(other.collider);
		}
	}

	internal void OnDetach()
	{
		((MonoBehaviour)this).StartCoroutine(DetachAction());
	}

	private IEnumerator DetachAction()
	{
		yield return (object)new WaitForSeconds(1f);
		for (int i = 0; i < ignored.Count; i++)
		{
			if ((Object)(object)ignored[i] != (Object)null)
			{
				Physics.IgnoreCollision(coll, ignored[i], false);
			}
		}
		seekColliders = false;
	}

	internal void OnAttach()
	{
		seekColliders = true;
	}
}
}
