using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using HutongGames.PlayMaker;
using Ionic.Zip;
using MOP.Helpers;
using MSCLoader;
using UnityEngine;
using MOP.FSM.Actions;
using MOP.FSM;
using Object = UnityEngine.Object;

namespace MOP.Common
{
internal class BugReporter : MonoBehaviour
{
	private static BugReporter instance;

	private const string ReportFileMessage = "A MOP report archive has been successfully generated. Please follow these steps:\n\n1.) Go to https://github.com/Athlon007/MOP/issues/new?assignees=&labels=bug&template=template-bug-report.md&title=Bug%20Report \n2.) Drag & Drop the MOP Bug Report .ZIP file into the report window.\n3.) Fill in the information about the issue.\n\nIncorrectly filled bug and/or pirate-game-copy reports WILL BE IGNORED.\n\nAlternatively, you can send an e-mail to bugreport@kkmr.pl";

	private const string FileBugReportMessage = "It's strongly preferred to start the game at least once, before generating the bug report.\n\nIf you can't load the game, press <color=yellow>CONTINUE</color>, to generate the mod report anyway.";

	public static BugReporter Instance => instance;

	public BugReporter()
	{
		instance = this;
		Object.DontDestroyOnLoad((Object)(object)((Component)this).gameObject);
		((MonoBehaviour)this).StartCoroutine(CheckSaveSlots());
	}

	private IEnumerator CheckSaveSlots()
	{
		yield return null;
		GameObject val = GameObject.Find("SaveSlotsCanvas(Clone)");
		if ((Object)(object)val != (Object)null)
		{
			((Component)val.transform.Find("SaveSlotsUI/Saves/SavesList")).gameObject.AddComponent<SaveSlotsSupport>();
		}
	}

	public static void FileBugReport()
	{
		if (!MopSettings.LoadedOnce)
		{
			ModUI.ShowCustomMessage("It's strongly preferred to start the game at least once, before generating the bug report.\n\nIf you can't load the game, press <color=yellow>CONTINUE</color>, to generate the mod report anyway.", "MOP - Bug Report", (MsgBoxBtn[])(object)new MsgBoxBtn[2]
			{
				ModUI.CreateMessageBoxBtn("CONTINUE", (Action)instance.BugReport, false),
				ModUI.CreateMessageBoxBtn("ABORT", (Action)null, false)
			}, (MsgBoxBtn[])(object)new MsgBoxBtn[0]);
		}
		else
		{
			instance.BugReport();
		}
	}

