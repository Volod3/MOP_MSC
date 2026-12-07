using MSCLoader;

namespace MOP.Rules.Types
{
internal class IgnoreRule : Rule
{
	public string ObjectName;

	public bool TotalIgnore;

	public IgnoreRule(Mod mod, string filename, string ObjectName, bool TotalIgnore)
		: base(mod, filename)
	{
		this.ObjectName = ObjectName;
		this.TotalIgnore = TotalIgnore;
	}

	public override string ToString()
	{
		return base.ToString() + $" ObjectName: {ObjectName} TotalIgnore: {TotalIgnore}";
	}
}
}
