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
		if (LowEnd && !MOP.LimitFramerate.GetValue())
		{
			Application.targetFrameRate = LowEndTargetFps;
			return;
		}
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
			shadowDistance = 0f;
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

	public static float LowEndMaxDrawDistance => (MOP.LowEndDrawDistance != null) ? (float)MOP.LowEndDrawDistance.GetValue() : 350f;

	public static void SetLowEnd(bool enabled)
	{
		if (MOP.LowEndMode != null)
		{
			MOP.LowEndMode.SetValue(enabled);
		}
		UpdateLowEnd();
	}

	public static int LowEndTargetFps => (MOP.LowEndTargetFps != null) ? MOP.LowEndTargetFps.GetValue() : 40;

	public static bool LowEndDisableClouds => MOP.LowEndDisableClouds == null || MOP.LowEndDisableClouds.GetValue();

	private static int originalMasterTextureLimit;
	private static int originalAntiAliasing;
	private static ShadowQuality originalShadows;
	private static BlendWeights originalBlendWeights;
	private static int originalMaxLod;
	private static int originalParticleBudget;
	private static bool originalFog;
	private static float originalFogStart;
	private static float originalFogEnd;
	private static FogMode originalFogMode;

	private static readonly List<GameObject> disabledClouds = new List<GameObject>();
	private static readonly List<Light> shadowLights = new List<Light>();
	private static readonly List<LightShadows> shadowLightsOriginal = new List<LightShadows>();
	private static int tickCounter;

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
				originalMasterTextureLimit = QualitySettings.masterTextureLimit;
				originalAntiAliasing = QualitySettings.antiAliasing;
				originalShadows = QualitySettings.shadows;
				originalBlendWeights = QualitySettings.blendWeights;
				originalMaxLod = QualitySettings.maximumLODLevel;
				originalParticleBudget = QualitySettings.particleRaycastBudget;
				originalFog = RenderSettings.fog;
				originalFogMode = RenderSettings.fogMode;
				originalFogStart = RenderSettings.fogStartDistance;
				originalFogEnd = RenderSettings.fogEndDistance;
				lowEndApplied = true;
			}
			if (want)
			{
				QualitySettings.lodBias = Math.Min(originalLodBias, 0.3f);
				QualitySettings.maximumLODLevel = Math.Max(originalMaxLod, 1);
				QualitySettings.pixelLightCount = 0;
				QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;
				QualitySettings.shadowCascades = 0;
				QualitySettings.shadows = ShadowQuality.Disable;
				QualitySettings.softVegetation = false;
				QualitySettings.antiAliasing = 0;
				QualitySettings.masterTextureLimit = 1;
				QualitySettings.blendWeights = BlendWeights.OneBone;
				QualitySettings.particleRaycastBudget = 0;
				QualitySettings.vSyncCount = 0;
				UpdateShadows();
				UpdateFramerateLimiter();
				ApplyLowEndScene(true);
				ModConsole.Log("[MOP] Low-End PC mode: ON (target " + LowEndTargetFps + " FPS)");
			}
			else if (lowEndApplied)
			{
				QualitySettings.lodBias = originalLodBias;
				QualitySettings.pixelLightCount = originalPixelLightCount;
				QualitySettings.anisotropicFiltering = originalAniso;
				QualitySettings.shadowCascades = originalShadowCascades;
				QualitySettings.shadows = originalShadows;
				QualitySettings.softVegetation = originalSoftVegetation;
				QualitySettings.antiAliasing = originalAntiAliasing;
				QualitySettings.masterTextureLimit = originalMasterTextureLimit;
				QualitySettings.blendWeights = originalBlendWeights;
				QualitySettings.maximumLODLevel = originalMaxLod;
				QualitySettings.particleRaycastBudget = originalParticleBudget;
				RestoreLowEndScene();
				lowEndApplied = false;
				UpdateShadows();
				UpdateFramerateLimiter();
				UpdateMiscSettings();
				ModConsole.Log("[MOP] Low-End PC mode: OFF (graphics settings restored)");
			}
		}
		catch (Exception ex)
		{
			ExceptionManager.New(ex, isCritical: false, "LOW_END_MODE_ERROR");
		}
	}

	// Called from DynamicDrawDistance every 0.5s while Low-End is on. Heavy scene scan runs only every ~10s.
	internal static void LowEndTick()
	{
		if (!LowEnd || !lowEndApplied)
		{
			return;
		}
		tickCounter++;
		if (tickCounter % 20 == 1)
		{
			ApplyLowEndScene(false);
		}
	}

	private static void ApplyLowEndScene(bool log)
	{
		// Fog hides the shortened draw distance
		float far = Math.Max(100f, LowEndMaxDrawDistance);
		RenderSettings.fog = true;
		RenderSettings.fogMode = FogMode.Linear;
		RenderSettings.fogStartDistance = far * 0.6f;
		RenderSettings.fogEndDistance = far * 0.95f;

		Camera[] cameras = Camera.allCameras;
		for (int i = 0; i < cameras.Length; i++)
		{
			cameras[i].hdr = false;
			cameras[i].useOcclusionCulling = true;
		}

		// Disable real-time shadows on every light
		Light[] lights = UnityEngine.Object.FindObjectsOfType<Light>();
		for (int j = 0; j < lights.Length; j++)
		{
			Light l = lights[j];
			if (l != null && l.shadows != LightShadows.None)
			{
				shadowLights.Add(l);
				shadowLightsOriginal.Add(l.shadows);
				l.shadows = LightShadows.None;
			}
		}

		// Clouds
		if (LowEndDisableClouds)
		{
			Transform[] all = UnityEngine.Object.FindObjectsOfType<Transform>();
			for (int k = 0; k < all.Length; k++)
			{
				if (all[k] == null)
				{
					continue;
				}
				GameObject go = all[k].gameObject;
				if (go.name.IndexOf("cloud", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					go.SetActive(false);
					disabledClouds.Add(go);
					ModConsole.Log("[MOP][LowEnd] disabled cloud object: " + go.name);
				}
			}
		}
	}

	private static void RestoreLowEndScene()
	{
		RenderSettings.fog = originalFog;
		RenderSettings.fogMode = originalFogMode;
		RenderSettings.fogStartDistance = originalFogStart;
		RenderSettings.fogEndDistance = originalFogEnd;
		for (int i = 0; i < shadowLights.Count; i++)
		{
			if (shadowLights[i] != null)
			{
				shadowLights[i].shadows = shadowLightsOriginal[i];
			}
		}
		shadowLights.Clear();
		shadowLightsOriginal.Clear();
		for (int j = 0; j < disabledClouds.Count; j++)
		{
			if (disabledClouds[j] != null)
			{
				disabledClouds[j].SetActive(true);
			}
		}
		disabledClouds.Clear();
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
			QualitySettings.vSyncCount = LowEnd ? 0 : vsyncCount;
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
