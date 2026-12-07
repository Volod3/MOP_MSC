using System.Collections.Generic;

namespace MOP.Helpers
{
public class MopSaveFileData
{
	public string version = "1.0";

	public float rearBumperTightness;

	public List<string> rearBumperBolts;

	public float halfshaft_FLTightness;

	public List<string> halfshaft_FLBolts;

	public float halfshaft_FRTightness;

	public List<string> halfshaft_FRBolts;

	public float wiringBatteryMinusTightness;

	public List<string> wiringBatteryMinusBolts;
}
}
