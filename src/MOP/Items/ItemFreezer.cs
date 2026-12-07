using UnityEngine;

namespace MOP.Items
{
internal class ItemFreezer : MonoBehaviour
{
	private Vector3 position;

	private Quaternion rotation;

	private readonly Rigidbody rb;

	private bool hasBeenMoving;

	public ItemFreezer()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		position = ((Component)this).transform.position;
		rotation = ((Component)this).transform.rotation;
		rb = ((Component)this).GetComponent<Rigidbody>();
	}

	private void Update()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)rb != (Object)null)
		{
			Vector3 velocity = rb.velocity;
			if ((velocity).magnitude > 0.1f)
			{
				hasBeenMoving = true;
				return;
			}
		}
		if (hasBeenMoving)
		{
			position = ((Component)this).transform.position;
			rotation = ((Component)this).transform.rotation;
		}
		if ((Object)(object)rb != (Object)null)
		{
			rb.isKinematic = true;
			rb.constraints = (RigidbodyConstraints)126;
		}
		((Component)this).transform.position = position;
		((Component)this).transform.rotation = rotation;
	}
}
}
