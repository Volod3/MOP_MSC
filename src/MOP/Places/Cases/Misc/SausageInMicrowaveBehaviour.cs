using UnityEngine;

namespace MOP.Places.Cases.Misc
{
internal class SausageInMicrowaveBehaviour : MonoBehaviour
{
	private const float RotateSpeed = 0.5f;

	private float timer;

	private const float WaitTime = 4f;

	private const float RunTime = 75f;

	private void FixedUpdate()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		timer += Time.deltaTime;
		if (!(timer < 4f) && timer < 75f)
		{
			Vector3 localEulerAngles = ((Component)this).transform.localEulerAngles;
			localEulerAngles.z += 0.5f;
			((Component)this).transform.localEulerAngles = localEulerAngles;
		}
	}

	private void OnEnable()
	{
		timer = 0f;
	}
}
}
