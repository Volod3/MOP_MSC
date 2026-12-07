using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace MOP.Properties
{
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "17.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
internal class Resources
{
	private static ResourceManager resourceMan;

	private static CultureInfo resourceCulture;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager ResourceManager
	{
		get
		{
			if (resourceMan == null)
			{
				resourceMan = new ResourceManager("MOP.Properties.Resources", typeof(Resources).Assembly);
			}
			return resourceMan;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static CultureInfo Culture
	{
		get
		{
			return resourceCulture;
		}
		set
		{
			resourceCulture = value;
		}
	}

	internal static string changelog => ResourceManager.GetString("changelog", resourceCulture);

	internal static string donates => ResourceManager.GetString("donates", resourceCulture);

	internal static byte[] icon => (byte[])ResourceManager.GetObject("icon", resourceCulture);

	internal static string itemcounter_to_transform => ResourceManager.GetString("itemcounter_to_transform", resourceCulture);

	internal static byte[] mop => (byte[])ResourceManager.GetObject("mop", resourceCulture);

	internal static byte[] sources => (byte[])ResourceManager.GetObject("sources", resourceCulture);

	internal Resources()
	{
	}
}
}
