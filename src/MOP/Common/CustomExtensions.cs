using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MOP.Common
{
internal static class CustomExtensions
{
	public static bool ContainsAny(this string lookIn, params string[] lookFor)
	{
		for (int i = 0; i < lookFor.Length; i++)
		{
			if (lookIn.Contains(lookFor[i]))
			{
				return true;
			}
		}
		return false;
	}

	public static bool ContainsAny(this string lookIn, List<string> lookFor)
	{
		for (int i = 0; i < lookFor.Count; i++)
		{
			if (lookIn.Contains(lookFor[i]))
			{
				return true;
			}
		}
		return false;
	}

	public static bool ContainsAny(this string[] lookIn, params string[] lookFor)
	{
		for (int i = 0; i < lookFor.Length; i++)
		{
			if (lookIn.Contains(lookFor[i]))
			{
				return true;
			}
		}
		return false;
	}

	public static bool EqualsAny(this string lookIn, params string[] lookFor)
	{
		for (int i = 0; i < lookFor.Length; i++)
		{
			if (lookIn == lookFor[i])
			{
				return true;
			}
		}
		return false;
	}

	public static Component GetComponentByName(this GameObject gm, string name)
	{
		Component[] components = gm.GetComponents(typeof(Component));
		for (int i = 0; i < components.Length; i++)
		{
			if (((object)components[i]).GetType().Name == name)
			{
				return components[i];
			}
		}
		return null;
	}

	public static Transform FindRecursive(this Transform obj, string name)
	{
		Transform[] componentsInChildren = ((Component)obj).GetComponentsInChildren<Transform>();
		foreach (Transform val in componentsInChildren)
		{
			if (((Object)val).name == name)
			{
				return val;
			}
		}
		return null;
	}

	public static bool HasFlag(this Enum variable, Enum value)
	{
		if ((object)variable.GetType() != value.GetType())
		{
			throw new ArgumentException("The checked flag is not from the same type as the checked variable.");
		}
		Convert.ToUInt64(value);
		ulong num = Convert.ToUInt64(value);
		return (Convert.ToUInt64(variable) & num) == num;
	}

	public static string Path(this Transform transform)
	{
		if ((Object)(object)transform == (Object)null)
		{
			return "null";
		}
		string text = ((Object)transform).name;
		while ((Object)(object)transform.parent != (Object)null)
		{
			transform = transform.parent;
			text = ((Object)transform).name + "/" + text;
		}
		return text;
	}

	public static string Path(this GameObject gameObject)
	{
		if ((Object)(object)gameObject == (Object)null)
		{
			return "null";
		}
		return gameObject.transform.Path();
	}
}
}
