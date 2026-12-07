using System;
using System.Collections;
using MOP.Common;
using MOP.Common.Enumerations;
using MOP.FSM;
using MOP.Managers;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MOP.Helpers
{
internal class DynamicDrawDistance : MonoBehaviour
{
	private Camera mainCamera;

	private Transform player;

	private const int MaxDrawDistance = 5000;

	private const int FarRenderDistanceY = 20;

	private bool lowEndWasActive;

	private void Start()
	{
		mainCamera = Camera.main;
		player = GameObject.Find("PLAYER").transform;
		((MonoBehaviour)this).StartCoroutine(UpdateDrawDistance());
	}

	private IEnumerator UpdateDrawDistance()
	{
		while (MopSettings.IsModActive)
		{
			yield return (object)new WaitForSeconds(0.5f);
			try
			{
				if ((Object)(object)mainCamera == (Object)null)
				{
					mainCamera = Camera.main;
				}
				if (MOP.DynamicDrawDistance.GetValue())
				{
					float farClipPlane = CalculateDrawDistance();
					if ((Object)(object)mainCamera == (Object)null)
					{
						throw new NullReferenceException("Main camera is null.");
					}
					mainCamera.farClipPlane = farClipPlane;
				}
				if (MopSettings.LowEnd)
				{
					lowEndWasActive = true;
					MopSettings.LowEndTick();
					if ((Object)(object)mainCamera != (Object)null && mainCamera.farClipPlane > MopSettings.LowEndMaxDrawDistance)
					{
						mainCamera.farClipPlane = MopSettings.LowEndMaxDrawDistance;
					}
				}
				else if (lowEndWasActive)
				{
					lowEndWasActive = false;
					ResetFarClip();
				}
			}
			catch (Exception ex)
			{
				ExceptionManager.New(ex, isCritical: false, "DRAW_DISTANCE_ERROR");
				ResetFarClip();
				break;
			}
		}
	}

	private bool IsFarRenderDistanceApplicable()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (MopSettings.Mode >= PerformanceMode.Balanced)
		{
			return player.position.y > 20f;
		}
		return false;
	}

	private float CalculateDrawDistance()
	{
		float num = FsmManager.GetDrawDistance();
		if (IsFarRenderDistanceApplicable())
		{
			num = 5000f;
		}
		else if (SectorManager.Instance.IsPlayerInSector())
		{
			num = SectorManager.Instance.GetCurrentSectorDrawDistance();
		}
		if (num > FsmManager.GetDrawDistance() && !IsFarRenderDistanceApplicable())
		{
			num = FsmManager.GetDrawDistance();
		}
		return num;
	}

	private void ResetFarClip()
	{
		try
		{
			if ((Object)(object)Camera.main == (Object)null)
			{
				throw new NullReferenceException("Main Camera does not exist.");
			}
			Camera.main.farClipPlane = FsmManager.GetDrawDistance();
		}
		catch (Exception ex)
		{
			ExceptionManager.New(ex, isCritical: false, "RESET_FAR_CLIP_ERROR");
		}
	}
}
}
