using System.IO;
using System.Resources;
class Gen
{
	static void Main(string[] a)
	{
		string d = a[0];
		using (ResourceWriter w = new ResourceWriter(a[1]))
		{
			w.AddResource("changelog", File.ReadAllText(Path.Combine(d, "changelog.txt")));
			w.AddResource("donates", File.ReadAllText(Path.Combine(d, "donates.txt")));
			w.AddResource("itemcounter_to_transform", File.ReadAllText(Path.Combine(d, "itemcounter_to_transform.csv")));
			w.AddResource("icon", File.ReadAllBytes(Path.Combine(d, "icon")));
			w.AddResource("mop", File.ReadAllBytes(Path.Combine(d, "mop.bundle")));
			w.AddResource("sources", File.ReadAllBytes(Path.Combine(d, "sources.json")));
		}
	}
}
