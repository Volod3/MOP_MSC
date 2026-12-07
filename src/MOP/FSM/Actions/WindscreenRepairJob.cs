using HutongGames.PlayMaker;
using MOP.Vehicles.Managers.SatsumaManagers;

namespace MOP.FSM.Actions
{
internal class WindscreenRepairJob : FsmStateAction
{
	private readonly SatsumaWindscreenFixer satsumaWindscreenFixer;

	public WindscreenRepairJob(SatsumaWindscreenFixer satsumaWindscreenFixer)
	{
		this.satsumaWindscreenFixer = satsumaWindscreenFixer;
	}

	public override void OnEnter()
	{
		satsumaWindscreenFixer.FixWindscreen();
	}
}
}
