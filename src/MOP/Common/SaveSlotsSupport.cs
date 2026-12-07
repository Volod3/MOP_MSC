using MOP.Helpers;
using UnityEngine;

namespace MOP.Common
{
internal class SaveSlotsSupport : MonoBehaviour
{
	private void OnDisable()
	{
		SaveManager.VerifySave();
	}
}
}
