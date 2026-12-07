using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using HutongGames.PlayMaker;
using MOP.Common;
using MSCLoader;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Events;
using Object = UnityEngine.Object;

namespace MOP.Helpers
{
internal static class SaveManager
{

	private static List<SaveBugs> saveBugs;

	private static readonly ES2Settings setting = new ES2Settings();

	private const double MSCEditorLikelihoodRatio = 0.15;

	private const int MinimumNumberOfPartsToCheckMSCEditorTampering = 40;

	private const int MaximumSaveBugsDisplayed = 4;

	private static SaveManagerBehaviour saveManagerBehaviour;

	public static string SavePath => Path.Combine(Application.persistentDataPath, "defaultES2File.txt").Replace('\\', '/');

	public static string ItemsPath => Path.Combine(Application.persistentDataPath, "items.txt").Replace("\\", "/");

	public static string OptionsPath => Path.Combine(Application.persistentDataPath, "options.txt").Replace("\\", "/");

	private static string mopSavePath => Path.Combine(Application.persistentDataPath, "MopSave.json");

	private static bool SaveFileExists => File.Exists(mopSavePath);

	public static void RemoveReadOnlyAttribute()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)saveManagerBehaviour == (Object)null)
		{
			saveManagerBehaviour = new GameObject("MOP_SaveAttributeRemoval").AddComponent<SaveManagerBehaviour>();
		}
		try
		{
			saveManagerBehaviour.Run();
		}
		catch (UnauthorizedAccessException)
		{
			ModConsole.Log("<color=red>MOP: MOP could not gain access to the save file at this moment.</color>");
		}
		catch (Exception ex2)
		{
			ExceptionManager.New(ex2, isCritical: true, "ATTRIBUTES_REMOVAL_ERROR");
		}
	}

	private static bool ReadBoolean(string tag)
	{
		string text = SavePath + "?tag=" + tag;
		if (!ES2.Exists(text, setting))
		{
			throw new NullReferenceException("Boolean '" + tag + "' is not present in save file.");
		}
		return ES2.Load<bool>(text, setting);
	}

	public static Transform ReadTransform(string tag)
	{
		string text = SavePath + "?tag=" + tag;
		if (!ES2.Exists(text, setting))
		{
			throw new NullReferenceException("Transform '" + tag + "' is not present in save file.");
		}
		return ES2.Load<Transform>(text, setting);
	}

	public static Transform ReadItemTranform(string tag)
	{
		string text = ItemsPath + "?tag=" + tag;
		if (!ES2.Exists(text, setting))
		{
			throw new NullReferenceException("Transform '" + tag + "' is not present in item save file.");
		}
		return ES2.Load<Transform>(text, setting);
	}

	private static float ReadFloat(string tag)
	{
		string text = SavePath + "?tag=" + tag;
		if (!ES2.Exists(text, setting))
		{
			throw new NullReferenceException("Float '" + tag + "' is not present in save file.");
		}
		return ES2.Load<float>(text, setting);
	}

	private static List<string> ReadStringList(string tag)
	{
		string text = SavePath + "?tag=" + tag;
		if (!ES2.Exists(text, setting))
		{
			throw new NullReferenceException("List<String> '" + tag + "' is not present in the save file.");
		}
		return ES2.LoadList<string>(text, setting);
	}

	private static int ReadInt(string tag)
	{
		string text = SavePath + "?tag=" + tag;
		if (!ES2.Exists(text, setting))
		{
			throw new NullReferenceException("Int '" + tag + "' is not present in save file.");
		}
		return ES2.Load<int>(text, setting);
	}

	private static int ReadItemInt(string tag)
	{
		string text = ItemsPath + "?tag=" + tag;
		if (!ES2.Exists(text, setting))
		{
			throw new NullReferenceException("Int '" + tag + "' is not present in item save file.");
		}
		return ES2.Load<int>(text, setting);
	}

	public static void WriteSaveTag<T>(string tag, T value)
	{
		ES2.Save<T>(value, SavePath + "?tag=" + tag, setting);
	}

	public static void WriteItemTag<T>(string tag, T value)
	{
		ES2.Save<T>(value, ItemsPath + "?tag=" + tag);
	}

	public static bool IsSaveTagPresent(string tag)
	{
		return ES2.Exists(SavePath + "?tag=" + tag);
	}

	public static bool IsItemTagPresent(string tag)
	{
		if (string.IsNullOrEmpty(tag))
		{
			return false;
		}
		return ES2.Exists(ItemsPath + "?tag=" + tag);
	}

	public static void VerifySave()
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Expected O, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Expected O, but got Unknown
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Expected O, but got Unknown
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Expected O, but got Unknown
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected O, but got Unknown
		if (!File.Exists(SavePath))
		{
			return;
		}
		if (IsSaveFileAfterPermadeath())
		{
			ModConsole.Log("[MOP] Save file wasn't checked, as it is post-permadeath.");
			return;
		}
		RemoveReadOnlyAttribute();
		saveBugs = new List<SaveBugs>();
		try
		{
			bool flag = ReadBoolean("bucket seat passenger(Clone)Purchased");
			if (ReadBoolean("bucket seat driver(Clone)Purchased") != flag)
			{
				saveBugs.Add(new SaveBugs("Bucket Seats", (UnityAction)delegate
				{
						WriteSaveTag("bucket seat passenger(Clone)Purchased", value: true);
						WriteSaveTag("bucket seat driver(Clone)Purchased", value: true);
					}));
			}
		}
		catch (Exception ex)
		{
			ExceptionManager.New(ex, isCritical: false, "VERIFY_SAVE_BUCKET_SEAT");
		}
		try
		{
			if (!IsSaveTagPresent("TractorTrailerAttached"))
			{
				ModConsole.Log("[MOP] Save Verification: TractorTrailerAttached hasn't been found. Transform fix will be skipped...");
			}
			else
			{
				bool num = ReadBoolean("TractorTrailerAttached");
				Transform val2 = ReadTransform("FlatbedTransform");
				Transform val3 = ReadTransform("TractorTransform");
				if (num && Vector3.Distance(val2.position, val3.position) > 5.5f)
				{
					saveBugs.Add(new SaveBugs("Flatbed Trailer Attached", (UnityAction)delegate
					{
							WriteSaveTag("TractorTrailerAttached", value: false);
						}));
				}
			}
		}
		catch (Exception ex2)
		{
			ExceptionManager.New(ex2, isCritical: false, "VERIFY_SAVE_FLATBED");
		}
		MopSaveFileData save = ReadData();
		if (save != null && save.version == MOP.ModVersion)
		{
			try
			{
				bool num2 = ReadBoolean("bumper rear(Clone)Installed");
				float num3 = ReadFloat("Bumper_RearTightness");
				if (num2 && num3 != save.rearBumperTightness)
				{
					WriteSaveTag("Bumper_RearTightness", save.rearBumperTightness);
					WriteSaveTag("Bumper_RearBolts", save.rearBumperBolts);
				}
			}
			catch
			{
				ModConsole.LogSilentError("[MOP] MOP");
			}
			try
			{
				if (!IsSaveTagPresent("Halfshaft_FLTightness"))
				{
					ModConsole.Log("[MOP] Save Verification: Halfshaft_FLTightness hasn't been found. Halfshaft FR mismatch won't be checked...");
				}
				else
				{
					bool num4 = ReadBoolean("halfshaft_flInstalled");
					float num5 = ReadFloat("Halfshaft_FLTightness");
					if (num4 && num5 != save.halfshaft_FLTightness)
					{
						saveBugs.Add(new SaveBugs("Halfshaft (FL) Mismateched Bolt Stages", (UnityAction)delegate
						{
							WriteSaveTag("Halfshaft_FLTightness", save.halfshaft_FLTightness);
							WriteSaveTag("Halfshaft_FLBolts", save.halfshaft_FLBolts);
						}));
					}
				}
			}
			catch (Exception ex3)
			{
				ExceptionManager.New(ex3, isCritical: false, "VERIFY_HALFSHAFT_FL");
			}
			try
			{
				if (!IsSaveTagPresent("Halfshaft_FRTightness"))
				{
					ModConsole.Log("[MOP] Save Verification: Halfshaft_FRTightness hasn't been found. Halfshaft FR mismatch won't be checked...");
				}
				else
				{
					bool num6 = ReadBoolean("halfshaft_frInstalled");
					float num7 = ReadFloat("Halfshaft_FRTightness");
					if (num6 && num7 != save.halfshaft_FRTightness)
					{
						saveBugs.Add(new SaveBugs("Halfshaft (FR) Mismateched Bolt Stages", (UnityAction)delegate
						{
							WriteSaveTag("Halfshaft_FRTightness", save.halfshaft_FRTightness);
							WriteSaveTag("Halfshaft_FRBolts", save.halfshaft_FRBolts);
						}));
					}
				}
			}
			catch (Exception ex4)
			{
				ExceptionManager.New(ex4, isCritical: false, "VERIFY_HALFSHAFT_FR");
			}
			try
			{
				if (!IsSaveTagPresent("WiringBatteryMinusTightness"))
				{
					ModConsole.Log("[MOP] Save Verification: WiringBatteryMinusTightness hasn't been found. Battery terminal minus tightness won't be checked...");
				}
				else
				{
					bool num8 = ReadBoolean("battery_terminal_minus(xxxxx)Installed");
					float num9 = ReadFloat("WiringBatteryMinusTightness");
					if (num8 && num9 != save.wiringBatteryMinusTightness)
					{
						saveBugs.Add(new SaveBugs("Battery terminal minus bolt is not tightened.", (UnityAction)delegate
						{
							WriteSaveTag("WiringBatteryMinusTightness", save.wiringBatteryMinusTightness);
							WriteSaveTag("WiringBatteryMinusBolts", save.wiringBatteryMinusBolts);
						}));
					}
				}
			}
			catch (Exception ex5)
			{
				ExceptionManager.New(ex5, isCritical: false, "VERIFY_BATTERY_TERMINAL_MINUS");
			}
		}
		else
		{
			ReleaseSave();
		}
		try
		{
			List<string> list3 = ReadStringList("FuelLineBolts");
			if (list3 != null)
			{
				float num10 = ReadFloat("FuelLineTightness");
				int boltOneValue = int.Parse(list3[0].Replace("int(", "").Replace(")", ""));
				if ((float)boltOneValue != num10)
				{
					saveBugs.Add(new SaveBugs("Fuel Line tightness is not a correct value." + $"\n\nValue is <b>{num10}</b>.\n<b>{boltOneValue}</b> is expected", (UnityAction)delegate
					{
						WriteSaveTag("FuelLineTightness", (float)boltOneValue);
					}));
				}
			}
		}
		catch (Exception ex6)
		{
			ExceptionManager.New(ex6, isCritical: false, "VERIFY_FUELLINE_TIGHTNESS");
		}
		Dictionary<string, string> dictionary = ReadItemCounterToTransformDictionary();
		if (dictionary != null)
		{
			FixItemsSaveFile(dictionary);
		}
		if (saveBugs.Count > 0)
		{
			string text = "";
			text = ((saveBugs.Count <= 4) ? (string.Format("MOP has found <color=yellow>{0}</color> problem{1} with your save:\n\n", saveBugs.Count, (saveBugs.Count > 1) ? "s" : "") + "<color=yellow>" + string.Join("\n", saveBugs.Select((SaveBugs f) => f.BugName).ToArray()) + "</color>\n\nDo you want the MOP to try to fix " + ((saveBugs.Count > 1) ? "these problems" : "this problem") + "?") : (string.Format("MOP has found <color=yellow>{0}</color> problem{1} with your save:\n\n", saveBugs.Count, (saveBugs.Count > 1) ? "s" : "") + "<color=yellow>" + string.Join("\n", saveBugs.Select((SaveBugs f) => f.BugName).Take(4).ToArray()) + "</color>\n" + $"...and <color=yellow>{saveBugs.Count - 4}</color> more.\n\n" + "Do you want the MOP to try to fix " + ((saveBugs.Count > 1) ? "these problems" : "this problem") + "?"));
			ModUI.ShowCustomMessage(text, "MOP - Save Integrity Verification", (MsgBoxBtn[])(object)new MsgBoxBtn[3]
			{
				ModUI.CreateMessageBoxBtn("YES", (Action)FixAllProblems, false),
				ModUI.CreateMessageBoxBtn("SHOW REPORT", (Action)ShowReport, true),
				ModUI.CreateMessageBoxBtn("NO", (Action)null, false)
			}, (MsgBoxBtn[])(object)new MsgBoxBtn[0]);
		}
		else
		{
			ModConsole.Log("[MOP] MOP hasn't found any problems with your save :)");
		}
	}

	private static void FixItemsSaveFile(Dictionary<string, string> db)
	{
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected O, but got Unknown
		foreach (KeyValuePair<string, string> item in db)
		{
			try
			{
				string key = item.Key;
				string text = key.Split(new string[1] { "ID" }, StringSplitOptions.None)[0] + "xID";
				bool flag = false;
				if (IsItemTagPresent(key))
				{
					goto IL_007a;
				}
				key = text;
				if (!IsItemTagPresent(key))
				{
					continue;
				}
				flag = true;
				goto IL_007a;
				IL_007a:
				string text2 = item.Value;
				if (flag)
				{
					text2 += "x";
				}
				int num = ReadItemInt(key);
				int counter;
				for (counter = 1; IsItemTagPresent($"{text2}{counter}Transform"); counter++)
				{
				}
				if (counter > 0)
				{
					counter--;
				}
				if (num < counter)
				{
					saveBugs.Add(new SaveBugs($"{key} is not a correct value.\nExpected: {counter}. Actual: {num}\n", (UnityAction)delegate
					{
						WriteItemTag(key, counter);
					}));
				}
			}
			catch (Exception ex)
			{
				ExceptionManager.New(ex, isCritical: false, "VERIFY_ITEMS_COUNTER_" + item.Key + "/" + item.Value);
			}
		}
	}

	private static void FixAllProblems()
	{
		BackupSave();
		int num = 0;
		int num2 = 0;
		foreach (SaveBugs saveBug in saveBugs)
		{
			try
			{
				saveBug.Fix.Invoke();
				num++;
			}
			catch
			{
				num2++;
			}
		}
		string text = string.Format("<color=yellow>{0}</color> issue{1} been fixed.", num, (num > 1) ? "s have" : " has");
		if (num2 > 0)
		{
			text += string.Format("\n<color=red>{0}</color> issue{1} couldn't be fixed.", num2, (num2 > 1) ? "s" : "");
		}
		text += "\n\nYour save file has been backed up into <color=yellow>defaultES2Save.txt.mopbackup</color> and <color=yellow>items.txt.mopbackup</color>.";
		ModUI.ShowMessage(text, "MOP - Save Integrity Check");
	}

	internal static Transform GetRadiatorHose3Transform()
	{
		return ES2.Load<Transform>(SavePath + "?tag=radiator hose3(xxxxx)", setting);
	}

	internal static void AddSaveFlag()
	{
		if (IsSaveTagPresent("Bumper_RearTightness") && IsSaveTagPresent("Bumper_RearBolts"))
		{
			WriteData(new MopSaveFileData
			{
				version = MOP.ModVersion,
				rearBumperTightness = ReadFloat("Bumper_RearTightness"),
				rearBumperBolts = ReadStringList("Bumper_RearBolts"),
				halfshaft_FLTightness = ReadFloat("Halfshaft_FLTightness"),
				halfshaft_FLBolts = ReadStringList("Halfshaft_FLBolts"),
				halfshaft_FRTightness = ReadFloat("Halfshaft_FRTightness"),
				halfshaft_FRBolts = ReadStringList("Halfshaft_FRBolts"),
				wiringBatteryMinusTightness = ReadFloat("WiringBatteryMinusTightness"),
				wiringBatteryMinusBolts = ReadStringList("WiringBatteryMinusBolts")
			});
		}
	}

	internal static void ReleaseSave()
	{
		try
		{
			if (SaveFileExists)
			{
				File.Delete(mopSavePath);
			}
		}
		catch (Exception ex)
		{
			ExceptionManager.New(ex, isCritical: false, "SAVE_RELEASE_ERROR");
		}
	}

	public static bool IsSatsumaLoadedCompletely()
	{
		GameObject val = GameObject.Find("SATSUMA(557kg, 248)");
		if ((Object)(object)val == (Object)null)
		{
			throw new NullReferenceException("Satsuma is missing");
		}
		GameObject val2 = Resources.FindObjectsOfTypeAll<GameObject>().First((GameObject g) => ((Object)g).name == "cylinder head(Clone)");
		if ((Object)(object)val2 == (Object)null)
		{
			throw new NullReferenceException("Cylinder head is missing");
		}
		if ((Object)(object)Resources.FindObjectsOfTypeAll<GameObject>().First((GameObject g) => ((Object)g).name == "block(Clone)") == (Object)null)
		{
			throw new NullReferenceException("Block is missing");
		}
		bool flag = ReadBoolean("cylinder head(Clone)Installed");
		if (!ReadBoolean("block(Clone)Installed"))
		{
			if (flag && !val2.transform.Path().Contains("block(Clone)"))
			{
				throw new Exception("Cylinder head is not a part of the engine block.");
			}
		}
		else if ((!val2.gameObject.activeSelf || (Object)(object)val2.transform.root != (Object)(object)val.transform) && flag)
		{
			throw new Exception("Cylinder head is not active, or is not a part of Satsuma.");
		}
		Transform val3 = val2.transform.Find("pivot_sparkplug1");
		if ((Object)(object)val3 == (Object)null)
		{
			throw new NullReferenceException("Unable to locate pivot_sparkplug1");
		}
		for (int i = 1; i < 1000 && ES2.Load<int?>($"{ItemsPath}?tag=spark plug{i}TriggerID").HasValue; i++)
		{
			if (ReadItemInt($"spark plug{i}TriggerID") == 1 && ES2.Load<bool>($"{ItemsPath}?tag=spark plug{i}Installed") && val3.childCount == 0)
			{
				throw new Exception($"Spark plug {i} is installed, but not a part of the engine.");
			}
		}
		return true;
	}

	public static string GetMopSavePath()
	{
		return mopSavePath;
	}

	private static MopSaveFileData ReadData()
	{
		MopSaveFileData result = null;
		if (SaveFileExists)
		{
			StreamReader streamReader = new StreamReader(mopSavePath);
			string text = streamReader.ReadToEnd();
			streamReader.Close();
			result = JsonConvert.DeserializeObject<MopSaveFileData>(text);
		}
		return result;
	}

	private static void WriteData(MopSaveFileData data)
	{
		string value = JsonConvert.SerializeObject((object)data);
		StreamWriter streamWriter = new StreamWriter(mopSavePath);
		streamWriter.Write(value);
		streamWriter.Close();
	}

	private static bool IsSaveFileAfterPermadeath()
	{
		return !ES2.Exists(SavePath + "?tag=PlayerIsDead");
	}

	public static bool IsCarAssembledWithMSCEditor()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)ModLoader.CurrentScene != 1)
		{
			throw new AccessViolationException("Can only be executed in-game.");
		}
		int boltedCount = 0;
		int installedCount = 0;
		CountBoltedAndInstalled(GameObject.Find("Database/DatabaseBody"), ref boltedCount, ref installedCount);
		CountBoltedAndInstalled(GameObject.Find("Database/DatabaseMechanics"), ref boltedCount, ref installedCount);
		CountBoltedAndInstalled(GameObject.Find("Database/DatabaseMotor"), ref boltedCount, ref installedCount);
		if (installedCount < 40)
		{
			ModConsole.Log($"[MOP] Only {installedCount} parts are installed.");
			return false;
		}
		double num = (double)boltedCount / (double)installedCount;
		ModConsole.Log($"[MOP] {(1.0 - num) * 100.0:0.00}% of Satsuma parts are installed, but not bolted.\n" + $"{boltedCount}/{installedCount} parts are bolted and installed.");
		if (num <= 0.15)
		{
			return true;
		}
		return IsEngineStupidlyAssembled();
	}

	private static void CountBoltedAndInstalled(GameObject databaseObject, ref int boltedCount, ref int installedCount)
	{
		PlayMakerFSM[] componentsInChildren = databaseObject.GetComponentsInChildren<PlayMakerFSM>();
		foreach (PlayMakerFSM obj in componentsInChildren)
		{
			FsmBool val = obj.FsmVariables.FindFsmBool("Installed");
			FsmBool val2 = obj.FsmVariables.FindFsmBool("Bolted");
			if (val2 != null && val != null && val.Value)
			{
				installedCount++;
				if (val2.Value)
				{
					boltedCount++;
				}
			}
		}
	}

	private static Dictionary<string, string> ReadItemCounterToTransformDictionary()
	{
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		string text = executingAssembly.GetManifestResourceNames().SingleOrDefault((string str) => str.EndsWith("itemcounter_to_transform.csv"));
		if (string.IsNullOrEmpty(text))
		{
			return new Dictionary<string, string>();
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		using (Stream stream = executingAssembly.GetManifestResourceStream(text))
		{
		using (StreamReader streamReader = new StreamReader(stream))
		{
		while (!streamReader.EndOfStream)
		{
			string[] array = streamReader.ReadLine().Split(new char[1] { ',' });
			dictionary.Add(array[0], array[1]);
		}
		return dictionary;
		}
		}
	}

	private static void ShowReport()
	{
		if (!Paths.LogDirectoryExists)
		{
			Directory.CreateDirectory(Paths.LogFolder);
		}
		string text = Path.Combine(Paths.LogFolder, "SaveFileBugsReport.txt");
		using (StreamWriter streamWriter = new StreamWriter(text))
		{
			streamWriter.WriteLine("=== Generated with MOP " + MOP.ModVersion + " ===\n\n");
			foreach (SaveBugs saveBug in saveBugs)
			{
				streamWriter.WriteLine(saveBug.BugName ?? "");
			}
		}
		Process.Start(text);
	}

	private static void BackupSave()
	{
		if (File.Exists(SavePath))
		{
			File.Copy(SavePath, SavePath + ".mopbackup", overwrite: true);
		}
		if (File.Exists(ItemsPath))
		{
			File.Copy(SavePath, ItemsPath + ".mopbackup", overwrite: true);
		}
	}

	private static bool IsEngineStupidlyAssembled()
	{
		List<string> list = ReadStringList("BlockBolts");
		bool flag = ReadBoolean("block(Clone)Installed");
		bool flag2 = ReadBoolean("block(Clone)Bolted");
		bool flag3 = ReadBoolean("block(Clone)InHoist");
		bool flag4 = true;
		foreach (string item in list)
		{
			if (int.Parse(item.Replace("int(", "").Replace(")", "")) == 0)
			{
				flag4 = false;
			}
		}
		if (flag && flag2 && !flag4)
		{
			return !flag3;
		}
		return false;
	}
}
}
