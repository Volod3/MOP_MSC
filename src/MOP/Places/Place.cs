using System.Collections.Generic;
using System.Linq;
using MOP.Common;
using MOP.Rules;
using MOP.Rules.Types;
using MSCLoader;
using UnityEngine;
using MOP.FSM.Actions;

namespace MOP.Places
{
internal class Place
{
	private readonly GameObject gameObject;

	private readonly float toggleDistance;

	internal List<string> GameObjectBlackList;

	internal List<Transform> DisableableChilds;

	internal List<PlayMakerFSM> PlayMakers;

	internal List<Light> LightSources;

	protected bool isActive = true;

	internal GameObject ThisGameObject => gameObject;

	protected internal Transform transform => gameObject.transform;

	public bool IsActive => isActive;

	public Place(string placeName, float distance = 200f)
	{
		gameObject = GameObject.Find(placeName);
		if ((Object)(object)gameObject == (Object)null)
		{
			ModConsole.LogError("[MOP] Place " + placeName + " not found!");
			return;
		}
		toggleDistance = distance;
		GameObjectBlackList = new List<string>();
		PlayMakers = new List<PlayMakerFSM>();
		LightSources = new List<Light>();
		IgnoreRuleAtPlace[] array = (from r in RulesManager.Instance.GetList<IgnoreRuleAtPlace>()
			where r.Place == placeName
			select r).ToArray();
		if (array.Length != 0)
		{
			IgnoreRuleAtPlace[] array2 = array;
			foreach (IgnoreRuleAtPlace ignoreRuleAtPlace in array2)
			{
				GameObjectBlackList.Add(ignoreRuleAtPlace.ObjectName);
			}
		}
	}

	public virtual void ToggleActive(bool enabled)
	{
		if (isActive == enabled)
		{
			return;
		}
		isActive = enabled;
		for (int i = 0; i < DisableableChilds.Count; i++)
		{
			if (!((Object)(object)DisableableChilds[i] == (Object)null))
			{
				((Component)DisableableChilds[i]).gameObject.SetActive(enabled);
			}
		}
		if (PlayMakers.Count > 0)
		{
			for (int j = 0; j < PlayMakers.Count; j++)
			{
				if (!((Object)(object)PlayMakers[j] == (Object)null))
				{
					((Behaviour)PlayMakers[j]).enabled = enabled;
				}
			}
		}
		if (LightSources.Count > 0 && FsmManager.ShadowsHouse)
		{
			for (int k = 0; k < LightSources.Count; k++)
			{
				LightSources[k].shadows = (LightShadows)(enabled ? 1 : 0);
			}
		}
	}

	internal List<Transform> GetDisableableChilds()
	{
		return (from trans in gameObject.GetComponentsInChildren<Transform>(true)
			where !((Object)((Component)trans).gameObject).name.ContainsAny(GameObjectBlackList)
			select trans).ToList();
	}

	public string GetName()
	{
		return ((Object)gameObject).name;
	}

	public float GetToggleDistance()
	{
		return toggleDistance;
	}

	internal void Compress()
	{
		List<Transform> list = new List<Transform>();
		foreach (Transform disableableChild in DisableableChilds)
		{
			Transform val = disableableChild;
			try
			{
				while ((Object)(object)val.parent != (Object)null)
				{
					if (DisableableChilds.Contains(val.parent))
					{
						list.Add(disableableChild);
					}
					val = val.parent;
				}
			}
			catch
			{
				ModConsole.LogError(val.Path());
			}
		}
		foreach (Transform item in list)
		{
			DisableableChilds.Remove(item);
		}
	}

	internal List<Light> GetLightSources()
	{
		return (from g in Resources.FindObjectsOfTypeAll<GameObject>()
			where (Object)(object)g.transform.root == (Object)(object)gameObject.transform && ((Object)g).name.StartsWith("Light") && (g.GetComponent<Light>() != null)
			select g.GetComponent<Light>()).ToList();
	}
}
}
