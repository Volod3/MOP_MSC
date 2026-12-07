using MOP.Common.Enumerations;

namespace MOP.Vehicles.Cases
{
internal class Ruscko : Vehicle
{
	public Ruscko(string gameObjectName)
		: base(gameObjectName)
	{
		vehicleType = VehiclesTypes.Ruscko;
	}
}
}