	public void BugReport()
	{
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Expected O, but got Unknown
		if (Directory.Exists(Paths.BugReportPath))
		{
			Directory.Delete(Paths.BugReportPath, recursive: true);
		}
		Directory.CreateDirectory(Paths.BugReportPath);
		DateTime.Now.ToString("yyyy-MM-dd");
		string[] files = Directory.GetFiles(Paths.LogFolder, "MOP_Crash_*.txt");
		foreach (string text in files)
		{
			if (new FileInfo(text).CreationTime > DateTime.Today.AddDays(-7.0))
			{
				string[] array = text.Replace("\\", "/").Split(new char[1] { '/' });
				File.Copy(text, Path.Combine(Paths.BugReportPath, array[array.Length - 1]));
			}
		}
		using (StreamWriter streamWriter = new StreamWriter(Path.Combine(Paths.BugReportPath, "MOP_Report.txt")))
		{
			streamWriter.WriteLine(ExceptionManager.GetGameInfo());
		}
		string lastZipFilePath = Path.Combine(Paths.BugReportPath, string.Format("{0} - {1:yyyy-MM-dd_HH-mm}.zip", "MOP Bug Report", DateTime.Now));
		ZipFile val = new ZipFile();
		try
		{
			files = Directory.GetFiles(Paths.BugReportPath, "*.txt");
			foreach (string text2 in files)
			{
				val.AddFile(text2, "");
			}
			val.AddFile(Paths.OutputLogPath, "");
			string mopSettingsFile = Paths.MopSettingsFile;
			if (File.Exists(mopSettingsFile))
			{
				val.AddFile(mopSettingsFile, "");
			}
			if (File.Exists(MopSettings.DataFile))
			{
				val.AddFile(MopSettings.DataFile, "");
			}
			val.AddDirectoryByName("Save");
			string mopSavePath = SaveManager.GetMopSavePath();
			if (File.Exists(mopSavePath))
			{
				val.AddFile(mopSavePath, "Save");
			}
			val.Save(lastZipFilePath);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		files = Directory.GetFiles(Paths.BugReportPath, "*.txt");
		for (int i = 0; i < files.Length; i++)
		{
			File.Delete(files[i]);
		}
		using (StreamWriter streamWriter2 = new StreamWriter(Paths.BugReportPath + "/README.txt"))
		{
			streamWriter2.WriteLine("A MOP report archive has been successfully generated. Please follow these steps:\n\n1.) Go to https://github.com/Athlon007/MOP/issues/new?assignees=&labels=bug&template=template-bug-report.md&title=Bug%20Report \n2.) Drag & Drop the MOP Bug Report .ZIP file into the report window.\n3.) Fill in the information about the issue.\n\nIncorrectly filled bug and/or pirate-game-copy reports WILL BE IGNORED.\n\nAlternatively, you can send an e-mail to bugreport@kkmr.pl");
		}
		if (File.Exists(SaveManager.SavePath))
		{
			ModUI.ShowYesNoMessage("Would you like to include your save file?\n\nThis may greatly improve finding and fixing the bug.", "MOP - Bug Report", (Action)delegate
			{
				IncludeZip(lastZipFilePath);
			});
			((MonoBehaviour)this).StartCoroutine(WaitForPromptToClose());
		}
		else
		{
			OpenBugReportFolder();
		}
	}

	private void OpenBugReportFolder()
	{
		Process.Start(Paths.BugReportPath);
		Process.Start(Paths.BugReportPath + "/README.txt");
	}

	private void IncludeZip(string zipFilePath)
	{
		ZipFile val = ZipFile.Read(zipFilePath);
		try
		{
			try
			{
				val.AddDirectoryByName("Save");
			}
			catch
			{
			}
			if (File.Exists(SaveManager.SavePath))
			{
				val.AddFile(SaveManager.SavePath, "Save");
			}
			if (File.Exists(SaveManager.ItemsPath))
			{
				val.AddFile(SaveManager.ItemsPath, "Save");
			}
			if (File.Exists(SaveManager.OptionsPath))
			{
				val.AddFile(SaveManager.OptionsPath, "Save");
			}
			val.Save();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void RestartGame()
	{
		((MonoBehaviour)this).StartCoroutine(DelayedRestart());
	}

	private IEnumerator DelayedRestart()
	{
		yield return null;
		ModConsole.Log("[MOP] Initializing the restart procedure...");
		GameObject gameObject = ((Component)GameObject.Find("Interface").transform.Find("Buttons/ButtonContinue")).gameObject;
		if (gameObject.activeSelf)
		{
			gameObject.SetActive(true);
			PlayMakerFSM fsm = PlayMakerExtensions.GetPlayMaker(gameObject, "SetSize");
			FsmState state = PlayMakerExtensions.GetState(fsm, "Action");
			while (!state.ActionsLoaded)
			{
				yield return null;
			}
			FsmStateAction[] actions = state.Actions;
			actions[2].Active = false;
			actions[2].Enabled = false;
			state.Actions = actions;
			fsm.SendEvent("OVER");
			fsm.SendEvent("DOWN");
		}
	}

	private IEnumerator WaitForPromptToClose()
	{
		GameObject val = GameObject.Find("MSCLoader Canvas msgbox");
		Transform child = val.transform.GetChild(val.transform.childCount - 1);
		GameObject prompt = ((child != null) ? ((Component)child).gameObject : null);
		if (!((Object)(object)prompt == (Object)null))
		{
			while ((Object)(object)prompt != (Object)null)
			{
				yield return null;
			}
			OpenBugReportFolder();
		}
	}
}
}
