using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using MOP.Common.Enumerations;
using MOP.Rules;
using MOP.Rules.Types;
using MOP.Vehicles.Cases;
using MSCLoader;
using UnityEngine;

namespace MOP.Common
{
internal class ConsoleCommands : ConsoleCommand
{
	private const string HelpList = "<color=yellow>help</color> - Show this list\n<color=yellow>version</color> - Prints MOP version\n<color=yellow>rules</color> - Show the list of active rules and loaded rule files\n<color=yellow>reload [all]</color> - Forces MOP to reload rule files. If \"all\" modifier is added, MOP will load all rule files\n<color=yellow>new [ModID]</color> - Create custom rule file (if no ModID is provided, will create Custom.txt)\n<color=yellow>open [ModID]</color> - Opens the .modconfig for mod\n<color=yellow>open-config</color> - Opens MOP config folder\n<color=yellow>delete [ModID]</color> - Delete rule file\n<color=yellow>cat [File Name]</color> - Print the content of a rule file\n<color=yellow>generate-list [true/false]</color> - Generates text files which contain the list of items that are toggled by MOP\n<color=yellow>load-rules [true/false]</color> - If set to false, prevents MOP from loading any rule files.\n<color=yellow>force-crash [critical]</color> - Forces MOP to crash itself. If 'critical' is added, it will force a critical crash.\n<color=yellow>resolution</color> - Lists the available resolutions\n<color=yellow>resolution [nOfResolution]</color> - Sets the desired resolution from 'mop resolution' list\n<color=yellow>resolution [width] [height]</color> - Sets the desired resolution\n<color=yellow>force-load-restart [true/false]</color> - Forces the 'missing Satsuma parts' game reload to happen\n<color=yellow>stop</color> - Stops MOP. MIGHT BREAK THE GAME!\n<color=yellow>start</color> - Starts MOP back again\n<color=yellow>quality [0-5]</color> - Set quality setting\n<color=yellow>debug_montior</color> - Shows/hides the MOP debug monitor\n<color=yellow>lowend [on/off]</color> - Enables/disables Low-End PC mode (lower graphics for weak laptops)\n<color=yellow>presave</color> - Runs pre-save script";

	public override string Name => "mop";

	public override string Help => "Use \"mop help\" to see command list!";

	public override bool ShowInHelp => true;

