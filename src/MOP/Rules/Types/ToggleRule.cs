using MOP.Common.Enumerations;
using MSCLoader;

namespace MOP.Rules.Types
{
internal class ToggleRule : Rule
{
	public string ObjectName;

	public ToggleModes ToggleMode;

	public ToggleRule(Mod mod, string filename, string ObjectName, ToggleModes ToggleMode)
		: base(mod, filename)
	{
		this.ObjectName = ObjectName;
		this.ToggleMode = ToggleMode;
	}

	public override string ToString()
	{
		return base.ToString() + $" Object: {ObjectName} Mode: {ToggleMode}";
	}
}
}
