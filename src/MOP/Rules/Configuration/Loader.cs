using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text.RegularExpressions;
using MOP.Common;
using MOP.Common.Enumerations;
using MOP.Rules.Types;
using MSCLoader;
using Newtonsoft.Json;
using UnityEngine;
using Object = UnityEngine.Object;
using Component = UnityEngine.Component;

namespace MOP.Rules.Configuration
{
internal class Loader : MonoBehaviour
{
	private string RemoteServer;

	private const string ServerContent = "servercontent.mop";

	private const string CustomFile = "Custom.txt";

	private const string RuleExtension = ".mopconfig";

	private readonly string[] illegalValues = new string[7] { "MOP", "MSCLoader", "MSCUnloader", "Steam", "PLAYER", "cObject", "FPSCamera" };

	private List<ServerContentData> serverContent;

	private bool fileDownloadCompleted;

	private bool overrideUpdateCheck;

	private bool loadAll;

	private TextMesh message;

	private TextMesh shadow;

	private string failureMessage = "MOP could not obtain rule files server content. In order to fix that:\n- Check your firewall configuraiton\n- Check your router DNS configuration\n- Disable 'UPDATE RULES AUTOMATICALLY' option in the settings\n\nIf you still can't download rule files, you can download rule files manually at athlon.kkmr.pl/mop";

	public void Initialize(bool overrideUpdateCheck, bool loadAll = false)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		this.overrideUpdateCheck = overrideUpdateCheck;
		this.loadAll = loadAll;
		if ((Object)(object)GameObject.Find("MOP_Messager") != (Object)null)
		{
			message = GameObject.Find("MOP_Messager").GetComponent<TextMesh>();
			shadow = ((Component)((Component)message).gameObject.transform.GetChild(0)).gameObject.GetComponent<TextMesh>();
		}
		else
		{
			GameObject val = Object.Instantiate<GameObject>(GameObject.Find("Interface/Songs/Text"));
			val.transform.localPosition = new Vector3(0f, 2.6f, 0.01f);
			((Object)val).name = "MOP_Messager";
			((Renderer)val.GetComponent<MeshRenderer>()).materials[0].color = Color.white;
			message = val.GetComponent<TextMesh>();
			message.alignment = (TextAlignment)1;
			message.anchor = (TextAnchor)1;
			shadow = ((Component)val.transform.GetChild(0)).gameObject.GetComponent<TextMesh>();
			shadow.alignment = (TextAlignment)1;
			shadow.anchor = (TextAnchor)1;
			NewMessage("");
		}
		string text = "";
		if (!MOP.RulesAutoUpdate.GetValue() && !overrideUpdateCheck)
		{
			text = "<color=orange>[MOP] Rule files auto update is disabled.</color>";
		}
		if (RulesManager.Instance.UpdateChecked)
		{
			text = "[MOP] Update check has already been done.";
		}
		RemoteServer = GetSourceServer();
		if (string.IsNullOrEmpty(RemoteServer))
		{
			text = "[MOP] Connection error. Unable to reach the server. Either check your connection, or the server is down.";
		}
		if (text.Length > 0)
		{
			ModConsole.Log(text);
			GetAndReadRules();
		}
		else
		{
			((MonoBehaviour)this).StartCoroutine(DownloadAndUpdateRoutine());
		}
	}

