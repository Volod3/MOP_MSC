using UnityEngine;

namespace MOP.Vehicles.Managers
{
internal struct PreventToggleOnObject
{
	public Transform ObjectTransform;

	public Transform OriginalParent;

	public PreventToggleOnObject(Transform objectTransform)
	{
		ObjectTransform = objectTransform;
		OriginalParent = objectTransform.parent;
	}
}
}
