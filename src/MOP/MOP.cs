using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using MOP.Common;
using MOP.Common.Enumerations;
using MOP.Helpers;
using MOP.Properties;
using MOP.Rules;
using MSCLoader;
using UnityEngine;
using MOP.FSM.Actions;
using Object = UnityEngine.Object;
using Resources = MOP.Properties.Resources;

namespace MOP
{
public class MOP : Mod
{
	public const string SubVersion = "";

	public const string Edition = "MSCLoader";

	private bool menuLoaded;

	private static string modConfigPath;

	private static string modVersion;

	internal static SettingsSliderInt ActiveDistance;

	internal static SettingsSliderInt FramerateLimiter;

	internal static SettingsSliderInt RulesAutoUpdateFrequency;

	internal static SettingsSliderInt ShadowDistance;

	internal static SettingsCheckBoxGroup ModePerformance;

	internal static SettingsCheckBoxGroup ModeBalanced;

	internal static SettingsCheckBoxGroup ModeQuality;

	internal static SettingsCheckBoxGroup ModeSafe;

	internal static SettingsCheckBox KeepRunningInBackground;

	internal static SettingsCheckBox LimitFramerate;

	internal static SettingsCheckBox DynamicDrawDistance;

	internal static SettingsCheckBox RulesAutoUpdate;

	internal static SettingsCheckBox VerifyRuleFiles;

	internal static SettingsCheckBox DeleteUnusedRules;

	internal static SettingsCheckBox DestroyEmptyBottles;

	internal static SettingsCheckBox DisableEmptyItems;

	internal static SettingsCheckBox AlwaysDisableSkidmarks;

	internal static SettingsCheckBox LowEndMode;

	internal static SettingsSliderInt LowEndDrawDistance;

	internal static SettingsSliderInt LowEndTargetFps;

	internal static SettingsCheckBox LowEndDisableClouds;

	internal static SettingsDropDownList GameResolution;

	private SettingsText modeWarningText;

	private const string WarningMode = "Some changes will be applied after the game restart.";

	private readonly string[] activeDistanceText = new string[5] { "Very Close (0.5x)", "Close (0.75x)", "Default (1x)", "Far (2x)", "Very Far (4x)" };

	private readonly string[] rulesAutoUpdateFrequencyText = new string[4] { "Every launch", "Daily", "Every 2 days", "Weekly" };

	private const string WelcomeMessage = "Welcome to Modern Optimization Plugin {0}!\nConsider supporting the project using PayPal, or NexusMods.\n\n<b>BACKUP YOUR SAVE FILES!</b>";

	private const string WelcomeMessageFestive = "Merry Christmas and Happy New Year {1}!\n\nWelcome to Modern Optimization Plugin{0}!\nConsider supporting the project using PayPal, or on NexusMods.";

	private const string FaqLink = "http://kfigura.nl/mop/wiki/#/faq";

	private const string DonateLink = "https://www.paypal.com/donate/?hosted_button_id=8VASR9RLLS76Y";

	private const string KofiLink = "https://ko-fi.com/athlon";

	private const string WikiLink = "http://kfigura.nl/mop/wiki/#/";

	private const string HomepageLink = "http://kfigura.nl/";

	private const string GitHubLink = "https://github.com/Athlon007/MOP";

	private const string NexusModsLink = "https://www.nexusmods.com/mysummercar/mods/146";

	private const string RuleFilesWikiLink = "http://kfigura.nl/mop/wiki/#/rulefiles";

	public override void ModSetup()
	{
		SetupFunction(Setup.ModSettings, ModSettings);
		SetupFunction(Setup.OnMenuLoad, MenuOnLoad);
		SetupFunction(Setup.ModSettingsLoaded, ModSettingsLoaded);
		SetupFunction(Setup.PostLoad, SecondPassOnLoad);
		SetupFunction(Setup.OnModEnabled, OnModEnabled);
	}

	public override string ID => "MOP";

	public override string Name => "MODERN OPTIMIZATION PLUGIN";

	public override string Author => "Athlon";

	public override string Version => "3.10.4";

	public override string Description => "The <color=yellow>ultimate</color> My Summer Car optimization project!";

	public override byte[] Icon => Resources.icon;

	public static string ModConfigPath => modConfigPath;

	public static string ModVersion => modVersion ?? "";

	public static string ModVersionShort => modVersion;

	private static GameObject MopLoadScreenPrefab { get; set; }

