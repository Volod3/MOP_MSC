using MOP.Vehicles.Cases;
using UnityEngine;

namespace MOP.Helpers
{
internal class SatsumaInArea : MonoBehaviour
{
	private GameObject referenceObject;

	private BoxCollider collider;

	private bool isParcFerme;

	public void Initialize(Vector3 size)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (Satsuma.Instance == null) return;
		referenceObject = Satsuma.Instance.GetCarBody();
		collider = ((Component)this).gameObject.AddComponent<BoxCollider>();
		((Collider)collider).isTrigger = true;
		collider.size = size;
		((Component)collider).transform.position = ((Component)this).transform.position;
		isParcFerme = ((Object)((Component)this).gameObject).name == "MOP_ParcFermeTrigger";
	}

	private void OnTriggerEnter(Collider other)
	{
		Toggle(enabled: true, other);
	}

	private void OnTriggerExit(Collider other)
	{
		Toggle(enabled: false, other);
	}

	private void Toggle(bool enabled, Collider other)
	{
		if (Satsuma.Instance != null && referenceObject != null && (Object)(object)((Component)other).gameObject == (Object)(object)referenceObject)
		{
			Satsuma.Instance.IsSatsumaInInspectionArea = enabled;
			if (isParcFerme)
			{
				Satsuma.Instance.IsSatsumaInParcFerme = enabled;
			}
		}
	}
}
}
