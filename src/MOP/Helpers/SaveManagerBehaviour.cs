using System.Collections;
using System.IO;
using MSCLoader;
using UnityEngine;

namespace MOP.Helpers
{
internal class SaveManagerBehaviour : MonoBehaviour
{
	private IEnumerator currentRoutine;

	public void Run()
	{
		if (currentRoutine != null)
		{
			((MonoBehaviour)this).StopCoroutine(currentRoutine);
		}
		currentRoutine = RemoveReadOnlyAttributesRoutine();
		((MonoBehaviour)this).StartCoroutine(currentRoutine);
	}

	private IEnumerator RemoveReadOnlyAttributesRoutine()
	{
		int retries = 0;
		while (retries < 5)
		{
			try
			{
				RemoveAttribute(SaveManager.SavePath);
				RemoveAttribute(SaveManager.ItemsPath);
				ModConsole.Log("[MOP] Removed attributes from save file.");
				currentRoutine = null;
				yield break;
			}
			catch
			{
				ModConsole.Log($"[MOP] Retrying removing attributes ({retries + 1}/5)");
			}
			retries++;
			yield return (object)new WaitForSeconds(0.5f);
		}
		ModConsole.Error("[MOP] Failed to remove attributes from the save file. Try removing it manually form defaultSaveES2.txt, and items.txt.");
		currentRoutine = null;
	}

	private void RemoveAttribute(string filename)
	{
		if (File.Exists(filename))
		{
			new FileInfo(filename).IsReadOnly = false;
		}
	}
}
}
