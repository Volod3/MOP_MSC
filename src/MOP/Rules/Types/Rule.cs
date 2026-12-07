using MSCLoader;

namespace MOP.Rules.Types
{
internal abstract class Rule
{
	public Mod Mod { get; private set; }

	public string Filename { get; private set; }

	public Rule(Mod mod, string filename)
	{
		Mod = mod;
		Filename = filename;
	}

	public override string ToString()
	{
		if (Mod == null)
		{
			return "Custom.txt";
		}
		return $"{GetType()} {Filename}" + (Mod.isDisabled ? " [Disabled]" : "");
	}
}
}
