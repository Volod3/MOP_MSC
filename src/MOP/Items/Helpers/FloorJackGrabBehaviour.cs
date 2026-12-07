using MOP.Vehicles.Cases;
using UnityEngine;

namespace MOP.Items.Helpers
{
internal class FloorJackGrabBehaviour : MonoBehaviour
{
	private Rigidbody rb;

	private const float MinimalDistanceToSatsuma = 2.5f;

	private bool isActionApplied;

	private BoxCollider lifterCollider;

	private Vector3 lifterDefaultSize;

	private const float NewLifterY = 0.01f;

	private void Start()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		rb = ((Component)this).GetComponent<Rigidbody>();
		lifterCollider = ((Component)((Component)this).transform.Find("Lifter/lift")).GetComponent<BoxCollider>();
		lifterDefaultSize = lifterCollider.size;
	}

	private void Update()
	{
		if (IsGrabbed() && IsCloseToSatsuma())
		{
			OnMove();
		}
		else
		{
			OnMoveStop();
		}
	}

	private bool IsGrabbed()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Vector3 velocity = rb.velocity;
		return (velocity).magnitude > 0f;
	}

	private bool IsCloseToSatsuma()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		return Vector3.Distance(Satsuma.Instance.transform.position, ((Component)this).transform.position) < 2.5f;
	}

	private void OnMove()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (!isActionApplied)
		{
			isActionApplied = true;
			Vector3 size = lifterDefaultSize;
			size.y = 0.01f;
			lifterCollider.size = size;
		}
	}

	private void OnMoveStop()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (isActionApplied)
		{
			isActionApplied = false;
			lifterCollider.size = lifterDefaultSize;
		}
	}
}
}
