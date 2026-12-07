using UnityEngine;

namespace MOP.Items.Cases
{
internal class GrillTriggerBehaviour : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		IsItemOnGrill(other, enabled: true);
	}

	private void OnTriggerExit(Collider other)
	{
		IsItemOnGrill(other, enabled: false);
	}

	private void IsItemOnGrill(Collider other, bool enabled)
	{
		((Component)other).gameObject.GetComponent<ItemBehaviour>()?.IsObjectOnGrill(enabled);
	}
}
}
