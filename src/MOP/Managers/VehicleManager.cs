using System;
using System.Collections.Generic;
using System.Linq;
using MOP.Common;
using MOP.Common.Enumerations;
using MOP.Common.Interfaces;
using MOP.Vehicles;
using MOP.Vehicles.Cases;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MOP.Managers
{
internal class VehicleManager : IManager<Vehicle>
{
	private static VehicleManager instance;

	private readonly string[] vehicleArrayMSC = new string[10] { "SATSUMA(557kg, 248)", "HAYOSIKO(1500kg, 250)", "JONNEZ ES(Clone)", "FLATBED", "KEKMET(350-400psi)", "RCO_RUSCKO12(270)", "FERNDALE(1630kg)", "GIFU(750/450psi)", "BOAT", "COMBINE(350-400psi)" };

	private List<Vehicle> vehicles;

	public static VehicleManager Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new VehicleManager();
			}
			return instance;
		}
	}

	public Vehicle this[int index] => vehicles[index];

	public int Count => vehicles.Count;

	public List<Vehicle> GetAll => vehicles;

	public int EnabledCount
	{
		get
		{
			int num = 0;
			foreach (Vehicle vehicle in vehicles)
			{
				if (vehicle.gameObject.activeSelf)
				{
					num++;
				}
			}
			return num;
		}
	}

	private VehicleManager()
	{
	}

	public void Initialize()
	{
		vehicles = new List<Vehicle>();
		string[] array = vehicleArrayMSC;
		foreach (string text in array)
		{
			try
			{
				if ((Object)(object)GameObject.Find(text) == (Object)null)
				{
					ModConsole.Log("[MOP] Unable to locate vehicle " + text);
					continue;
				}
				Vehicle vehicle = null;
				switch (text)
				{
					case "SATSUMA(557kg, 248)": vehicle = new Satsuma(text); break;
					case "BOAT": vehicle = new Boat(text); break;
					case "COMBINE(350-400psi)": vehicle = new Combine(text); break;
					case "HAYOSIKO(1500kg, 250)": vehicle = new Hayosiko(text); break;
					case "KEKMET(350-400psi)": vehicle = new Kekmet(text); break;
					case "FLATBED": vehicle = new Flatbed(text); break;
					case "RCO_RUSCKO12(270)": vehicle = new Ruscko(text); break;
					case "FERNDALE(1630kg)": vehicle = new Ferndale(text); break;
					case "GIFU(750/450psi)": vehicle = new Gifu(text); break;
					case "JONNEZ ES(Clone)": vehicle = new Jonnez(text); break;
					default: vehicle = new Vehicle(text); break;
				}
				vehicles.Add(vehicle);
			}
			catch (Exception ex)
			{
				ExceptionManager.New(ex, isCritical: false, "VEHICLE_LOAD_ERROR_" + text);
			}
		}
		ModConsole.Log("[MOP] Vehicles initialized");
	}

	public Vehicle Add(Vehicle vehicle)
	{
		vehicles.Add(vehicle);
		return vehicle;
	}

	public void RemoveAt(int index)
	{
		vehicles.RemoveAt(index);
	}

	public Vehicle GetVehicle(VehiclesTypes vehicleType)
	{
		if (vehicleType == VehiclesTypes.Generic)
		{
			return null;
		}
		return vehicles.FirstOrDefault((Vehicle f) => f.VehicleType == vehicleType);
	}

	public void Remove(Vehicle vehicle)
	{
		if (vehicles.Contains(vehicle))
		{
			vehicles.Remove(vehicle);
		}
	}

	public bool IsInVanilaGame(Vehicle veh)
	{
		return vehicleArrayMSC.Contains(((Object)veh.gameObject).name);
	}
}
}