	private IEnumerator DownloadAndUpdateRoutine()
	{
		MopData rulesInfo = MopSettings.Data;
		Mod[] array = ModLoader.LoadedMods.Where((Mod m) => !m.ID.ContainsAny("MSCLoader_", "MOP")).ToArray();
		ModConsole.Log("[MOP] Checking for new mods...");
		bool isUpdateTime = IsUpdateTime(rulesInfo);
		if (isUpdateTime)
		{
			ModConsole.Log("[MOP] Looking for updates...");
		}
		else
		{
			ModConsole.Log("[MOP] No updates required.");
		}
		List<string> previousMods = rulesInfo.LastModList;
		rulesInfo.LastModList = new List<string>();
		Mod[] array2 = array;
		foreach (Mod val in array2)
		{
			string modId = val.ID;
			rulesInfo.LastModList.Add(modId);
			string text = RemoteServer + "/" + modId + ".mopconfig";
			string text2 = MOP.ModConfigPath + "/" + modId + ".mopconfig";
			if ((previousMods.Contains(val.ID) && !isUpdateTime) || !IsFileOnServer(modId))
			{
				continue;
			}
			if (!overrideUpdateCheck)
			{
				if (serverContent == null)
				{
					GetServerContent();
				}
				DateTime fileWriteTime = GetFileWriteTime(text2);
				if (serverContent.First((ServerContentData t) => t.ID == modId).UpdateTime <= fileWriteTime)
				{
					ModConsole.Log("<color=orange>[MOP] Skipping " + modId + ", because local file and remote file are the same.</color>");
					continue;
				}
			}
			if (!RemoteFileExists(text))
			{
				ModConsole.LogError("[MOP] Rule file for mod doesn't exist!\nID: " + modId + "\nURL: " + text);
				continue;
			}
			fileDownloadCompleted = false;
			using (WebClient web = new WebClient())
			{
				ModConsole.Log("<color=yellow>[MOP] Downloading new rule file for " + val.Name + "...</color>");
				NewMessage("MOP: Downloading new rule file for " + val.Name + "...");
				web.Headers.Add("user-agent", "MOP/" + MOP.ModVersion + " MSCLoader " + ExceptionManager.GetSystemInfo());
				if (File.Exists(text2))
				{
					File.Delete(text2);
				}
				web.DownloadFileCompleted += DownloadFileCompleted;
				web.DownloadFileAsync(new Uri(text), text2);
				int waitTime = 0;
				while (!fileDownloadCompleted)
				{
					yield return (object)new WaitForSeconds(0.5f);
					waitTime++;
					if (waitTime > 60)
					{
						ModConsole.LogError("[MOP] Downloading failed. Skipping downloading.");
						NewMessage("MOP: Downloading failed. Skipping downloading.");
						GetAndReadRules();
						yield break;
					}
				}
			}
			ModConsole.Log("<color=green>[MOP] Downloading completed!</color>");
		}
		ModConsole.Log("[MOP] Updating rules completed.");
		if (isUpdateTime)
		{
			rulesInfo.LastTimeUpdate = DateTime.Now;
		}
		MopSettings.WriteData(rulesInfo);
		GetAndReadRules();
	}

	private void DownloadFileCompleted(object sender, AsyncCompletedEventArgs e)
	{
		fileDownloadCompleted = true;
	}

