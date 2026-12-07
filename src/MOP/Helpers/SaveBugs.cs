using UnityEngine.Events;

namespace MOP.Helpers
{
internal struct SaveBugs
{
	public string BugName { get; private set; }

	public UnityAction Fix { get; private set; }

	public SaveBugs(string bugName, UnityAction fix)
	{
		BugName = bugName;
		Fix = fix;
	}
}
}
