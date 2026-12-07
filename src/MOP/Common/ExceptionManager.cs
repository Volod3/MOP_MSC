using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using MOP.Managers;
using MOP.Rules;
using MOP.Rules.Types;
using MSCLoader;
using UnityEngine;
using MOP.FSM.Actions;
using Object = UnityEngine.Object;

namespace MOP.Common
{
internal class ExceptionManager
{
	private static readonly List<string> erorrsContainer = new List<string>();

	private static string currentLogFile;

	public static DateTime SessionTimeStart { get; set; }

	public static void New(Exception ex, bool isCritical, string message)
	{
		if (erorrsContainer.Contains(message))
		{
			return;
		}
		bool flag = false;
		if (string.IsNullOrEmpty(currentLogFile))
		{
			string text = string.Format("{0}_{1:yyyy-MM-dd-HH-mm}", "MOP_Crash", DateTime.Now);
			if (File.Exists(Paths.LogFolder + "/" + text + ".txt"))
			{
				int i;
				for (i = 0; File.Exists($"{Paths.LogFolder}/{text}_{i}.txt"); i++)
				{
				}
				text += $"_{i}";
			}
			flag = true;
			currentLogFile = text + ".txt";
		}
		string text2 = Path.Combine(Paths.LogFolder, currentLogFile).Replace("\\", "/");
		string text3 = $"({DateTime.Now:HH:mm:ss.fff})\n  Code: {message}\n  Type: {ex.GetType().Name}\n  Message: {ex.Message}{ex.StackTrace}\n  Target Site: {ex.TargetSite}";
		if (flag)
		{
			text3 = "MOP " + MOP.ModVersion + "\n" + text3;
		}
		using (StreamWriter streamWriter = new StreamWriter(text2, append: true))
		{
			streamWriter.Write(text3 + "\n\n");
		}
		string text4 = "[MOP] An error has occured. The log file has been saved into:\n\n" + text2 + "\nMessage: " + message + "\n\nPlease go into MOP Settings, and click \"<b>I FOUND A BUG</b>\" button, in order to generate the bug report. Then please follow the provided instructions.\n";
		if (isCritical || erorrsContainer.Contains(message))
		{
			ModConsole.LogError(text4);
		}
		else
		{
			ModConsole.LogWarning(text4 + "\n<b>You can continue playing.</b>");
		}
	}

	public static void OpenCurrentSessionLogFolder()
	{
		if (Paths.LogDirectoryExists)
		{
			Process.Start(Paths.LogFolder);
		}
		else
		{
			ModUI.ShowMessage("Logs folder doesn't exist.", "MOP");
		}
	}

	public static void OpenOutputLog()
	{
		if (File.Exists(Paths.OutputLogPath))
		{
			Process.Start(Paths.OutputLogPath);
		}
		else
		{
			ModUI.ShowMessage("File \"output_log.txt\" doesn't exist.", "MOP");
		}
	}

	public static void GenerateReport()
	{
		string gameInfo = GetGameInfo();
		int i;
		for (i = 0; File.Exists(string.Format("{0}/{1}_{2}.txt", Paths.LogFolder, "MOP_Report", i)); i++)
		{
		}
		string text = string.Format("{0}/{1}_{2}.txt", Paths.LogFolder, "MOP_Report", i);
		using (StreamWriter streamWriter = new StreamWriter(text))
		{
			streamWriter.Write(gameInfo);
		}
		ModConsole.Log("[MOP] Mod report has been successfully generated.");
		Process.Start(text);
	}

