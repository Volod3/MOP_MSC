using MOP.Managers;
using UnityEngine;

namespace MOP
{
internal class Sector : MonoBehaviour
{
	private string[] ignoreList;

	private BoxCollider box;

	public string[] IgnoreList => ignoreList;

	public int DrawDistance { get; private set; }

	public void Initialize(Vector3 size, int drawDistance, params string[] ignoreList)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).gameObject.layer = 2;
		DrawDistance = drawDistance;
		BoxCollider obj = ((Component)this).gameObject.AddComponent<BoxCollider>();
		((Collider)obj).isTrigger = true;
		obj.size = size;
		box = obj;
		if (ignoreList != null)
		{
			this.ignoreList = ignoreList;
		}
		((Component)this).transform.parent = ((Component)Hypervisor.Instance).gameObject.transform;
	}

	// Перевірка за координатами замість OnTriggerEnter/Exit. Unity не викликає OnTriggerExit,
	// коли гравця телепортують, вимикають або він помирає (мультиплеєр), тож сектор "залипав".
	// margin > 0 розширює об'єм, margin < 0 звужує.
	public bool ContainsPoint(Vector3 worldPoint, float margin)
	{
		if ((Object)(object)box == (Object)null)
		{
			return false;
		}
		Vector3 vector = ((Component)this).transform.InverseTransformPoint(worldPoint);
		Vector3 vector2 = box.size * 0.5f;
		return Mathf.Abs(vector.x) <= vector2.x + margin && Mathf.Abs(vector.y) <= vector2.y + margin && Mathf.Abs(vector.z) <= vector2.z + margin;
	}

	private void OnTriggerEnter(Collider other)
	{
		if ((Object)(object)((Component)other).gameObject == (Object)(object)SectorManager.Instance.PlayerCheck)
		{
			SectorManager.Instance.AddActiveSector(this);
			SectorManager.Instance.ToggleActive();
		}
		else
		{
			Physics.IgnoreCollision(((Component)this).GetComponent<Collider>(), other);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if ((Object)(object)((Component)other).gameObject == (Object)(object)SectorManager.Instance.PlayerCheck)
		{
			SectorManager.Instance.RemoveActiveSector(this);
			SectorManager.Instance.ToggleActive();
		}
	}
}
}
