using System;
using System.Collections.Generic;
using System.Linq;
using MOP.Common;
using MOP.Common.Enumerations;
using MOP.Common.Interfaces;
using MOP.Rules;
using MOP.Rules.Types;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MOP.Managers
{
internal class SectorManager : MonoBehaviour, IManager<Sector>
{
	private static SectorManager instance;

	private List<GameObject> objectsToDisable;

	private List<Sector> sectors;

	private List<Sector> activeSectors;

	private readonly string[] qualityModeIgnore = new string[6] { "RadioMast", "Tile", "LakeNice", "BUSHES", "PierHome", "TREES" };

	private const int FramesWaitOnSectorEnter = 15;

	// Скільки метрів гравець має бути ПОЗА сектором, щоб примусово його скинути (захист від "залиплих" секторів).
	private const float StaleSectorMargin = 1f;

	// Наскільки гравець має бути ВСЕРЕДИНІ сектора, щоб додати його без події OnTriggerEnter.
	private const float EnterSectorMargin = 0.25f;

	public static SectorManager Instance => instance;

	public GameObject PlayerCheck { get; private set; }

	public int Count => sectors.Count;

	public List<Sector> GetAll => sectors;

	public int EnabledCount => activeSectors.Count;

	public SectorManager()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_041f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0433: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_055a: Unknown result type (might be due to invalid IL or missing references)
		//IL_056e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0634: Unknown result type (might be due to invalid IL or missing references)
		//IL_0648: Unknown result type (might be due to invalid IL or missing references)
		//IL_0695: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0724: Unknown result type (might be due to invalid IL or missing references)
		//IL_0738: Unknown result type (might be due to invalid IL or missing references)
		//IL_075a: Unknown result type (might be due to invalid IL or missing references)
		//IL_076e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0782: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_083a: Unknown result type (might be due to invalid IL or missing references)
		//IL_084e: Unknown result type (might be due to invalid IL or missing references)
		instance = this;
		ModConsole.Log("[MOP] Loading sectors...");
		PlayerCheck = new GameObject("MOP_PlayerCheck");
		PlayerCheck.layer = 20;
		PlayerCheck.transform.parent = GameObject.Find("PLAYER").transform;
		PlayerCheck.transform.localPosition = Vector3.zero;
		BoxCollider obj2 = PlayerCheck.AddComponent<BoxCollider>();
		((Collider)obj2).isTrigger = true;
		obj2.size = new Vector3(0.1f, 1f, 0.1f);
		Rigidbody obj3 = PlayerCheck.AddComponent<Rigidbody>();
		obj3.useGravity = false;
		obj3.isKinematic = true;
		activeSectors = new List<Sector>();
		objectsToDisable = new List<GameObject>
		{
			GameObject.Find("ELEC_POLES"),
			GameObject.Find("ELEC_POLES_COLL"),
			GameObject.Find("TREES_MEDIUM3"),
			GameObject.Find("TREES_SMALL1"),
			GameObject.Find("TREES1_COLL"),
			GameObject.Find("TREES2_COLL"),
			GameObject.Find("TREES3_COLL"),
			GameObject.Find("BUSHES3"),
			GameObject.Find("BUSHES6"),
			GameObject.Find("BUSHES7"),
			GameObject.Find("BusStop"),
			GameObject.Find("BusStop 1"),
			GameObject.Find("MachineHall"),
			GameObject.Find("YARD/UNCLE/Shed"),
			GameObject.Find("YARD/UNCLE/Greenhouse"),
			GameObject.Find("YARD/UNCLE/LOD"),
			GameObject.Find("YARD/UNCLE/Home"),
			GameObject.Find("YARD/UNCLE/Building"),
			GameObject.Find("MAP/PierHome"),
			GameObject.Find("MAP/MESH/FOLIAGE/LAKE_VEGETATION"),
			GameObject.Find("MAP/RadioMast")
		};
		GameObject val = GameObject.Find("MAP/LakeSimple/Tile");
		if ((Object)(object)val != (Object)null)
		{
			objectsToDisable.Add(val);
		}
		GameObject val2 = GameObject.Find("MAP/LakeNice");
		if ((Object)(object)val2 != (Object)null)
		{
			objectsToDisable.Add(val2);
		}
		sectors = new List<Sector>();
		if (RulesManager.Instance.GetList<IgnoreRule>().Count > 0)
		{
			List<GameObject> list = new List<GameObject>();
			foreach (GameObject obj in objectsToDisable)
			{
				try
				{
					if (!((Object)(object)obj == (Object)null) && !RulesManager.Instance.GetList<IgnoreRule>().Any((IgnoreRule f) => f.ObjectName == ((Object)obj).name))
					{
						list.Add(obj);
					}
				}
				catch (Exception ex)
				{
					ExceptionManager.New(ex, isCritical: false, "SECTOR_RULES_LOAD_ERROR");
				}
			}
			objectsToDisable = list;
		}
		if (MopSettings.Mode == PerformanceMode.Performance)
		{
			CreateNewSector(new Vector3(-16.77627f, -0.5062422f, 1.559867f), new Vector3(5f, 5f, 9f), 1500, "PierHome");
		}
		else
		{
			CreateNewSector(new Vector3(-16.77627f, -0.5062422f, 1.559867f), new Vector3(5f, 5f, 9f), 1500, "PierHome", "Tile", "LakeNice", "TREES_MEDIUM3", "BUSHES3", "BUSHES6", "RadioMast");
		}
		CreateNewSector(new Vector3(-1547.4f, 4f, 1183.35f), new Vector3(9.6f, 5f, 5.5f), new Vector3(0f, 328f, 0f), 500, "StreetLights", "HUMANS", "TRAFFIC", "NPC_CARS", "PERAJARVI", "TrafficSigns", "StreetLights", "ELEC_POLES", "TREES_SMALL1", "BusStop", "BUSHES3");
		CreateNewSector(new Vector3(-1551.7f, 4f, 1185.8f), new Vector3(4.7f, 5f, 3.3f), new Vector3(0f, 328f, 0f), 50, "StreetLights", "HUMANS", "TRAFFIC", "NPC_CARS", "PERAJARVI", "TrafficSigns", "StreetLights", "ELEC_POLES", "TREES_SMALL1");
		CreateNewSector(new Vector3(1562.49f, 4.8f, 733.8835f), new Vector3(15f, 5f, 20f), new Vector3(0f, 335f, 0f), 500, "TRAFFIC", "ELEC_POLES", "Buildings", "HUMANS", "TrafficSigns", "StreetLights", "TREES_MEDIUM3", "BUSHES6");
		CreateNewSector(new Vector3(54.7f, -0.5062422f, -73.9f), new Vector3(6f, 5f, 5.2f), 1500, "YARD", "MachineHall", "BUSHES3", "BUSHES6", "TREES_SMALL1");
		CreateNewSector(new Vector3(-7.2f, -0.5062422f, 9.9f), new Vector3(11f, 5f, 9.5f), 1500, "PierHome", "TREES_SMALL1", "BUSHES7", "Building", "RadioMast");
		CreateNewSector(new Vector3(-12.5f, -0.5062422f, 1.2f), new Vector3(3f, 5f, 8f), 300, "PierHome", "TREES_SMALL1", "Building");
		CreateNewSector(new Vector3(-13.4f, -0.5062422f, 6.4f), new Vector3(1.4f, 5f, 1.7f), 100, "PierHome");
		CreateNewSector(new Vector3(-655f, 5f, -1156f), new Vector3(5f, 5f, 9f), 50);
		CreateNewSector(new Vector3(-848.2f, -2f, 505.6f), new Vector3(5f, 3f, 5.2f), new Vector3(0f, 342f, -1.07f), 2200, "BUSHES7", "TREES_SMALL4", "TREES_MEDIUM3", "LakeNice", "TRAFFIC", "Tile");
		CreateNewSector(new Vector3(-165.55f, -3.7f, 1020.7f), new Vector3(5f, 4f, 3.5f), 1400, "LakeNice", "Tile", "BUSHES7", "TREES_SMALL1");
		if (MopSettings.Mode == PerformanceMode.Performance)
		{
			CreateNewSector(new Vector3(-18.5f, -0.5062422f, 11.9f), new Vector3(11f, 5f, 9.5f), 3000, "TREES_SMALL1", "BUSHES7", "BUSHES3", "BUSHES6", "TREES_MEDIUM3", "YARD", "LakeNice", "Tile", "PierHome");
		}
		if (RulesManager.Instance.GetList<NewSector>().Count > 0)
		{
			foreach (NewSector item in RulesManager.Instance.GetList<NewSector>())
			{
				try
				{
					CreateNewSector(item.Position, item.Scale, item.Rotation, 300, item.Whitelist);
				}
				catch (Exception ex2)
				{
					ExceptionManager.New(ex2, isCritical: false, "CUSTOM_SECTOR_FAIL");
				}
			}
		}
		ModConsole.Log($"[MOP] Loaded {sectors.Count} sectors");
		if (MopSettings.GenerateToggledItemsListDebug)
		{
			ToggledItemsListGenerator.CreateSectorList(objectsToDisable);
		}
	}

	private void CreateNewSector(Vector3 position, Vector3 size, int renderDistance, params string[] ignoreList)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		CreateNewSector(position, size, Vector3.zero, renderDistance, ignoreList);
	}

	private void CreateNewSector(Vector3 position, Vector3 size, Vector3 rotation, int renderDistance, params string[] ignoreList)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject("MOP_Sector");
		val.transform.position = position;
		val.transform.localEulerAngles = rotation;
		Sector sector = val.AddComponent<Sector>();
		if (ignoreList.Length == 0)
		{
			ignoreList = new string[0];
		}
		sector.Initialize(size, renderDistance, ignoreList);
		Add(sector);
	}

	public void ToggleActive()
	{
		for (int i = 0; i < objectsToDisable.Count && i <= objectsToDisable.Count; i++)
		{
			GameObject val = objectsToDisable[i];
			if (!((Object)(object)val == (Object)null) && (MopSettings.Mode != PerformanceMode.Quality || !((Object)val).name.ContainsAny(qualityModeIgnore)))
			{
				if (SectorRulesContains(((Object)val).name))
				{
					val.SetActive(true);
				}
				else
				{
					val.SetActive(!IsPlayerInSector());
				}
			}
		}
	}

	// Синхронізує список активних секторів з реальною позицією гравця.
	// Лікує баг, коли після смерті/телепорту (мультиплеєр) OnTriggerExit не спрацьовує,
	// сектор лишається активним, а частина світу вимкненою (видно пустоту й воду).
	internal bool SyncWithPlayer(Vector3 playerPosition, bool forceToggle)
	{
		bool flag = false;
		for (int num = activeSectors.Count - 1; num >= 0; num--)
		{
			Sector sector = activeSectors[num];
			if ((Object)(object)sector == (Object)null || !sector.ContainsPoint(playerPosition, StaleSectorMargin))
			{
				activeSectors.RemoveAt(num);
				flag = true;
			}
		}
		for (int i = 0; i < sectors.Count; i++)
		{
			Sector sector2 = sectors[i];
			if (!((Object)(object)sector2 == (Object)null) && !activeSectors.Contains(sector2) && sector2.ContainsPoint(playerPosition, 0f - EnterSectorMargin))
			{
				activeSectors.Add(sector2);
				flag = true;
			}
		}
		if (flag || forceToggle)
		{
			ToggleActive();
		}
		return flag;
	}

	internal void AddActiveSector(Sector sector)
	{
		if (!activeSectors.Contains(sector))
		{
			activeSectors.Add(sector);
		}
	}

	internal void RemoveActiveSector(Sector sector)
	{
		if (activeSectors.Contains(sector))
		{
			activeSectors.Remove(sector);
		}
	}

	public bool SectorRulesContains(string name)
	{
		if (activeSectors.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < activeSectors.Count; i++)
		{
			if (activeSectors[i].IgnoreList.Contains(name))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsPlayerInSector()
	{
		return activeSectors.Count > 0;
	}

	public int GetCurrentSectorDrawDistance()
	{
		if (activeSectors.Count == 0)
		{
			throw new Exception("No sector is active.");
		}
		return activeSectors[0].DrawDistance;
	}

	public bool IsPlayerInSector(Sector sector)
	{
		return activeSectors.Contains(sector);
	}

	public Sector Add(Sector obj)
	{
		sectors.Add(obj);
		return obj;
	}

	public void Remove(Sector obj)
	{
		if (sectors.Contains(obj))
		{
			sectors.Remove(obj);
		}
	}

	public void RemoveAt(int index)
	{
		sectors.RemoveAt(index);
	}
}
}