	internal static string GetGameInfo()
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Invalid comparison between Unknown and I4
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Invalid comparison between Unknown and I4
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Modern Optimization Plugin");
		stringBuilder.Append("Version: ").AppendLine(MOP.ModVersion);
		stringBuilder.Append("MSC Mod Loader Version: ").AppendLine(ModLoader.MSCLoader_Ver);
		stringBuilder.Append("Date and Time: ").AppendLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
		stringBuilder.AppendLine(GetSystemInfo());
		stringBuilder.Append("Game restarts: ").Append(MopSettings.Restarts).AppendLine();
		stringBuilder.Append("Game resolution: ").Append(Screen.width).Append("x")
			.Append(Screen.height)
			.AppendLine();
		StringBuilder stringBuilder2 = stringBuilder.Append("Screen resolution: ");
		Resolution currentResolution = Screen.currentResolution;
		StringBuilder stringBuilder3 = stringBuilder2.Append((currentResolution).width).Append("x");
		currentResolution = Screen.currentResolution;
		stringBuilder3.Append((currentResolution).height).AppendLine();
		if ((int)ModLoader.CurrentScene == 1)
		{
			TimeSpan timeSpan = DateTime.Now.Subtract(SessionTimeStart);
			stringBuilder.Append("Session time: ").Append(timeSpan.Hours).Append(" Hours ")
				.Append(timeSpan.Minutes)
				.Append(" Minutes ")
				.Append(timeSpan.Seconds)
				.AppendLine(" Seconds");
		}
		stringBuilder.Append("CPU: ").Append(SystemInfo.processorType).Append(" (")
			.Append(SystemInfo.processorCount)
			.AppendLine(" cores)");
		stringBuilder.Append("RAM: ").Append(SystemInfo.systemMemorySize).AppendLine(" MB");
		stringBuilder.Append("GPU: ").Append(SystemInfo.graphicsDeviceName).Append(" (")
			.Append(SystemInfo.graphicsMemorySize)
			.AppendLine(" MB VRAM)");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("=== MOP SETTINGS ===");
		stringBuilder.AppendLine();
		stringBuilder.Append("ActiveDistance: ").Append(MOP.ActiveDistance.GetValue()).AppendLine();
		stringBuilder.Append("ActiveDistanceMultiplier: ").Append(MopSettings.ActiveDistanceMultiplicationValue).AppendLine();
		stringBuilder.Append("PerformanceMode: ").Append(MopSettings.Mode).AppendLine();
		stringBuilder.Append("LimitFramerate: ").Append(MOP.LimitFramerate.GetValue()).AppendLine();
		stringBuilder.Append("FramerateLimiter: ").Append(MOP.FramerateLimiter.GetValue()).AppendLine();
		stringBuilder.Append("ShadowDistance: ").Append(MOP.ShadowDistance.GetValue()).AppendLine();
		stringBuilder.Append("RunInBackground: ").Append(MOP.KeepRunningInBackground.GetValue()).AppendLine();
		stringBuilder.Append("DynamicDrawDistance: ").Append(MOP.DynamicDrawDistance.GetValue()).AppendLine();
		stringBuilder.Append("RulesAutoUpdate: ").Append(MOP.RulesAutoUpdate.GetValue()).AppendLine();
		stringBuilder.Append("VerifyRules: ").Append(MOP.VerifyRuleFiles.GetValue()).AppendLine();
		stringBuilder.Append("RulesAutoUpdateFrequency: ").Append(MopSettings.GetRuleFilesUpdateDaysFrequency()).AppendLine();
		stringBuilder.Append("RuledDeleteAutomatically: ").Append(MOP.DeleteUnusedRules.GetValue()).AppendLine();
		stringBuilder.Append("DestroyEmptyBottles: ").Append(MOP.DestroyEmptyBottles.GetValue()).AppendLine();
		stringBuilder.Append("DisableEmptyItems: ").Append(MOP.DisableEmptyItems.GetValue()).AppendLine();
		stringBuilder.Append("LowEndMode: ").Append(MopSettings.LowEnd).AppendLine();
		stringBuilder.Append("NoSkidmarks: ").Append(MOP.AlwaysDisableSkidmarks.GetValue()).AppendLine();
		stringBuilder.Append("ToggleVehiclePhysicsOnly: ").Append(RulesManager.Instance.SpecialRules.ToggleAllVehiclesPhysicsOnly).AppendLine();
		stringBuilder.Append("IgnoreModVehicles: ").Append(RulesManager.Instance.SpecialRules.IgnoreModVehicles).AppendLine();
		stringBuilder.Append("CustomRuleFile: ").Append(File.Exists(Path.Combine(MOP.ModConfigPath, "Custom.txt"))).AppendLine();
		if ((int)ModLoader.CurrentScene == 1)
		{
			stringBuilder.AppendLine();
			stringBuilder.AppendLine("=== GAME DATA ===");
			stringBuilder.AppendLine();
			stringBuilder.AppendLine(GetGameData("PlayerPosition"));
			stringBuilder.AppendLine(GetGameData("PlayerHasHayosikoKey"));
			stringBuilder.AppendLine(GetGameData("IsPlayerInCar"));
			stringBuilder.AppendLine(GetGameData("IsPlayerInSatsuma"));
			stringBuilder.AppendLine(GetGameData("DrawDistance"));
			stringBuilder.AppendLine(GetGameData("CanTriggerStatus"));
			stringBuilder.AppendLine(GetGameData("IsTrailerAttached"));
		}
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("=== MESSAGES ===");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine(string.Join("\n", ModConsole.GetMessages().ToArray()));
		stringBuilder.AppendLine();
		stringBuilder.Append("=== MODS (").Append(ModLoader.LoadedMods.Count - 1).AppendLine(") ===");
		stringBuilder.AppendLine();
		foreach (Mod loadedMod in ModLoader.LoadedMods)
		{
			if (!loadedMod.ID.Equals("MOP"))
			{
				stringBuilder.AppendLine(loadedMod.Name);
				stringBuilder.Append("  ID: ").AppendLine(loadedMod.ID);
				stringBuilder.Append("  Version: ").AppendLine(loadedMod.Version);
				stringBuilder.Append("  Author: ").AppendLine(loadedMod.Author);
				stringBuilder.AppendLine();
			}
		}
		if (ModLoader.LoadedMods.Count <= 3)
		{
			stringBuilder.AppendLine("No other mods found");
		}
		stringBuilder.AppendLine().AppendLine("=== RULE FILES ===").AppendLine();
		string[] value = RulesManager.Instance.Rules.Select((Rule f) => f.Filename).Distinct().ToArray();
		stringBuilder.AppendLine(string.Join("\n", value));
		if (RulesManager.Instance.Rules.Count == 0)
		{
			stringBuilder.AppendLine("No rule files loaded!");
		}
		if (File.Exists(MOP.ModConfigPath + "/Custom.txt"))
		{
			stringBuilder.AppendLine();
			stringBuilder.AppendLine("=== CUSTOM.TXT CONTENT ===");
			stringBuilder.AppendLine();
			stringBuilder.Append(File.ReadAllText(Path.Combine(MOP.ModConfigPath, "Custom.txt")));
		}
		return stringBuilder.ToString();
	}