	private void GetAndReadRules()
	{
		overrideUpdateCheck = false;
		try
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(MOP.ModConfigPath);
			List<FileInfo> list = (from d in directoryInfo.GetFiles()
				where d.Name.EndsWith(".mopconfig") && !d.Name.StartsWith("._")
				select d).ToList();
			if (File.Exists(string.Format("{0}/{1}", directoryInfo, "Custom.txt")))
			{
				list.Add(new FileInfo(string.Format("{0}/{1}", directoryInfo, "Custom.txt")));
				ModConsole.Log("[MOP] User custom rule file found!");
			}
			if (list.Count == 0)
			{
				ModConsole.Log("[MOP] No rule files found.");
				NewMessage("");
				return;
			}
			ModConsole.Log(string.Format("[MOP] Found {0} rule file{1}!", list.Count, (list.Count > 1) ? "s" : ""));
			int num = 0;
			foreach (FileInfo file in list)
			{
				Mod val = ModLoader.LoadedMods.Find((Mod m) => m.ID == Path.GetFileNameWithoutExtension(file.Name));
				if (val == null && file.Name != "Custom.txt" && !loadAll)
				{
					num++;
					if (MOP.DeleteUnusedRules.GetValue())
					{
						File.Delete(file.FullName);
						ModConsole.Log("<color=yellow>[MOP] Rule file " + file.Name + " has been deleted, because corresponding mod is not present.</color>");
						num++;
					}
					else
					{
						ModConsole.Log("<color=yellow>[MOP] Skipped " + file.Name + " rule, because the corresponding mod is not present.</color>");
						RulesManager.Instance.UnusedRules.Add(file.Name);
					}
				}
				else
				{
					ModConsole.Log("[MOP] Loading " + file.Name + "...");
					if (serverContent != null && MOP.VerifyRuleFiles.GetValue() && file.Name != "Custom.txt" && serverContent.Find((ServerContentData m) => m.ID == Path.GetFileNameWithoutExtension(file.Name)) == null)
					{
						ModConsole.LogWarning("[MOP] Rule file " + file.Name + " has been skipped, because it couldn't be verified.");
						num++;
					}
					else
					{
						ReadRulesFromFile(val, file.FullName);
					}
				}
			}
			int num2 = list.Count - num;
			ModConsole.Log($"<color=green>[MOP] Loading {num2}/{list.Count} rule files done!</color>");
			if (num2 == 0)
			{
				NewMessage(string.Format("MOP: No rules have been loaded ({0} rule{1} skipped).", num, (num == 1) ? "" : "s"));
			}
			else
			{
				NewMessage(string.Format("MOP: Succesfully loaded {0} rule file{1}! {2}", num2, (num2 == 1) ? "" : "s", (num > 0) ? string.Format("({0} rule{1} skipped)", num, (num == 1) ? "" : "s") : ""));
			}
		}
		catch (Exception ex)
		{
			ExceptionManager.New(ex, isCritical: false, "RULE_FILES_READ_ERROR");
		}
	}

	private bool RemoteFileExists(string url)
	{
		try
		{
			HttpWebRequest obj = WebRequest.Create(url) as HttpWebRequest;
			obj.Method = "HEAD";
			HttpWebResponse obj2 = obj.GetResponse() as HttpWebResponse;
			string text = obj2.ResponseUri.ToString();
			obj2.Close();
			return obj2.StatusCode == HttpStatusCode.OK && text != "http://athlon.kkmr.pl/404.html";
		}
		catch
		{
			return false;
		}
	}

	private bool IsFileOnServer(string modId)
	{
		if (serverContent == null)
		{
			GetServerContent();
		}
		return serverContent.Where((ServerContentData t) => t.ID == modId).ToArray().Length != 0;
	}

	private bool IsUpdateTime(MopData rulesInfo)
	{
		if (RulesManager.Instance.UpdateChecked)
		{
			return false;
		}
		RulesManager.Instance.UpdateChecked = true;
		int num = MopSettings.GetRuleFilesUpdateDaysFrequency() * 24;
		DateTime dateTime = rulesInfo.LastTimeUpdate.AddHours(num);
		return DateTime.Now > dateTime;
	}

	private void GetServerContent()
	{
		try
		{
			if (serverContent == null)
			{
				WebClient webClient = new WebClient();
				webClient.Headers.Add("user-agent", "MOP/" + MOP.ModVersion + " " + ExceptionManager.GetSystemInfo());
				string[] array = webClient.DownloadString(new Uri(RemoteServer + "/servercontent.mop")).Split(new char[1] { '\n' });
				serverContent = new List<ServerContentData>();
				for (int i = 0; i < array.Length; i++)
				{
					serverContent.Add(new ServerContentData(array[i]));
				}
				webClient.Dispose();
			}
		}
		catch (Exception ex)
		{
			ExceptionManager.New(ex, isCritical: false, "SERVER_CONTENT_DOWNLOAD_ERROR");
			ModUI.ShowCustomMessage(failureMessage, "MOP - Server Content Error", (MsgBoxBtn[])(object)new MsgBoxBtn[2]
			{
				ModUI.CreateMessageBoxBtn("OK", (Action)null, false),
				ModUI.CreateMessageBoxBtn("OPEN WEBSITE", (Action)OpenManualRuleFilesWebsite, false)
			}, (MsgBoxBtn[])(object)new MsgBoxBtn[0]);
		}
	}

	private void OpenManualRuleFilesWebsite()
	{
		Process.Start("http://athlon.kkmr.pl/mop");
	}

	private DateTime GetFileWriteTime(string filename)
	{
		return File.GetLastWriteTime(filename);
	}

	private void ReadRulesFromFile(Mod mod, string rulePath)
	{
		//IL_05d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0608: Unknown result type (might be due to invalid IL or missing references)
		//IL_060a: Unknown result type (might be due to invalid IL or missing references)
		//IL_060c: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			string[] array = (from s in File.ReadAllLines(rulePath)
				where s.Length > 0 && !s.StartsWith("##")
				select s).ToArray();
			string fileName = Path.GetFileName(rulePath);
			int num = (from s in File.ReadAllLines(rulePath)
				where s.StartsWith("##")
				select s).ToArray().Length;
			int num2 = 0;
			string[] array2 = array;
			foreach (string text in array2)
			{
				num++;
				num2++;
				string[] array3 = text.Split(new char[1] { ':' });
				string text2 = array3[0];
				string[] array4 = new string[0];
				if (array3.Length > 1)
				{
					if (array3[1].Contains("\""))
					{
						if (array3[1].Count((char f) => f == '"') % 2 != 0)
						{
							ModConsole.LogError($"[MOP] Quote hasn't been closed properly: {text} in rule file {fileName}:{num}.");
							continue;
						}
						string text3 = Regex.Match(array3[1], "\"[^\"]*\"").Value.Replace(" ", "%20").Replace("\"", "");
						text3 += array3[1].Split(new char[1] { '"' })[2].Replace("\"", "");
						array3[1] = text3;
					}
					array4 = array3[1].Trim().Split(new char[1] { ' ' });
					for (int j = 0; j < array4.Length; j++)
					{
						array4[j] = array4[j].Replace("%20", " ");
					}
				}
				if (array4.Length != 0 && array4.ContainsAny(illegalValues))
				{
					throw new ArgumentException("[MOP] Illegal object: " + array4[0] + " in rule file " + fileName + ".");
				}
				switch (text2)
				{
				default:
					ModConsole.LogError($"[MOP] Unrecognized flag '{text2}' in {fileName}:{num}.");
					break;
				case "ignore":
				{
					bool totalIgnore = false;
					if (array4.Length > 1)
					{
						if (!(array4[array4.Length - 1].ToLower() == "fullignore"))
						{
							RulesManager.Instance.AddRule(new IgnoreRuleAtPlace(mod, fileName, array4[0], array4[1]));
							break;
						}
						totalIgnore = true;
					}
					RulesManager.Instance.AddRule(new IgnoreRule(mod, fileName, array4[0], totalIgnore));
					break;
				}
				case "ignore_full":
					ObsoleteWarning(text2, fileName, num, text, "ignore: <object_name> fullIgnore");
					RulesManager.Instance.AddRule(new IgnoreRule(mod, fileName, array4[0], TotalIgnore: true));
					break;
				case "toggle":
				{
					ToggleModes toggleMode = ToggleModes.Simple;
					if (array4.Length > 1)
					{
						switch (array4[1])
						{
						default:
							ModConsole.LogError($"[MOP] Unrecognized method '{array4[1]}' in {fileName}:{num}.");
							break;
						case "renderer":
							toggleMode = ToggleModes.Renderer;
							break;
						case "item":
							toggleMode = ToggleModes.Item;
							break;
						case "vehicle":
							toggleMode = ToggleModes.Vehicle;
							break;
						case "vehicle_physics":
							toggleMode = ToggleModes.VehiclePhysics;
							break;
						}
					}
					RulesManager.Instance.AddRule(new ToggleRule(mod, fileName, array4[0], toggleMode));
					break;
				}
				case "change_parent":
					if (array4.Length != 2)
					{
						throw new ArgumentException("Incorrect use of change_parent. Usage: ObjectName NewParentName");
					}
					RulesManager.Instance.AddRule(new ChangeParentRule(mod, fileName, array4[0], array4[1]));
					break;
				case "satsuma_ignore_renderer":
					RulesManager.Instance.SpecialRules.SatsumaIgnoreRenderers = true;
					break;
				case "dont_destroy_empty_beer_bottles":
					ObsoleteWarning(text2, fileName, num, text, "dont_destroy_empty_bottles");
					RulesManager.Instance.SpecialRules.DontDestroyEmptyBeerBottles = true;
					break;
				case "dont_destroy_empty_bottles":
					RulesManager.Instance.SpecialRules.DontDestroyEmptyBeerBottles = true;
					break;
				case "sector":
				{
					Vector3 position = StringToVector3(array4[0]);
					Vector3 scale = StringToVector3(array4[1]);
					Vector3 rotation = StringToVector3(array4[2]);
					string[] whitelist = GetWhitelist(array4);
					RulesManager.Instance.AddRule(new NewSector(mod, fileName, position, scale, rotation, whitelist));
					break;
				}
				case "min_ver":
					if (!(fileName == "Custom.txt"))
					{
						if (num2 != 1)
						{
							ModConsole.Log("\n=================================\n\n<color=cyan>[MOP] Flag '" + text2 + "' must be first in the order!\n\nFile: " + fileName + "\n" + $"Line: {num}\n" + "You can ignore that message.</color>");
						}
						int[] versionFromString = GetVersionFromString(array4[0]);
						int[] versionFromString2 = GetVersionFromString(MOP.ModVersionShort);
						if (IsOutdated(versionFromString2, versionFromString))
						{
							ModConsole.LogError("[MOP] Rule file " + fileName + " is for the newer version of MOP. Please update MOP right now!\n\n" + $"Your MOP version: {versionFromString2[0]}.{versionFromString2[1]}.{versionFromString2[2]}\n" + $"Required version: {versionFromString[0]}.{versionFromString[1]}.{versionFromString[2]}");
							return;
						}
					}
					break;
				case "skip_fury_collider_fix":
					RulesManager.Instance.SpecialRules.SkipFuryColliderFix = true;
					break;
				case "no_lod":
					RulesManager.Instance.AddRule(new NoLod(mod, fileName, array4[0]));
					break;
				case "ignore_mod_vehicles":
					if (fileName != "Custom.txt")
					{
						ModConsole.LogError("[MOP] Flag: " + text2 + " is only allowed to be used in custom rule file.");
					}
					else
					{
						RulesManager.Instance.SpecialRules.IgnoreModVehicles = true;
					}
					break;
				case "toggle_all_vehicles_physics_only":
					if (fileName != "Custom.txt")
					{
						ModConsole.LogError("[MOP] Flag: " + text2 + " is only allowed to be used in custom rule file.");
					}
					else
					{
						RulesManager.Instance.SpecialRules.ToggleAllVehiclesPhysicsOnly = true;
					}
					break;
				case "no_lods":
					if (fileName != "Custom.txt")
					{
						ModConsole.LogError("[MOP] Flag: " + text2 + " is only allowed to be used in custom rule file.");
					}
					else
					{
						RulesManager.Instance.SpecialRules.NoLods = true;
					}
					break;
				}
			}
		}
		catch (Exception ex)
		{
			ModConsole.LogError("[MOP] Error loading rule " + Path.GetFileName(rulePath) + ": " + ex.Message + ".");
			NewMessage("<color=red>MOP: Error loading rule :(");
		}
	}

	private void NewMessage(string value)
	{
		string text = "<color=yellow>" + value + "</color>";
		if (!string.IsNullOrEmpty(""))
		{
			if (!string.IsNullOrEmpty(value))
			{
				text += "\n";
			}
			text = text + "<color=magenta>MOP " + MOP.ModVersion.Replace("_", " ").Replace("-", " ") + "</color>";
		}
		message.text = text;
		shadow.text = text;
	}

	private Vector3 StringToVector3(string s)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			string[] array = s.Split(new char[1] { ',' });
			float num = float.Parse(array[0]);
			float num2 = float.Parse(array[1]);
			float num3 = float.Parse(array[2]);
			return new Vector3(num, num2, num3);
		}
		catch
		{
			ModConsole.LogError("[MOP] Incorrect vector format! Refer to MOP wiki.");
			return Vector3.zero;
		}
	}

	private string[] GetWhitelist(string[] s)
	{
		try
		{
			int num = s.Length;
			List<string> list = new List<string>();
			for (int i = 3; i < num; i++)
			{
				list.Add(s[i]);
			}
			return list.ToArray();
		}
		catch
		{
			return new string[0];
		}
	}

	private void ObsoleteWarning(string flag, string fileName, int lines, string content, string alternative)
	{
		ModConsole.Log("\n=================================\n\n<color=cyan>[MOP] Flag '" + flag + "' is obsolete.\nPlease use '" + alternative + "' instead!\n\nFile: " + fileName + "\n" + $"Line: {lines}\n" + "Context: " + content + "\n\nYou can ignore that message.</color>");
	}

	private void WrongArgumentWarning(string reason, string fileName, int lines, string content)
	{
		ModConsole.Log("\n=================================\n\n<color=cyan>[MOP] " + reason + ".\n\nFile: " + fileName + "\n" + $"Line: {lines}\n" + "Context: " + content + "\n\nYou can ignore that message.</color>");
	}

	private int[] GetVersionFromString(string s)
	{
		int[] array = new int[3];
		string[] array2 = s.Split(new char[1] { '.' });
		for (int i = 0; i < array2.Length; i++)
		{
			if (int.TryParse(array2[i], out var result))
			{
				array[i] = result;
			}
			else
			{
				array[i] = 0;
			}
		}
		return array;
	}

	private bool IsOutdated(int[] mopVersion, int[] minimalVersion)
	{
		bool[] array = new bool[mopVersion.Length];
		for (int i = 0; i < mopVersion.Length; i++)
		{
			if (i == 0)
			{
				if (mopVersion[i] < minimalVersion[i])
				{
					return true;
				}
				if (mopVersion[i] > minimalVersion[i])
				{
					return false;
				}
			}
			else if (array[i - 1] && mopVersion[i] < minimalVersion[i])
			{
				return true;
			}
			array[i] = mopVersion[i] == minimalVersion[i];
		}
		return false;
	}

	private string GetSourceServer()
	{
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		string name = executingAssembly.GetManifestResourceNames().SingleOrDefault((string str) => str.EndsWith("sources.json"));
		Stream manifestResourceStream = executingAssembly.GetManifestResourceStream(name);
		StreamReader streamReader = new StreamReader(manifestResourceStream);
		try
		{
			string[] sources = JsonConvert.DeserializeObject<ServerSources>(streamReader.ReadToEnd()).Sources;
			foreach (string text in sources)
			{
				if (IsServerOnline(text))
				{
					ModConsole.Log("[MOP] Using server: " + text);
					return text;
				}
			}
		}
		catch (Exception ex)
		{
			ExceptionManager.New(ex, isCritical: true, "NO_SERVER_FOUND");
			streamReader.Close();
			manifestResourceStream.Close();
		}
		return "";
	}

	private bool IsServerOnline(string url)
	{
		try
		{
			HttpWebRequest obj = (HttpWebRequest)WebRequest.Create(url + "/servercontent.mop");
			obj.Timeout = 3000;
			obj.AllowAutoRedirect = false;
			obj.Method = "HEAD";
			using (HttpWebResponse httpWebResponse = obj.GetResponse() as HttpWebResponse)
			{
			return httpWebResponse.StatusCode == HttpStatusCode.OK;
			}
		}
		catch
		{
			return false;
		}
	}
}
}
