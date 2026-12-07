using MSCLoader;

namespace MOP.Rules.Types
{
internal class ChangeParentRule : Rule
{
	public string ObjectName { get; private set; }

	public string NewParentName { get; private set; }

	public ChangeParentRule(Mod mod, string filename, string objectName, string newParentName)
		: base(mod, filename)
	{
		ObjectName = objectName;
		NewParentName = newParentName;
	}

	public override string ToString()
	{
		return base.ToString() + " ObjectName: " + ObjectName + " NewParentName: " + NewParentName;
	}
}
}
