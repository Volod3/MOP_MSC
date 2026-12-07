using MSCLoader;

namespace MOP.Rules.Types
{
internal class IgnoreRuleAtPlace : Rule
{
	public string Place;

	public string ObjectName;

	public IgnoreRuleAtPlace(Mod mod, string filename, string Place, string ObjectName)
		: base(mod, filename)
	{
		this.Place = Place;
		this.ObjectName = ObjectName;
	}

	public override string ToString()
	{
		return base.ToString() + " Place: " + Place + " ObjectName: " + ObjectName;
	}
}
}
