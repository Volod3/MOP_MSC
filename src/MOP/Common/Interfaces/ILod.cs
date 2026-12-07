using MOP.LOD;

namespace MOP.Common.Interfaces
{
internal interface ILod
{
	LodObject LodObject { get; }

	void ToggleLOD(bool enabled);
}
}
