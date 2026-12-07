using MOP.Items;
using MSCLoader;
using UnityEngine;

namespace MOP.Common
{
internal static class CompatibilityManager
{
	private static readonly Vector3 AdvancedBackpackPosition = new Vector3(630f, 10f, 1140f);

	private const int AdvancedBackpackDistance = 30;

	private static readonly string[] incompatibleMods = new string[5] { "KruFPS", "ImproveFPS", "OptimizeMSC", "ZZDisableAll", "DisableAll" };

	private static bool CarryMore { get; set; }

	private static bool AdvancedBackpack { get; set; }

	private static bool wreckMPFound;

	private static float nextWreckMPCheck;

	// Ліниве визначення: WreckMP може з'явитись ПІСЛЯ ініціалізації MOP, тому перевіряємо повторно (раз на 5 с, поки не знайдено).
	public static bool IsWreckMP
	{
		get
		{
			if (!wreckMPFound && Time.realtimeSinceStartup >= nextWreckMPCheck)
			{
				nextWreckMPCheck = Time.realtimeSinceStartup + 5f;
				wreckMPFound = DetectWreckMP();
				if (wreckMPFound) ModConsole.Log("[MOP] WreckMP detected - multiplayer-safe mode enabled");
			}
			return wreckMPFound;
		}
	}

	public static void RefreshWreckMP()
	{
		nextWreckMPCheck = 0f;
		bool b = IsWreckMP;
	}

	private static bool DetectWreckMP()
	{
		try
		{
			if (FindMod("WreckMP") != null) return true;
			foreach (System.Reflection.Assembly a in System.AppDomain.CurrentDomain.GetAssemblies())
			{
				string n = a.GetName().Name;
				// Саме WreckMP: бібліотека WreckMP_Ref лежить у модах і в одиночній грі
				if (n == "WreckMP") return true;
			}
			if (GameObject.Find("WreckMPManager") != null || GameObject.Find("WreckMP") != null) return true;
		}
		catch (System.Exception) { }
		return false;
	}

	public static bool IsMySummerCar => Application.productName == "My Summer Car";

	// Заміна застарілого ModLoader.GetMod (Proloader BS). Шукає мод за ID серед завантажених.
	public static Mod FindMod(string id)
	{
		try
		{
			object list = null;
			System.Type t = typeof(ModLoader);
			System.Reflection.BindingFlags bf = System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
			System.Reflection.PropertyInfo p = t.GetProperty("LoadedMods", bf);
			if (p != null) list = p.GetValue(null, null);
			else
			{
				System.Reflection.FieldInfo f = t.GetField("LoadedMods", bf);
				if (f != null) list = f.GetValue(null);
			}
			System.Collections.IEnumerable en = list as System.Collections.IEnumerable;
			if (en != null)
			{
				foreach (object o in en)
				{
					Mod m = o as Mod;
					if (m != null && m.ID == id) return m;
				}
			}
		}
		catch (System.Exception) { }
		return null;
	}

	public static void Initialize()
	{
		CarryMore = FindMod("CarryMore") != null;
		AdvancedBackpack = FindMod("AdvancedBackpack") != null;
		RefreshWreckMP();
	}

	public static bool IsInBackpack(ItemBehaviour behaviour)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (CarryMore)
		{
			return ((Component)behaviour).transform.position.y < -900f;
		}
		if (AdvancedBackpack)
		{
			return Vector3.Distance(((Component)behaviour).transform.position, AdvancedBackpackPosition) < 30f;
		}
		return false;
	}

	public static bool IsConfilctingModPresent(out string conflictingModName)
	{
		string[] array = incompatibleMods;
		foreach (string text in array)
		{
			if (FindMod(text) != null)
			{
				conflictingModName = FindMod(text).Name;
				return true;
			}
		}
		conflictingModName = "";
		return false;
	}

	public static bool IsMSCLoader()
	{
		return (Object)(object)GameObject.Find("MSCLoader Canvas menu") != (Object)null;
	}

	public static bool IsModLoaderPro()
	{
		return (Object)(object)GameObject.Find("MSCLoader Canvas menu") == (Object)null;
	}
}
}
