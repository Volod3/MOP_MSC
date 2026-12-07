using System;
using System.Collections.Generic;
using System.Linq;
using MOP.Common.Enumerations;
using MOP.Common.Interfaces;
using MOP.Rules;
using MOP.Rules.Types;
using MOP.WorldObjects;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MOP.Managers
{
internal class WorldObjectManager : IManager<GenericObject>
{
	private static WorldObjectManager instance;

	private readonly List<GenericObject> worldObjects;

	public static WorldObjectManager Instance => instance;

	public GenericObject this[int index] => worldObjects[index];

	public int Count => worldObjects.Count;

	public List<GenericObject> GetAll => worldObjects;

	public int EnabledCount
	{
		get
		{
			int num = 0;
			foreach (GenericObject item in GetAll)
			{
				if (item.GameObject.activeSelf)
				{
					num++;
				}
			}
			return num;
		}
	}

	public WorldObjectManager()
	{
		instance = this;
		worldObjects = new List<GenericObject>();
	}

	public GenericObject Add(string gameObjectName, DisableOn disableOn, int distance = 200, ToggleModes toggleMode = ToggleModes.Simple, bool silent = false)
	{
		IgnoreRule ignoreRule = RulesManager.Instance.GetList<IgnoreRule>().Find((IgnoreRule f) => f.ObjectName == gameObjectName);
		if (ignoreRule != null)
		{
			if (ignoreRule.TotalIgnore)
			{
				return null;
			}
			toggleMode = ToggleModes.Renderer;
		}
		GameObject val = GameObject.Find(gameObjectName);
		if ((Object)(object)val == (Object)null)
		{
			val = Resources.FindObjectsOfTypeAll<GameObject>().FirstOrDefault((GameObject g) => ((Object)g).name == gameObjectName);
		}
		if (!(val != null))
		{
			if (!silent)
			{
				throw new Exception("WorldObjectManager: Couldn't find gameObjectName: \"" + gameObjectName + "\".");
			}
			return null;
		}
		return Add(val, disableOn, distance, toggleMode);
	}

	public GenericObject Add(GameObject gameObject, DisableOn disableOn, int distance = 200, ToggleModes toggleMode = ToggleModes.Simple)
	{
		if (!(gameObject != null))
		{
			throw new NullReferenceException("WorldObjectManager: gameObject is null.");
		}
		IgnoreRule ignoreRule = RulesManager.Instance.GetList<IgnoreRule>().Find((IgnoreRule f) => f.ObjectName == ((Object)gameObject).name);
		if (ignoreRule != null)
		{
			if (ignoreRule.TotalIgnore)
			{
				return null;
			}
			toggleMode = ToggleModes.Renderer;
		}
		GenericObject created;
		switch (toggleMode)
		{
			case ToggleModes.Simple: created = new SimpleObjectToggle(gameObject, disableOn, distance); break;
			case ToggleModes.Renderer: created = new RendererToggle(gameObject, disableOn, distance); break;
			case ToggleModes.MultipleRenderers: created = new MultipleRenderersToggle(gameObject, disableOn, distance); break;
			default: throw new NotImplementedException("Toggle mode: " + toggleMode + " is not supported by WorldObjectManager!");
		}
		return Add(created);
	}

	public GenericObject Add(GenericObject generic)
	{
		worldObjects.Add(generic);
		return generic;
	}

	public void Remove(GenericObject worldObject)
	{
		worldObjects.Remove(worldObject);
	}

	public GameObject Get(string name)
	{
		return worldObjects.FirstOrDefault((GenericObject g) => g.GetName() == name)?.GameObject;
	}

	public void RemoveAt(int index)
	{
		worldObjects.RemoveAt(index);
	}
}
}
