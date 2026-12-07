namespace MOP.Places
{
internal class Inspection : Place
{
	private readonly string[] blackList = new string[19]
	{
		"INSPECTION", "BoozeJobTrigger", "Building", "inspection_concrete", "inspection_floor", "garage_doors", "glass", "Light", "register plate", "InspectionProcess",
		"Recipiet", "Order", "Audio", "Functions", "DoorWhite", "LOD", "Lifter", "Coll", "Platform"
	};

	public Inspection()
		: base("INSPECTION")
	{
		GameObjectBlackList.AddRange(blackList);
		DisableableChilds = GetDisableableChilds();
		Compress();
	}
}
}