	public void ModSettings()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		List<string> list = new List<string>();
		int num = 0;
		int num2 = 0;
		Resolution[] resolutions = Screen.resolutions;
		for (int i = 0; i < resolutions.Length; i++)
		{
			Resolution val = resolutions[i];
			list.Add((val).width + "x" + (val).height);
			if ((val).width == Screen.width && (val).height == Screen.height)
			{
				num = num2;
			}
			num2++;
		}
		modVersion = ((Mod)this).Version;
		modConfigPath = ModLoader.GetModSettingsFolder((Mod)(object)this);
		Settings.AddButton("<color=red>I FOUND A BUG</color>", (Action)BugReporter.FileBugReport);
		Settings.AddButton("FAQ", (Action)delegate
		{
			ShowDialog("http://kfigura.nl/mop/wiki/#/faq");
		});
		Settings.AddButton("WIKI", (Action)delegate
		{
			ShowDialog("http://kfigura.nl/mop/wiki/#/");
		});
		Settings.AddButton("HOMEPAGE", (Action)delegate
		{
			ShowDialog("http://kfigura.nl/");
		});
		Settings.AddButton("GITHUB", (Action)delegate
		{
			ShowDialog("https://github.com/Athlon007/MOP");
		});
		Settings.AddButton("NEXUSMODS", (Action)delegate
		{
			ShowDialog("https://www.nexusmods.com/mysummercar/mods/146");
		});
		Settings.AddButton("DONATE", (Action)OnDonateButtonClick, (Color)new Color32((byte)37, (byte)59, (byte)128, byte.MaxValue), new Color(1f, 1f, 1f));
		Settings.AddHeader("DESPAWNING");
		ActiveDistance = Settings.AddSlider("activateDistanceNew", "ACTIVATE DISTANCE", 0, 4, 2, (Action)null, activeDistanceText);
		Settings.AddText("PERFORMANCE MODE");
		ModePerformance = Settings.AddCheckBoxGroup("modePerformance", "PERFORMANCE", false, "performanceMode", (Action)MopSettings.UpdatePerformanceMode);
		ModeBalanced = Settings.AddCheckBoxGroup("modeBalanced", "BALANCED", true, "performanceMode", (Action)MopSettings.UpdatePerformanceMode);
		ModeQuality = Settings.AddCheckBoxGroup("modeQuality", "QUALITY", false, "performanceMode", (Action)MopSettings.UpdatePerformanceMode);
		ModeSafe = Settings.AddCheckBoxGroup("modeSafe", "<color=red>SAFE</color>", false, "performanceMode", (Action)MopSettings.UpdatePerformanceMode);
		modeWarningText = Settings.AddText("");
		Settings.AddHeader("GRAPHICS");
		LimitFramerate = Settings.AddCheckBox("limitFramerate", "LIMIT FRAMERATE", false, (Action)MopSettings.UpdateFramerateLimiter);
		FramerateLimiter = Settings.AddSlider("framerateLimiterUpdated", "FRAMERATE LIMITER (FPS)", 20, 200, 60, (Action)MopSettings.UpdateFramerateLimiter, (string[])null);
		ShadowDistance = Settings.AddSlider("shadowDistance", "SHADOW DISTANCE (METERS, 200 DEFAULT)", 0, 2000, 200, (Action)MopSettings.UpdateShadows, (string[])null);
		KeepRunningInBackground = Settings.AddCheckBox("keepRunningInBackground", "RUN GAME IN BACKGROUND", true, (Action)MopSettings.ToggleBackgroundRunning);
		Settings.AddText("If unchecked, the game will be paused when the game's window looses focus.");
		DynamicDrawDistance = Settings.AddCheckBox("dynamicDrawDistance", "DYNAMIC DRAW DISTANCE", true, (Action)null);
		Settings.AddText("MOP will adjust the draw distance, according to the current situation\n(ex. lower it while inside of a building).");
		Settings.AddHeader("LOW-END PC MODE");
		LowEndMode = Settings.AddCheckBox("lowEndMode", "LOW-END PC MODE", false, (Action)MopSettings.UpdateLowEnd);
		Settings.AddText("For weak laptops (especially in WreckMP multiplayer). Disables shadows, clouds and skidmarks, lowers texture quality, draw distance and LOD, adds fog and caps FPS. Does NOT despawn items or vehicles, so multiplayer sync is not affected. Turn it off to restore the original graphics settings.");
		LowEndDrawDistance = Settings.AddSlider("lowEndDrawDistance", "LOW-END MAX DRAW DISTANCE (METERS)", 100, 2000, 350, (Action)MopSettings.UpdateLowEnd, (string[])null);
		LowEndTargetFps = Settings.AddSlider("lowEndTargetFps", "LOW-END TARGET FPS", 20, 60, 40, (Action)MopSettings.UpdateFramerateLimiter, (string[])null);
		LowEndDisableClouds = Settings.AddCheckBox("lowEndDisableClouds", "LOW-END: DISABLE CLOUDS", true, (Action)MopSettings.UpdateLowEnd);
		GameResolution = Settings.AddDropDownList("", "RESOLUTION", list.ToArray(), num, (Action)delegate
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			Resolution val2 = Screen.resolutions[GameResolution.GetSelectedItemIndex()];
			string text = (val2).width + "X" + (val2).height;
			int num3 = int.Parse(text.Split(new char[1] { 'X' })[0]);
			int num4 = int.Parse(text.Split(new char[1] { 'X' })[1]);
			Screen.SetResolution(num3, num4, Screen.fullScreen);
			ModConsole.Log("[MOP] Setting resolution to " + text);
		});
		Settings.AddHeader("RULES");
		Settings.AddButton("LEARN MORE", (Action)delegate
		{
			ShowDialog("http://kfigura.nl/mop/wiki/#/rulefiles");
		});
		RulesAutoUpdate = Settings.AddCheckBox("rulesAutoUpdate", "UPDATE RULES AUTOMATICALLY", true, (Action)WarningDisableAutoUpdate);
		RulesAutoUpdateFrequency = Settings.AddSlider("ruleAutoUpdateFrequendy", "AUTO-UPDATE FREQUENCY", 0, 3, 2, (Action)null, rulesAutoUpdateFrequencyText);
		VerifyRuleFiles = Settings.AddCheckBox("verifyRuleFiles", "VERIFY RULE FILES", true, (Action)null);
		DeleteUnusedRules = Settings.AddCheckBox("deleteUnusedRules", "AUTOMATICALLY DELETE UNUSED RULES", false, (Action)null);
		Settings.AddButton("DELETE UNUSED RULES", (Action)RulesManager.DeleteUnused);
		Settings.AddButton("FORCE UPDATE", (Action)ForceRuleFilesUpdate);
		Settings.AddHeader("OTHER");
		DestroyEmptyBottles = Settings.AddCheckBox("destroyEmptyBottles", "DESTROY EMPTY BOTTLES", false, (Action)null);
		Settings.AddText("Empty bottles, created by player drinking, won't spawn.");
		DisableEmptyItems = Settings.AddCheckBox("disableEmptyItems", "DISABLE EMPTY ITEMS", false, (Action)null);
		Settings.AddText("Items, which status changes to 'EMPTY', will be automatically disabled, in order to save on PC resources.");
		AlwaysDisableSkidmarks = Settings.AddCheckBox("alwaysDisableSkidmarks", "DISABLE SKIDMARKS", false, (Action)null);
		Settings.AddText("Skidmarks cause a massive memory leak, every time you brake/accelerate hard. Disabling them mitigates that problem.");
		Settings.AddHeader("LOGGING");
		Settings.AddText("If you want to file a bug report, use <color=red><b>I FOUND A BUG</b></color> button!");
		Settings.AddButton("OPEN LOGS FOLDER", (Action)ExceptionManager.OpenCurrentSessionLogFolder);
		Settings.AddButton("GENERATE MOD REPORT", (Action)ExceptionManager.GenerateReport);
		Settings.AddButton("DELETE ALL LOGS", (Action)ExceptionManager.DeleteAllLogs);
		Settings.AddHeader("SUPPORTERS");
		Settings.AddText("<color=yellow>" + GetSupporters() + "</color>\n\nDo you want to see your name here? Send a donate!");
		Settings.AddHeader("CHANGELOG");
		Settings.AddText(GetChangelog(useWelcomeScreenFormatting: false));
		Settings.AddHeader("INFO");
		Settings.AddText(GetFooter());
	}

	public void MenuOnLoad()
	{
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		menuLoaded = true;
		RemoveUnusedFiles();
		if (!((Mod)this).Version.Contains(MopSettings.Data.Version.ToString()))
		{
			MopSettings.Data.Version = ((Mod)this).Version;
			MopSettings.WriteData(MopSettings.Data);
			ModUI.ShowCustomMessage(string.Format((DateTime.Now.Month == 12 && DateTime.Now.Day >= 20) ? "Merry Christmas and Happy New Year {1}!\n\nWelcome to Modern Optimization Plugin{0}!\nConsider supporting the project using PayPal, or on NexusMods." : "Welcome to Modern Optimization Plugin {0}!\nConsider supporting the project using PayPal, or NexusMods.\n\n<b>BACKUP YOUR SAVE FILES!</b>", ((Mod)this).Version, DateTime.Now.Year + 1), "MOP", (MsgBoxBtn[])(object)new MsgBoxBtn[3]
			{
				ModUI.CreateMessageBoxBtn("OK", (Action)null, false),
				ModUI.CreateMessageBoxBtn("DONATE", (Action)OnWelcomeDonateClick, new Color32((byte)37, (byte)59, (byte)128, byte.MaxValue), (Color32)new Color(1f, 1f, 1f), false),
				ModUI.CreateMessageBoxBtn("CHANGELOG", (Action)delegate
				{
					ModUI.ShowMessage(GetChangelog(useWelcomeScreenFormatting: true), "MOP " + ModVersion.Replace("_", " ") + " - Changelog ");
				}, true)
			}, (MsgBoxBtn[])(object)new MsgBoxBtn[0]);
		}
		FsmManager.ResetAll();
		UnityEngine.Resources.UnloadUnusedAssets();
		GC.Collect();
		new GameObject("MOP_BugReporter").AddComponent<BugReporter>();
		MopSettings.Restarts++;
		if (MopSettings.Restarts > 5 && !MopSettings.RestartWarningShown)
		{
			MopSettings.RestartWarningShown = true;
			ModUI.ShowMessage($"The game has been reloaded over {5} times, which may cause issues with the game's physics.", "MOP");
		}
		if (MopSettings.GameFixStatus == GameFixStatus.DoFix)
		{
			MopSettings.GameFixStatus = GameFixStatus.Restarted;
			BugReporter.Instance.RestartGame();
			return;
		}
		MopSettings.GameFixStatus = GameFixStatus.None;
		modeWarningText.SetValue("");
		if (!string.IsNullOrEmpty(""))
		{
			ModConsole.Log("<size=60><color=magenta>\n\nWARNING!\nYOU ARE USING A PRE-RELEASE VERSION OF MOP!\n\n</color></size>");
		}
		LoadAssetBundle();
	}

	public void ModSettingsLoaded()
	{
		if (modConfigPath == null)
		{
			modConfigPath = ModLoader.GetModSettingsFolder((Mod)(object)this);
		}
		MopSettings.UpdateFramerateLimiter();
		MopSettings.UpdatePerformanceMode();
		MopSettings.UpdateShadows();
		MopSettings.UpdateLowEnd();
		MopSettings.UpdateMiscSettings();
		new RulesManager();
		ConsoleCommand.Add((ConsoleCommand)(object)new ConsoleCommands());
		if (CompatibilityManager.IsConfilctingModPresent(out var conflictingModName))
		{
			ModUI.ShowMessage("MOP does not work with <color=yellow>" + conflictingModName + "</color>. Please disable that mod first.", "MOP");
		}
		SaveManager.VerifySave();
		ModConsole.Log("<color=green>MOP " + ModVersion + " initialized!</color>");
	}

	public void SecondPassOnLoad()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		MopSettings.UpdateFramerateLimiter();
		MopSettings.UpdatePerformanceMode();
		MopSettings.UpdateShadows();
		MopSettings.UpdateLowEnd();
		MopSettings.UpdateMiscSettings();
		if (CompatibilityManager.IsConfilctingModPresent(out var conflictingModName))
		{
			ModConsole.LogError("MOP could not be loaded, because the following mod is present: <color=yellow>" + conflictingModName + "</color>");
			return;
		}
		GameObject val = new GameObject("MOP");
		CompatibilityManager.Initialize();
		val.AddComponent<Hypervisor>();
		SaveManager.AddSaveFlag();
		modeWarningText.SetValue("Some changes will be applied after the game restart.");
	}

	private static void ForceRuleFilesUpdate()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if ((int)ModLoader.CurrentScene != 0)
		{
			ModUI.ShowMessage("You can only force update while in the main menu.");
		}
		else
		{
			new RulesManager(overrideUpdateCheck: true);
		}
	}

	private string GetChangelog(bool useWelcomeScreenFormatting)
	{
		if (string.IsNullOrEmpty(Resources.changelog))
		{
			return "Dog ate my changelog :(";
		}
		StringBuilder stringBuilder = new StringBuilder();
		string[] array = Resources.changelog.Split(new char[1] { '\n' });
		bool flag = false;
		for (int i = 0; i < array.Length; i++)
		{
			if (flag)
			{
				flag = false;
				continue;
			}
			string text = array[i];
			if (text.StartsWith("###"))
			{
				text = text.Replace("###", "");
				if (useWelcomeScreenFormatting)
				{
					text = "<color=yellow>" + text + "</color>";
					flag = true;
				}
				else
				{
					text = "<color=yellow><size=24>" + text + "</size></color>";
				}
			}
			if (text.StartsWith("-"))
			{
				text = text.Substring(1);
				text = "• " + text;
			}
			if (text.StartsWith("  -"))
			{
				text = text.Substring(3);
				text = "    • " + text;
			}
			text = text.Replace("(Beta)", "<color=orange>Beta: </color>").Replace("(My Summer Car Bug)", "<color=green>My Summer Car Bug: </color>").Replace("(My Summer Car)", "<color=green>My Summer Car: </color>")
				.Replace("Rule Files API:", "<color=cyan>Rule Files API:</color>")
				.Replace("(MSCLoader)", "<color=yellow>MSCLoader:</color>")
				.Replace("(Mod Loader Pro)", "<color=yellow>Mod Loader Pro:</color>");
			stringBuilder.AppendLine(text);
			if (i >= 20 && useWelcomeScreenFormatting)
			{
				stringBuilder.Append("..and more.");
				break;
			}
		}
		return stringBuilder.ToString();
	}

	public static void ShowDialog(string url)
	{
		if (Input.GetKey((KeyCode)308))
		{
			Process.Start(url);
			return;
		}
		ModUI.ShowYesNoMessage("This will open the following link:\n<color=yellow>" + url + "</color>\n\nAre you sure you want to continue?", "MOP", (Action)delegate
		{
			Process.Start(url);
		});
	}

	private void RemoveUnusedFiles()
	{
		RemoveIfExists(Path.Combine(ModConfigPath, "LastModList.mop"));
		RemoveIfExists(Path.Combine(ModConfigPath, "LastUpdate.mop"));
		RemoveIfExists(Path.Combine(ModConfigPath, "RulesInfo.json"));
	}

	private void RemoveIfExists(string filename)
	{
		if (File.Exists(filename))
		{
			File.Delete(filename);
		}
	}

	private string GetFooter()
	{
		return "<color=yellow>MOP</color> " + ModVersion.Replace("_", " ") + "\n<color=yellow>MSCLoader</color> " + ModLoader.MSCLoader_Ver + "\n" + ExceptionManager.GetSystemInfo() + "\n" + $"\nCopyright © Konrad Figura 2019-{DateTime.Now.Year}";
	}

	private void WarningDisableAutoUpdate()
	{
		if (!RulesAutoUpdate.GetValue())
		{
			ModUI.ShowMessage("<color=yellow>Warning!</color>\n\nDisabling rule files auto update means newly installed mods might not work, or MOP might break.", "MOP");
		}
	}

	public void OnModEnabled()
	{
		if (!menuLoaded)
		{
			MenuOnLoad();
			ModSettingsLoaded();
		}
	}

	public static GameObject LoadAssetBundle()
	{
		if ((Object)(object)MopLoadScreenPrefab == (Object)null)
		{
			AssetBundle obj = LoadAssets.LoadBundle(Resources.mop);
			MopLoadScreenPrefab = obj.LoadAsset<GameObject>("MOP_Canvas.prefab");
			obj.Unload(false);
		}
		return MopLoadScreenPrefab;
	}

	private string GetSupporters()
	{
		return Resources.donates;
	}

	private void OnWelcomeDonateClick()
	{
		OnDonateButtonClick();
	}

	private void OnDonateButtonClick()
	{
		ModUI.ShowCustomMessage("Choose your donation method:", "DONATE", (MsgBoxBtn[])(object)new MsgBoxBtn[2]
		{
			ModUI.CreateMessageBoxBtn("PAYPAL", (Action)delegate
			{
				Process.Start("https://www.paypal.com/donate/?hosted_button_id=8VASR9RLLS76Y");
			}, false),
			ModUI.CreateMessageBoxBtn("KO-FI", (Action)delegate
			{
				Process.Start("https://ko-fi.com/athlon");
			}, false)
		}, (MsgBoxBtn[])(object)new MsgBoxBtn[1] { ModUI.CreateMessageBoxBtn("CANCEL", (Action)null, false) });
	}
}
}
