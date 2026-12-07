using System;
using System.Collections.Generic;
using MOP.Common;
using MOP.Common.Interfaces;
using MOP.Places;

namespace MOP.Managers
{
internal class PlaceManager : IManager<Place>
{
	private static PlaceManager instance;

	private readonly List<Place> places;

	public static PlaceManager Instance => instance;

	public Place this[int index] => places[index];

	public int Count => places.Count;

	public List<Place> GetAll => places;

	public int EnabledCount
	{
		get
		{
			int num = 0;
			foreach (Place place in places)
			{
				if (place.IsActive)
				{
					num++;
				}
			}
			return num;
		}
	}

	public PlaceManager()
	{
		instance = this;
		try
		{
			places = new List<Place>();
			places.Add(new Yard());
			places.Add(new Teimo());
			places.Add(new RepairShop());
			places.Add(new Inspection());
			places.Add(new Farm());
			ModConsole.Log("[MOP] Places initialized");
		}
		catch (Exception ex)
		{
			ExceptionManager.New(ex, isCritical: false, "PLACES_INITIALIZATION_FAILURE");
		}
	}

	public Place Add(Place obj)
	{
		places.Add(obj);
		return obj;
	}

	public void Remove(Place obj)
	{
		if (places.Contains(obj))
		{
			places.Remove(obj);
		}
	}

	public void RemoveAt(int index)
	{
		places.RemoveAt(index);
	}
}
}
