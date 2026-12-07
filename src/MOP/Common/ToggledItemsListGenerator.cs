using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using MOP.Items;
using MOP.Places;
using MOP.Vehicles;
using MOP.WorldObjects;
using UnityEngine;

namespace MOP.Common
{
internal class ToggledItemsListGenerator
{
	private const string ListFolder = "MOP_Lists";

	private static void Write(string filename, string input)
	{
		Directory.CreateDirectory("MOP_Lists");
		string path = Path.Combine("MOP_Lists", filename);
		if (File.Exists(path))
		{
			File.Delete(path);
		}
		StreamWriter streamWriter = new StreamWriter(path);
		streamWriter.Write(input);
		streamWriter.Close();
	}

	public static void CreateWorldList(List<GenericObject> list)
	{
		string text = "";
		foreach (GenericObject item in list)
		{
			if (!text.Contains(item.GetName()))
			{
				text = text + item.GetName() + ", ";
			}
		}
		Write("world.txt", text);
	}

	public static void CreateVehicleList(List<Vehicle> list)
	{
		string text = "";
		foreach (Vehicle item in list)
		{
			text = text + ((Object)item.gameObject).name + ", ";
		}
		Write("vehicle.txt", text);
	}

	public static void CreateItemsList(List<ItemBehaviour> list)
	{
		string text = "";
		foreach (ItemBehaviour item in list)
		{
			text = text + ((Object)((Component)item).gameObject).name + ", ";
		}
		Write("items.txt", text);
	}

	public static void CreatePlacesList(List<Place> list)
	{
		string text = "";
		foreach (Place item in list)
		{
			text = text + item.GetName() + ", ";
		}
		Write("places.txt", text);
	}

	public static void CreateSectorList(List<GameObject> list)
	{
		string text = "";
		foreach (GameObject item in list)
		{
			text = text + ((Object)item).name + ", ";
		}
		Write("sector.txt", text);
	}

	public static void CreateSatsumaList(Transform[] list)
	{
		string text = "";
		foreach (Transform val in list)
		{
			text = text + ((Object)((Component)val).gameObject).name + ", ";
		}
		Write("satsuma.txt", text);
	}

	public void OpenFolder()
	{
		Process.Start("MOP_Lists");
	}
}
}
