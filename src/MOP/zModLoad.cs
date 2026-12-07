using MOP.Common;
using MOP.Properties;
using MSCLoader;

namespace MOP
{
public class zModLoad : Mod
{
	public override string ID => "MSCLoader_MOP Loader";

	public override string Name => "You are using wrong version of MOP!";

	public override string Author => "Athlon";

	public override string Version => "1.0";

	public override string Description => "If you're seeing this message, that means you installed an incorrect version of MOP!";

	public override byte[] Icon => Resources.icon;

	public override void ModSetup()
	{
		SetupFunction(Setup.OnMenuLoad, MenuOnLoad);
	}

	public void MenuOnLoad()
	{
		if (CompatibilityManager.IsModLoaderPro())
		{
			ModUI.ShowMessage("You are trying to use MOP version for <color=yellow>MSCLoader</color>.\n\nPlease install MOP version for <color=yellow>Mod Loader Pro</color>!", "MOP - Error");
		}
	}
}
}