	private static string GetGameData(string name)
	{
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		string text = name + ": ";
		try
		{
			switch (name)
			{
			default:
				text += "null";
				break;
			case "PlayerPosition":
			{
				string text2 = text;
				Vector3 position = GameObject.Find("PLAYER").transform.position;
				text = text2 + position.ToString();
				break;
			}
			case "PlayerHasHayosikoKey":
				text += FsmManager.PlayerHasHayosikoKey();
				break;
			case "IsPlayerInCar":
				text += FsmManager.IsPlayerInCar();
				break;
			case "IsPlayerInSatsuma":
				text += FsmManager.IsPlayerInSatsuma();
				break;
			case "DrawDistance":
				text += FsmManager.GetDrawDistance();
				break;
			case "CanTriggerStatus":
				text += ((ItemsManager.Instance == null) ? "manager_null" : (((Object)(object)ItemsManager.Instance.GetCanTrigger() == (Object)null) ? "null" : ("Found (" + ItemsManager.Instance.GetCanTrigger().Path() + ")")));
				break;
			case "IsTrailerAttached":
				text += FsmManager.IsTrailerAttached();
				break;
			}
		}
		catch
		{
			text += "error";
		}
		return text;
	}

	public static string GetSystemInfo()
	{
		string windowsName = GetWindowsName(SystemInfo.operatingSystem);
		if (File.Exists("Z:/var/log/syslog"))
		{
			return GetLinuxName() + " [Wine, " + windowsName + "]";
		}
		return windowsName;
	}

	private static string GetWindowsName(string fullOS)
	{
		int num = int.Parse(fullOS.Split(new char[1] { '(' })[1].Split(new char[1] { ')' })[0].Split(new char[1] { '.' })[2]);
		if (num > 9600)
		{
			string text = ((num >= 22000) ? $"Windows 11 (10.0.{num})" : $"Windows 10 (10.0.{num})");
			if (Directory.Exists("C:\\Program Files (Arm)"))
			{
				return text + " ARM";
			}
			return text + (SystemInfo.operatingSystem.Contains("64bit") ? " 64bit" : " 32bit");
		}
		return fullOS;
	}

	private static string GetLinuxName()
	{
		string path = "Z:/etc/os-release";
		string result = "Linux";
		if (File.Exists(path))
		{
			StreamReader streamReader = new StreamReader(path);
			while (!streamReader.EndOfStream)
			{
				string text = streamReader.ReadLine();
				if (text.Contains("PRETTY_NAME"))
				{
					text = text.Replace("PRETTY_NAME=", "");
					text = text.Replace("\"", "");
					result = text;
					break;
				}
			}
			streamReader.Close();
		}
		else if (Directory.Exists("Z:/Applications"))
		{
			result = "macOS";
		}
		return result;
	}

	public static void DeleteAllLogs()
	{
		string[] files = Directory.GetFiles(Paths.LogFolder, "*.txt");
		if (files.Length == 0)
		{
			ModUI.ShowMessage("No logs exist.", "MOP");
			return;
		}
		ModUI.ShowYesNoMessage(string.Format("Are you sure you want to delete <color=yellow>{0}</color> log{1}?", files.Length, (files.Length > 1) ? "s" : ""), "MOP", (Action)delegate
		{
			DeleteLogFiles(files);
		});
	}

	private static void DeleteLogFiles(string[] files)
	{
		for (int i = 0; i < files.Length; i++)
		{
			File.Delete(files[i]);
		}
	}
}
}
