namespace MOP.Places
{
internal class Farm : Place
{
	private readonly string[] blackList = new string[11]
	{
		"Farm", "Job", "combine", "pile", "MachineHall", "TargetHaybales", "TargetCombine", "collider", "floor_coll", "hall_base",
		"SpawnToFarm"
	};

	public Farm()
		: base("Farm", 300f)
	{
		GameObjectBlackList.AddRange(blackList);
		DisableableChilds = GetDisableableChilds();
		Compress();
	}
}
}
