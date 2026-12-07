using System;
using System.Collections.Generic;
using System.IO;
using MOP.Common.Enumerations;
using MSCLoader;
using Newtonsoft.Json;
using UnityEngine;

namespace MOP.Common
{
internal static class MopSettings
{
	public static PerformanceMode Mode;

	public const int UnityCarActiveDistance = 5;

	public static bool GenerateToggledItemsListDebug;

	public static bool LoadedOnce;

	public static GameFixStatus GameFixStatus;

	public static bool ForceLoadRestart;

	internal static int Restarts = 0;

	internal const int MaxRestarts = 5;

	internal static bool RestartWarningShown = false;

	private static float shadowDistanceOriginalValue;

	private static int vsyncCount = -1;

	private static MopData loadedData;

	public static bool IsModActive { get; set; }

	public static string DataFile => Path.Combine(MOP.ModConfigPath, "MopData.json");

	public static float ActiveDistanceMultiplicationValue
	{
		get
		{
			switch (MOP.ActiveDistance.GetValue())
			{
				case 0: return 0.5f;
				case 1: return 0.75f;
				case 3: return 2f;
				case 4: return 4f;
				default: return 1f;
			}
		}
	}

	public static MopData Data
	{
		get
		{
			if (loadedData == null)
			{
				loadedData = ReadData();
			}
			return loadedData;
		}
	}

	internal static void UpdatePerformanceMode()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if ((int)ModLoader.CurrentScene != 0 && ((Mode == PerformanceMode.Safe && !MOP.ModeSafe.GetValue()) || (Mode != PerformanceMode.Safe && MOP.ModeSafe.GetValue())))
		{
			ModUI.ShowMessage("Safe Mode will be " + (MOP.ModeSafe.GetValue() ? "enabled" : "disabled") + " after you quit to the Main Menu.", "MOP");
			return;
		}
		PerformanceMode mode = PerformanceMode.Balanced;
		if (MOP.ModePerformance.GetValue())
		{
			mode = PerformanceMode.Performance;
		}
		else if (MOP.ModeQuality.GetValue())
		{
			mode = PerformanceMode.Quality;
		}
		else if (MOP.ModeSafe.GetValue())
		{
			mode = PerformanceMode.Safe;
		}
		Mode = mode;
	}

	internal static void UpdateFramerateLimiter()
	{
		Application.targetFrameRate = (MOP.LimitFramerate.GetValue() ? MOP.FramerateLimiter.GetValue() : (-1));
	}

	internal static void UpdateShadows()
	{
		if (shadowDistanceOriginalValue == 0f)
		{
			shadowDistanceOriginalValue = QualitySettings.shadowDistance;
		}
		float shadowDistance = MOP.ShadowDistance.GetValue();
		if (LowEnd)
		{
			shadowDistance = Math.Min(shadowDistance, LowEndShadowDistance);
		}
		QualitySettings.shadowDistance = shadowDistance;
	}

	// ---- Low-End PC mode ----
	// Only changes graphics/render settings. Never touches items, vehicles or physics, so WreckMP sync stays intact.
	public const float LowEndShadowDistance = 30f;

	private static bool lowEndApplied;

	private static float originalLodBias;

	private static int originalPixelLightCount;

	private static AnisotropicFiltering originalAniso;

	private static int originalShadowCascades;

	private static bool originalSoftVegetation;

	public static bool LowEnd => MOP.LowEndMode != null && MOP.LowEndMode.GetValue();

	public static float LowEndMaxDrawDistance => (MOP.LowEndDrawDistance != null) ? (float)MOP.LowEndDrawDistance.GetValue() : 600f;

	public static void SetLowEnd(bool enabled)
	{
		if (MOP.LowEndMode != null)
		{
			MOP.LowEndMode.SetValue(enabled);
		}
		UpdateLowEnd();
	}

	internal static void UpdateLowEnd()
	{
		try
		{
			bool want = LowEnd;
			if (want && !lowEndApplied)
			{
				originalLodBias = QualitySettings.lodBias;
				originalPixelLightCount = QualitySettings.pixelLightCount;
				originalAniso = QualitySettings.anisotropicFiltering;
				originalShadowCascades = QualitySettings.shadowCascades;
				originalSoftVegetation = QualitySettings.softVegetation;
				lowEndApplied = true;
			}
			if (want)
			{
				QualitySettings.lodBias = Math.Min(originalLodBias, 0.5f);
				QualitySettings.pixelLightCount = Math.Min(originalPixelLightCount, 1);
				QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;
				QualitySettings.shadowCascades = 0;
				QualitySettings.softVegetation = false;
				UpdateShadows();
				ModConsole.Log("[MOP] Low-End PC mode: ON");
			}
			else if (lowEndApplied)
			{
				QualitySettings.lodBias = originalLodBias;
				QualitySettings.pixelLightCount = originalPixelLightCount;
				QualitySettings.anisotropicFiltering = originalAniso;
				QualitySettings.shadowCascades = originalShadowCascades;
				QualitySettings.softVegetation = originalSoftVegetation;
				lowEndApplied = false;
				UpdateShadows();
				ModConsole.Log("[MOP] Low-End PC mode: OFF (graphics settings restored)");
			}
		}
		catch (Exception ex)
		{
			ExceptionManager.New(ex, isCritical: false, "LOW_END_MODE_ERROR");
		}
	}

	public static void UpdateMiscSettings()
	{
		ToggleBackgroundRunning();
		if (vsyncCount == -1)
		{
			vsyncCount = QualitySettings.vSyncCount;
		}
		else
		{
			QualitySettings.vSyncCount = vsyncCount;
		}
	}

	public static int GetRuleFilesUpdateDaysFrequency()
	{
		switch (MOP.RulesAutoUpdateFrequency.GetValue())
		{
			case 0: return 0;
			case 1: return 1;
			case 2: return 2;
			default: return 7;
		}
	}

	public static void EnableSafeMode()
	{
		Mode = PerformanceMode.Safe;
	}

	internal static void ToggleBackgroundRunning()
	{
		Application.runInBackground = MOP.KeepRunningInBackground.GetValue();
	}

	private static JsonSerializerSettings GetNewSettings()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		return new JsonSerializerSettings
		{
			DateTimeZoneHandling = (DateTimeZoneHandling)1
		};
	}

	public static void WriteData(MopData data)
	{
		string value = JsonConvert.SerializeObject((object)data, GetNewSettings());
		StreamWriter streamWriter = new StreamWriter(DataFile);
		streamWriter.Write(value);
		streamWriter.Close();
	}

	private static MopData ReadData()
	{
		if (!File.Exists(DataFile))
		{
			return new MopData
			{
				LastModList = new List<string>()
			};
		}
		StreamReader streamReader = new StreamReader(DataFile);
		string text = streamReader.ReadToEnd();
		streamReader.Close();
		return JsonConvert.DeserializeObject<MopData>(text, GetNewSettings());
	}
}
}
