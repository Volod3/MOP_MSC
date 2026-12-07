using MOP.Common.Enumerations;

namespace MOP.Vehicles.Cases
{
internal class Ferndale : Vehicle
{
	public Ferndale(string gameObjectName)
		: base(gameObjectName)
	{
		vehicleType = VehiclesTypes.Ferndale;
	}
}
}
