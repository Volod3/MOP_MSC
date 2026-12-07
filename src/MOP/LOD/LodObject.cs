using System.Linq;
using MOP.Common;
using MOP.Common.Enumerations;
using MOP.Rules;
using MOP.Rules.Types;
using UnityEngine;
using UnityEngine.Rendering;

namespace MOP.LOD
{
internal class LodObject
{
	private readonly GameObject lodObject;

	public const string Prefix = "MOP_Dumb-";

	public static readonly Vector3 LodStoragePosition = new Vector3(0f, -100f, 2137f);

	public const int DefaultToggleDistance = 200;

	public float ToggleDistance { get; set; } = 200f;


	public LodObject(GameObject prototype)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		if (!RulesManager.Instance.SpecialRules.NoLods && RulesManager.Instance.GetList<NoLod>().FirstOrDefault((NoLod r) => r.ObjectName == ((Object)prototype).name) == null)
		{
			lodObject = (GameObject)Object.Instantiate((Object)(object)prototype, LodStoragePosition, Quaternion.Euler(0f, 0f, 0f));
			((Object)lodObject).name = "MOP_Dumb-" + ((Object)prototype).name;
			lodObject.transform.SetParent(Hypervisor.Instance.DumbObjectParent);
			RemoveLogic();
			lodObject.SetActive(false);
		}
	}

	private void RemoveLogic()
	{
		PlayMakerFSM[] componentsInChildren = lodObject.GetComponentsInChildren<PlayMakerFSM>(true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Object.Destroy((Object)(object)componentsInChildren[i]);
		}
		MonoBehaviour[] componentsInChildren2 = lodObject.GetComponentsInChildren<MonoBehaviour>(true);
		for (int i = 0; i < componentsInChildren2.Length; i++)
		{
			Object.Destroy((Object)(object)componentsInChildren2[i]);
		}
		Collider[] componentsInChildren3 = lodObject.GetComponentsInChildren<Collider>(true);
		for (int i = 0; i < componentsInChildren3.Length; i++)
		{
			Object.Destroy((Object)(object)componentsInChildren3[i]);
		}
		Joint[] componentsInChildren4 = lodObject.GetComponentsInChildren<Joint>(true);
		for (int i = 0; i < componentsInChildren4.Length; i++)
		{
			Object.Destroy((Object)(object)componentsInChildren4[i]);
		}
		Rigidbody[] componentsInChildren5 = lodObject.GetComponentsInChildren<Rigidbody>(true);
		for (int i = 0; i < componentsInChildren5.Length; i++)
		{
			Object.Destroy((Object)(object)componentsInChildren5[i]);
		}
		AudioSource[] componentsInChildren6 = lodObject.GetComponentsInChildren<AudioSource>(true);
		for (int i = 0; i < componentsInChildren6.Length; i++)
		{
			Object.Destroy((Object)(object)componentsInChildren6[i]);
		}
		Animation[] componentsInChildren7 = lodObject.GetComponentsInChildren<Animation>(true);
		for (int i = 0; i < componentsInChildren7.Length; i++)
		{
			Object.Destroy((Object)(object)componentsInChildren7[i]);
		}
		Axles component = lodObject.GetComponent<Axles>();
		if ((component != null))
		{
			Object.Destroy((Object)(object)component);
		}
		Rigidbody component2 = lodObject.GetComponent<Rigidbody>();
		if ((component2 != null))
		{
			Object.Destroy((Object)(object)component2);
		}
		DestroyMaskedElements();
		DestroyGameObjects("LOD", "FuelTank", "DeadBody", "CoG", "Hose", "Dashboard", "Simulation", "ShitTank", "audio", "StagingWheel", "TrafficTrigger", "HookRear", "HookFront", "RadioPivot", "IKTarget", "PistonIK", "PlayerTrigger", "CarSimulation", "Interior", "Body/car body(xxxxx)/shadow_body", "MiscParts", "Electricity", "Wiring", "Wipers", "Colliders", "Chassis", "Sounds", "Bottle", "Body/Windshield", "Body/rear_windows", "Body/wiper_base", "Body/body masse(xxxxx)", "Body/cowl_parts", "Odometer", "HydraulicCylinder", "Automatic", "MESH/panel", "MESH/panel 1", "MESH/muscle_Scoop");
		Transform[] componentsInChildren8 = lodObject.GetComponentsInChildren<Transform>(true);
		foreach (Transform val in componentsInChildren8)
		{
			if (!((Object)(object)((Component)val).gameObject == (Object)(object)lodObject))
			{
				if (!((Component)val).gameObject.activeSelf || ((Component)val).gameObject.GetComponentsInChildren<Renderer>(true).Length == 0)
				{
					Object.Destroy((Object)(object)((Component)val).gameObject);
				}
				else
				{
					((Object)((Component)val).gameObject).name = "DUMMY_" + ((Object)((Component)val).gameObject).name;
				}
			}
		}
		DisableShadowCasting();
	}

	public void ToggleActive(bool enabled, Transform transform)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)lodObject == (Object)null) && enabled != lodObject.activeSelf)
		{
			lodObject.SetActive(enabled);
			if (enabled)
			{
				lodObject.transform.position = transform.position;
				lodObject.transform.eulerAngles = transform.eulerAngles;
			}
		}
	}

	private void DestroyGameObjects(params string[] names)
	{
		foreach (string text in names)
		{
			Transform val = lodObject.transform.Find(text);
			if ((Object)(object)val != (Object)null)
			{
				Object.Destroy((Object)(object)((Component)val).gameObject);
			}
		}
	}

	private void DisableShadowCasting()
	{
		if (MopSettings.Mode < PerformanceMode.Balanced)
		{
			MeshRenderer[] componentsInChildren = lodObject.GetComponentsInChildren<MeshRenderer>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				((Renderer)componentsInChildren[i]).shadowCastingMode = (ShadowCastingMode)0;
			}
			Projector[] componentsInChildren2 = lodObject.GetComponentsInChildren<Projector>(true);
			for (int i = 0; i < componentsInChildren2.Length; i++)
			{
				Object.Destroy((Object)(object)componentsInChildren2[i]);
			}
		}
	}

	private void DestroyMaskedElements()
	{
		foreach (GameObject item in from g in Resources.FindObjectsOfTypeAll<GameObject>()
			where (Object)(object)g.transform.root == (Object)(object)lodObject.transform && ((Object)g).name.StartsWith("Masked")
			select g)
		{
			Object.Destroy((Object)(object)item);
		}
	}

	public void Destroy()
	{
		if ((Object)(object)lodObject != (Object)null)
		{
			Object.Destroy((Object)(object)lodObject);
		}
	}
}
}