	public override void Run(string[] args)
	{
		//IL_0c5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c61: Invalid comparison between Unknown and I4
		//IL_0bd3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd9: Invalid comparison between Unknown and I4
		//IL_0ca6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cac: Invalid comparison between Unknown and I4
		//IL_0570: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c25: Invalid comparison between Unknown and I4
		//IL_0c79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c7f: Invalid comparison between Unknown and I4
		//IL_0ce0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2d: Unknown result type (might be due to invalid IL or missing references)
		if (args.Length == 0)
		{
			ModConsole.Log("See \"mop help\" for command list.");
			return;
		}
		switch (args[0].ToUpperInvariant())
		{
		default:
			ModConsole.Log("Invalid command. Type \"mop help\" for command list.");
			break;
		case "?":
		case "H":
		case "HELP":
		{
			string[] array = "<color=yellow>help</color> - Show this list\n<color=yellow>version</color> - Prints MOP version\n<color=yellow>rules</color> - Show the list of active rules and loaded rule files\n<color=yellow>reload [all]</color> - Forces MOP to reload rule files. If \"all\" modifier is added, MOP will load all rule files\n<color=yellow>new [ModID]</color> - Create custom rule file (if no ModID is provided, will create Custom.txt)\n<color=yellow>open [ModID]</color> - Opens the .modconfig for mod\n<color=yellow>open-config</color> - Opens MOP config folder\n<color=yellow>delete [ModID]</color> - Delete rule file\n<color=yellow>cat [File Name]</color> - Print the content of a rule file\n<color=yellow>generate-list [true/false]</color> - Generates text files which contain the list of items that are toggled by MOP\n<color=yellow>load-rules [true/false]</color> - If set to false, prevents MOP from loading any rule files.\n<color=yellow>force-crash [critical]</color> - Forces MOP to crash itself. If 'critical' is added, it will force a critical crash.\n<color=yellow>resolution</color> - Lists the available resolutions\n<color=yellow>resolution [nOfResolution]</color> - Sets the desired resolution from 'mop resolution' list\n<color=yellow>resolution [width] [height]</color> - Sets the desired resolution\n<color=yellow>force-load-restart [true/false]</color> - Forces the 'missing Satsuma parts' game reload to happen\n<color=yellow>stop</color> - Stops MOP. MIGHT BREAK THE GAME!\n<color=yellow>start</color> - Starts MOP back again\n<color=yellow>quality [0-5]</color> - Set quality setting\n<color=yellow>debug_montior</color> - Shows/hides the MOP debug monitor\n<color=yellow>presave</color> - Runs pre-save script".Split(new char[1] { '\n' });
			Array.Sort(array, StringComparer.InvariantCulture);
			if (args.Length > 1)
			{
				bool flag = false;
				string[] array2 = array;
				foreach (string text3 in array2)
				{
					if (text3.Split(new char[1] { '-' })[0].Contains(args[1]))
					{
						ModConsole.Log(text3);
						flag = true;
					}
				}
				if (!flag)
				{
					ModConsole.Log("Command " + args[1] + " not found.");
				}
			}
			else
			{
				ModConsole.Log(string.Join("\n", array));
			}
			break;
		}
		case "RULES":
		{
			if (args.Length > 1 && args[1] == "roll")
			{
				ModConsole.Log("\n<color=yellow>You know the rules and so do I\nA full commitment's what I'm thinking of\nYou wouldn't get this from any other guy\nI just wanna tell you how I'm feeling\nGotta make you understand\nNever gonna give you up\nNever gonna let you down\nNever gonna run around and desert you\nNever gonna make you cry\nNever gonna say goodbye\nNever gonna tell a lie and hurt you</color>\n\n");
				break;
			}
			foreach (Rule item in RulesManager.Instance.GetList())
			{
				ModConsole.Log($"<b>{item.GetType().Name}</b> {item}");
			}
			ModConsole.Log("\n<color=yellow><b>Special Rules</b></color>");
			FieldInfo[] fields = typeof(SpecialRules).GetFields();
			foreach (FieldInfo fieldInfo in fields)
			{
				ModConsole.Log($"<b>{fieldInfo.Name}</b>: {fieldInfo.GetValue(RulesManager.Instance.SpecialRules)}");
			}
			ModConsole.Log("\n<color=yellow><b>Rule Files</b></color>");
			string[] value = RulesManager.Instance.Rules.Select((Rule r) => r.ToString()).Distinct().ToArray();
			ModConsole.Log(string.Join("\n", value));
			break;
		}
		case "RELOAD":
		{
			if ((int)ModLoader.CurrentScene != 0)
			{
				ModConsole.Log("You can only reload the rule files in the main menu.");
				break;
			}
			bool loadAll = false;
			if (args.Length > 1)
			{
				loadAll = args[1].ToUpperInvariant() == "ALL";
			}
			RulesManager.Instance.WipeAll(overrideUpdateCheck: false, loadAll);
			break;
		}
		case "NEW":
		{
			string text4 = MOP.ModConfigPath + "/Custom.txt";
			if (args.Length > 1)
			{
				text4 = MOP.ModConfigPath + "/" + args[1] + ".mopconfig";
			}
			if (File.Exists(text4))
			{
				ModConsole.Log("Custom file already exists. Use \"mop open\" to edit it now.");
				break;
			}
			File.WriteAllText(text4, "## Every line which starts with '##' will be ignored.\n## All new flags MUST be written in a new line.\n## Visit http://athlon.kkmr.pl/mop/wiki/#/rulefiles_commands for documentation.\n## WARNING: Using custom rule files may cause issues. Use only at your own risk!");
			Process.Start(text4);
			if (text4.EndsWith("Custom.txt"))
			{
				ModConsole.Log("A custom rule file has been created. You can find it as Custom.txt.\n<color=red>Careless use of rule files may cause bugs and glitchess. Use only at yout own risk!</color>");
			}
			else
			{
				ModConsole.Log("A rule file for " + args[1] + " mod has been created.");
			}
			break;
		}
		case "VERSION":
			ModConsole.Log(MOP.ModVersion + " for MSCLoader");
			break;
		case "COWSAY":
		{
			string text5 = string.Join(" ", args, 1, args.Length - 1);
			ModConsole.Log("< " + text5 + " >\n        \\   ^__^\n         \\  (oo)\\____\n            (__)\\          )\\/\\\n                ||  ----w  |\n                ||           || ");
			break;
		}
		case "OPEN-CONFIG":
			Process.Start(MOP.ModConfigPath);
			break;
		case "OPEN":
			if (args.Length == 1)
			{
				ModConsole.Log("Missing argument.");
				break;
			}
			if (args[1].StartsWith("Custom") || args[1].StartsWith("custom"))
			{
				if (!args[1].EndsWith(".txt"))
				{
					args[1] += ".txt";
				}
			}
			else if (!args[1].EndsWith(".mopconfig"))
			{
				args[1] += ".mopconfig";
			}
			if (!File.Exists(MOP.ModConfigPath + "/" + args[1]))
			{
				ModConsole.Log("File " + args[1] + " doesn't exist.");
			}
			else
			{
				Process.Start(MOP.ModConfigPath + "/" + args[1]);
			}
			break;
		case "DELETE":
			if (args.Length == 1)
			{
				ModConsole.Log("Missing argument.");
				break;
			}
			if (args[1].StartsWith("Custom") && !args[1].EndsWith(".txt"))
			{
				args[1] += ".txt";
			}
			else if (!args[1].EndsWith(".mopconfig"))
			{
				args[1] += ".mopconfig";
			}
			if (!File.Exists(MOP.ModConfigPath + "/" + args[1]))
			{
				ModConsole.Log("File " + args[1] + " doesn't exist.");
			}
			else
			{
				File.Delete(MOP.ModConfigPath + "/" + args[1]);
			}
			break;
		case "CAT":
			if (args.Length == 1)
			{
				ModConsole.Log("Missing argument.");
				break;
			}
			if (args[1].StartsWith("Custom") && !args[1].EndsWith(".txt"))
			{
				args[1] += ".txt";
			}
			else if (!args[1].EndsWith(".mopconfig"))
			{
				args[1] += ".mopconfig";
			}
			if (!File.Exists(MOP.ModConfigPath + "/" + args[1]))
			{
				ModConsole.Log("File " + args[1] + " doesn't exist.");
			}
			else
			{
				ModConsole.Log(File.ReadAllText(MOP.ModConfigPath + "/" + args[1]));
			}
			break;
		case "GENERATE-LIST":
			if (args.Length > 1)
			{
				if (RulesManager.Instance.LoadRules && (RulesManager.Instance.GetList<IgnoreRule>().Count > 0 || RulesManager.Instance.GetList<IgnoreRuleAtPlace>().Count > 0 || RulesManager.Instance.GetList<NewSector>().Count > 0 || RulesManager.Instance.GetList<ToggleRule>().Count > 0))
				{
					ModConsole.Log("<color=red>WARNING:</color> For accurate results, use \"mop load-rules false\" to prevent MOP from using rule files.");
				}
				MopSettings.GenerateToggledItemsListDebug = args[1].ToUpperInvariant() == "TRUE";
			}
			ModConsole.Log("Generating toggled elements list is set to " + string.Format("<color={0}>{1}</color>", MopSettings.GenerateToggledItemsListDebug ? "green" : "red", MopSettings.GenerateToggledItemsListDebug));
			break;
		case "LOAD-RULES":
			if (args.Length > 1)
			{
				RulesManager.Instance.LoadRules = args[1].ToUpperInvariant() == "TRUE";
				if (!RulesManager.Instance.LoadRules)
				{
					ModConsole.Log("\n\n<color=red>WARNING:</color>\nDisabling rule files may cause serious issues with the game, or even break your save file.\n\n<b><color=red>!!! USE ONLY AT YOUR OWN RISK !!!</color></b>\n\n");
				}
			}
			ModConsole.Log("Loading rule files is set to " + string.Format("<color={0}>{1}</color>", RulesManager.Instance.LoadRules ? "green" : "red", RulesManager.Instance.LoadRules));
			break;
		case "FORCE-CRASH":
		{
			bool isCritical = false;
			if (args.Length > 1 && args[1].ToUpperInvariant() == "CRITICAL")
			{
				isCritical = true;
			}
			try
			{
				throw new Exception("Test Exception");
			}
			catch (Exception ex)
			{
				ExceptionManager.New(ex, isCritical, "TEST_EXCEPTION");
				break;
			}
		}
		case "RESOLUTION":
			try
			{
				if (args.Length == 1)
				{
					string text2 = "";
					for (int j = 0; j < Screen.resolutions.Length; j++)
					{
						Resolution val = Screen.resolutions[j];
						text2 = (((val).width != Screen.width || (val).height != Screen.height) ? (text2 + $"  {j + 1}. {(val).width}x{(val).height}\n") : (text2 + $"  <color=green>{j + 1}. {(val).width}x{(val).height}</color>\n"));
					}
					ModConsole.Log(text2);
					ModConsole.Log("Use '<color=yellow>mop resolution [nOfResolution]</color>' to set the preferred resolution.");
				}
				else if (args.Length == 2)
				{
					int num2 = int.Parse(args[1]) - 1;
					Resolution val2 = Screen.resolutions[num2];
					Screen.SetResolution((val2).width, (val2).height, false);
				}
				else
				{
					int num3 = int.Parse(args[1]);
					int num4 = int.Parse(args[2]);
					Screen.SetResolution(num3, num4, false);
				}
				break;
			}
			catch
			{
				ModConsole.LogError("Failed setting resolution.");
				break;
			}
		case "QUALITY":
			try
			{
				QualitySettings.SetQualityLevel(int.Parse(args[1]), true);
				break;
			}
			catch
			{
				ModConsole.LogError("Failed setting quality settings.");
				break;
			}
		case "LOWEND":
			if (args.Length == 2 && (args[1].ToLower() == "on" || args[1].ToLower() == "off"))
			{
				MopSettings.SetLowEnd(args[1].ToLower() == "on");
			}
			else
			{
				ModConsole.Log("Low-End PC mode is " + (MopSettings.LowEnd ? "ON" : "OFF") + ". Use: mop lowend on/off");
			}
			break;
		case "FORCE-LOAD-RESTART":
			if (args.Length == 2)
			{
				string text = args[1].ToUpper();
				if (text == "TRUE")
				{
					MopSettings.ForceLoadRestart = true;
				}
				else
				{
					if (!(text == "FALSE"))
					{
						ModConsole.LogError("Unrecognized argument: " + text);
						break;
					}
					MopSettings.ForceLoadRestart = false;
				}
			}
			ModConsole.Log($"force-load-restart is set to <color=yellow>{MopSettings.ForceLoadRestart}</color>.");
			break;
		case "STOP":
			if ((int)ModLoader.CurrentScene != 1)
			{
				ModConsole.Log("[MOP] MOP can only be stopped while in-game.");
				break;
			}
			if (!MopSettings.IsModActive)
			{
				ModConsole.Log("[MOP] MOP is not running.");
				break;
			}
			((MonoBehaviour)Hypervisor.Instance).StopAllCoroutines();
			Hypervisor.Instance.ToggleAll(enabled: true);
			MopSettings.IsModActive = false;
			ModConsole.Log("[MOP] MOP has been stopped. Some things may be broken. Saving game in this state may break your game!");
			break;
		case "START":
			if ((int)ModLoader.CurrentScene != 1)
			{
				ModConsole.Log("[MOP] MOP can only be started while in-game.");
				break;
			}
			if (MopSettings.IsModActive)
			{
				ModConsole.Log("[MOP] MOP is already running.");
				break;
			}
			Hypervisor.Instance.ToggleAll(enabled: false, ToggleAllMode.OnLoad);
			Hypervisor.Instance.Startup();
			break;
		case "DB":
		case "DEBUG_MONITOR":
			if ((int)ModLoader.CurrentScene != 1)
			{
				ModConsole.Log("[MOP] Debug monitor can only be used in-game.");
			}
			else
			{
				Hypervisor.Instance.ToggleDebugMode();
			}
			break;
		case "PRESAVE":
			if ((int)ModLoader.CurrentScene != 1)
			{
				ModConsole.Log("[MOP] Can only be used in-game.");
				break;
			}
			ModConsole.Log("[MOP] Running pre-save...");
			Hypervisor.Instance?.PreSaveGame();
			break;
		case "YEET":
		{
			if ((int)ModLoader.CurrentScene != 1)
			{
				ModConsole.Log("[MOP] Can only be used in-game.");
				break;
			}
			float num = 10000f;
			if (args.Length > 1)
			{
				num = int.Parse(args[1]);
			}
			Satsuma.Instance.gameObject.GetComponent<Rigidbody>().AddForce(Vector3.up * num, (ForceMode)1);
			break;
		}
		}
	}
}
}
