using System;
using System.Text;
using MOP.Common;
using MOP.Managers;
using MOP.Vehicles.Cases;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MOP.DebugTools
{
internal class DebugMonitor : MonoBehaviour
{
	private enum DebugPage
	{
		MopInfo,
		SatsumaInfo,
		PlayerInfo
	}

	private TextMesh fps;

	private TextMesh fpsShadow;

	private DebugPage debugPage;

	private long lastMemoryUsage;

	private long[] differenceAverage = new long[128];

	private int differenceCounter;

	private Transform satsuma;

	private Transform block;

	private Transform driverHeadPivot;

	private Vector3 lastSatsumaPosition;

	private Vector3 blockInitRot;

	private Vector3 driverHeadPivotRot;

	private void Start()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = Object.Instantiate<GameObject>(((Component)GameObject.Find("GUI").transform.Find("HUD/FPS/HUDValue")).gameObject);
		val.transform.localPosition = new Vector3(val.transform.position.x, val.transform.position.y + 10f, val.transform.position.z);
		PlayMakerFSM[] components = val.GetComponents<PlayMakerFSM>();
		for (int i = 0; i < components.Length; i++)
		{
			((Behaviour)components[i]).enabled = false;
		}
		fps = val.GetComponent<TextMesh>();
		fpsShadow = ((Component)val.transform.Find("HUDValueShadow")).GetComponent<TextMesh>();
		satsuma = GameObject.Find("SATSUMA(557kg, 248)").transform;
		lastSatsumaPosition = satsuma.position;
		if ((Object)(object)satsuma.Find("Chassis/sub frame(xxxxx)") != (Object)null && (Object)(object)satsuma.Find("Chassis/sub frame(xxxxx)/CarMotorPivot/block(Clone)") != (Object)null)
		{
			block = satsuma.Find("Chassis/sub frame(xxxxx)/CarMotorPivot/block(Clone)");
			blockInitRot = block.localEulerAngles;
		}
		driverHeadPivot = satsuma.Find("DriverHeadPivot");
		driverHeadPivotRot = driverHeadPivot.localEulerAngles;
	}

	private void Update()
	{
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		if (!MopSettings.IsModActive)
		{
			return;
		}
		if (Input.GetKeyDown((KeyCode)275))
		{
			if ((int)(debugPage + 1) >= Enum.GetNames(typeof(DebugPage)).Length)
			{
				debugPage = DebugPage.MopInfo;
			}
			else
			{
				debugPage++;
			}
		}
		else if (Input.GetKeyDown((KeyCode)276))
		{
			if (debugPage <= DebugPage.MopInfo)
			{
				debugPage = (DebugPage)(Enum.GetNames(typeof(DebugPage)).Length - 1);
			}
			else
			{
				debugPage--;
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<- ").Append(debugPage).AppendLine(" ->");
		switch (debugPage)
		{
		case DebugPage.MopInfo:
		{
			long totalMemory = GC.GetTotalMemory(forceFullCollection: false);
			long value2 = CalculateAverageMemoryUsage(totalMemory);
			stringBuilder.Append("<color=yellow>Tick</color> ").Append(Hypervisor.Instance.Tick).AppendLine();
			stringBuilder.Append("<color=yellow>GC</color> ").Append(totalMemory).Append(" (")
				.Append(value2)
				.AppendLine(")");
			stringBuilder.Append("<color=yellow>Items</color> ").Append(ItemsManager.Instance.EnabledCount).Append(" / ")
				.Append(ItemsManager.Instance.Count)
				.AppendLine();
			stringBuilder.Append("<color=yellow>Vehicles</color> ").Append(VehicleManager.Instance.EnabledCount).Append(" / ")
				.Append(VehicleManager.Instance.Count)
				.AppendLine();
			stringBuilder.Append("<color=yellow>WorldObj</color> ").Append(WorldObjectManager.Instance.EnabledCount).Append(" / ")
				.Append(WorldObjectManager.Instance.Count)
				.AppendLine();
			stringBuilder.Append("<color=yellow>Places</color> ").Append(PlaceManager.Instance.EnabledCount).Append(" / ")
				.Append(PlaceManager.Instance.Count)
				.AppendLine();
			stringBuilder.Append("<color=yellow>Sectors</color> ").Append(SectorManager.Instance.EnabledCount).Append(" / ")
				.Append(SectorManager.Instance.Count)
				.AppendLine();
			break;
		}
		case DebugPage.SatsumaInfo:
		{
			Vector3 val = lastSatsumaPosition - satsuma.position;
			float value = (val).magnitude / Time.deltaTime;
			lastSatsumaPosition = satsuma.position;
			stringBuilder.Append("<color=yellow>Velocity</color> ").Append(value).AppendLine();
			if ((Object)(object)block != (Object)null)
			{
				stringBuilder.Append("<color=yellow>BlockRot</color> ").Append(Difference(blockInitRot, block.localEulerAngles)).AppendLine();
			}
			stringBuilder.Append("<color=yellow>InspectionArea</color> ").Append(Satsuma.Instance.IsSatsumaInInspectionArea).AppendLine();
			stringBuilder.Append("<color=yellow>ParcFerme</color> ").Append(Satsuma.Instance.IsSatsumaInParcFerme).AppendLine();
			stringBuilder.Append("<color=yellow>DriverHeadPivotRot</color> ").Append(Difference(driverHeadPivotRot, driverHeadPivot.localEulerAngles)).AppendLine();
			break;
		}
		case DebugPage.PlayerInfo:
			stringBuilder.Append("<color=yellow>PlayerPos</color> ").Append(Hypervisor.Instance.GetPlayer().position).AppendLine();
			stringBuilder.Append("<color=yellow>InSector</color> ").Append(Hypervisor.Instance.IsInSector()).AppendLine();
			stringBuilder.Append("<color=yellow>SectorDrawDistance</color> ").Append(SectorManager.Instance.IsPlayerInSector() ? SectorManager.Instance.GetCurrentSectorDrawDistance().ToString() : "-").AppendLine();
			break;
		}
		SetDebugGuiText(stringBuilder.ToString());
	}

	private long CalculateAverageMemoryUsage(long memoryUsage)
	{
		long num = memoryUsage - lastMemoryUsage;
		differenceAverage[differenceCounter] = num;
		differenceCounter++;
		if (differenceCounter >= differenceAverage.Length)
		{
			differenceCounter = 0;
		}
		long num2 = 0L;
		int num3 = 0;
		for (int i = 0; i < differenceAverage.Length; i++)
		{
			if (differenceAverage[i] > 0)
			{
				num2 += differenceAverage[i];
				num3++;
			}
		}
		return lastMemoryUsage = num2 / num3;
	}

	private void SetDebugGuiText(string text)
	{
		fps.text = text;
		fpsShadow.text = text.Replace("<color=yellow>", "").Replace("</color>", "");
	}

	private void OnDestroy()
	{
		TextMesh obj = fpsShadow;
		Object.Destroy((Object)(object)((obj != null) ? ((Component)obj).gameObject : null));
		TextMesh obj2 = fps;
		Object.Destroy((Object)(object)((obj2 != null) ? ((Component)obj2).gameObject : null));
	}

	private Vector3 Difference(Vector3 a, Vector3 b)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		float num = Mathf.Abs(a.x - b.x);
		float num2 = Mathf.Abs(a.y - b.y);
		float num3 = Mathf.Abs(a.z - b.z);
		return new Vector3(num, num2, num3);
	}
}
}
