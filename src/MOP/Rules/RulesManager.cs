using System;
using System.Collections.Generic;
using System.IO;
using MOP.Rules.Configuration;
using MOP.Rules.Types;
using MSCLoader;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MOP.Rules
{
internal class RulesManager
{
	private static RulesManager instance;

	public SpecialRules SpecialRules;

	public bool LoadRules = true;

	public bool UpdateChecked;

	public List<string> UnusedRules;

	public static RulesManager Instance => instance;

	public List<Rule> Rules { get; private set; }

	public RulesManager(bool overrideUpdateCheck = false)
	{
		instance = this;
		WipeAll(overrideUpdateCheck);
	}

	public void ResetLists()
	{
		Rules = new List<Rule>();
		SpecialRules = default(SpecialRules);
		UnusedRules = new List<string>();
	}

	public void WipeAll(bool overrideUpdateCheck, bool loadAll = false)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		ResetLists();
		GameObject val = GameObject.Find("MOP_RuleFilesLoader");
		if ((Object)(object)val != (Object)null)
		{
			Object.Destroy((Object)(object)val);
		}
		new GameObject("MOP_RuleFilesLoader").AddComponent<Loader>().Initialize(overrideUpdateCheck, loadAll);
	}

	public static void DeleteUnused()
	{
		if (Instance.UnusedRules.Count == 0)
		{
			ModUI.ShowMessage("No unused rule files found.", "MOP");
		}
		else
		{
			ModUI.ShowYesNoMessage(string.Format("Are you sure you want to delete <color=yellow>{0}</color> unused rule file{1}?", Instance.UnusedRules.Count, (Instance.UnusedRules.Count == 1) ? "" : "s"), "MOP", (Action)DoDeleteUnused);
		}
	}

	private static void DoDeleteUnused()
	{
		foreach (string unusedRule in Instance.UnusedRules)
		{
			string text = Path.Combine(MOP.ModConfigPath, unusedRule).Replace('\\', '/');
			if (File.Exists(text))
			{
				File.Delete(text);
				Instance.UnusedRules.Remove(unusedRule);
			}
			else
			{
				ModConsole.LogError("[MOP] Can't find path to file: " + text);
			}
		}
	}

	public bool IsObjectInIgnoreList(GameObject gm)
	{
		return GetList<IgnoreRule>().Find((IgnoreRule g) => g.ObjectName == ((Object)gm).name) != null;
	}

	public void AddRule(Rule rule)
	{
		Rules.Add(rule);
	}

	public List<Rule> GetList()
	{
		return Rules;
	}

	public List<T> GetList<T>() where T : class
	{
		List<T> list = new List<T>();
		foreach (Rule rule in Rules)
		{
			if ((!(rule.Filename != "Custom.txt") || !rule.Mod.isDisabled) && (object)rule.GetType() == typeof(T))
			{
				list.Add(rule as T);
			}
		}
		return list;
	}
}
}
