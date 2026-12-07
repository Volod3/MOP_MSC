using System;
using System.Collections;
using System.Collections.Generic;
using MOP.FSM;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace MOP.Common
{
internal class LoadScreen : MonoBehaviour
{
	private readonly Sprite[] frames;

	private readonly Image img;

	private IEnumerator currentLoadingRoutine;

	private readonly PlayMakerFSM cursorFSM;

	private bool doDisplay;

	private IEnumerator LoadingRoutine
	{
		get
		{
			int spriteCount = 0;
			while (true)
			{
				yield return (object)new WaitForSeconds(0.5f);
				spriteCount++;
				if (spriteCount >= frames.Length)
				{
					spriteCount = 0;
				}
				img.sprite = frames[spriteCount];
			}
		}
	}

	public LoadScreen()
	{
		cursorFSM = GameObject.Find("PLAYER").GetPlayMaker("Update Cursor");
		frames = GetLoadingIconFrames();
		img = ((Component)((Component)this).transform.Find("Icon/Frame1")).GetComponent<Image>();
		((Component)((Component)this).transform.Find("Text")).GetComponent<Text>().text = GetLoadText();
	}

	private void Update()
	{
		if (doDisplay)
		{
			((Component)this).gameObject.SetActive(true);
		}
	}

	public void Activate()
	{
		if (currentLoadingRoutine != null)
		{
			((MonoBehaviour)this).StopCoroutine(currentLoadingRoutine);
		}
		currentLoadingRoutine = LoadingRoutine;
		((MonoBehaviour)this).StartCoroutine(currentLoadingRoutine);
		((Behaviour)this).enabled = true;
		doDisplay = true;
		Cursor.visible = false;
		((Behaviour)cursorFSM).enabled = false;
	}

	public void Deactivate()
	{
		doDisplay = false;
		((Component)this).gameObject.SetActive(false);
		((Behaviour)cursorFSM).enabled = true;
		if (currentLoadingRoutine != null)
		{
			((MonoBehaviour)this).StopCoroutine(currentLoadingRoutine);
		}
		((Behaviour)this).enabled = false;
	}

	private Sprite[] GetLoadingIconFrames()
	{
		List<Sprite> list = new List<Sprite>();
		Image[] componentsInChildren = ((Component)((Component)this).transform.Find("Icon")).GetComponentsInChildren<Image>(true);
		foreach (Image val in componentsInChildren)
		{
			list.Add(val.sprite);
		}
		return list.ToArray();
	}

	private string GetLoadText()
	{
		if (DateTime.Today.Day == 1 && DateTime.Today.Month == 4)
		{
			string[] array = new string[12]
			{
				"MOADING LOP...", "LOADINP MOG...", "...POM GNIDAOL", "LDNG MP...", "WOADING MOP UWU", "MOP?", "UNLOADING MOP...", "ŁADOWANIE MOP...", "MOP LADEN...", "LADEN VON MOP...",
				"MOP-I LAADIMINE...", "LADATAAN MOP..."
			};
			return array[Random.Range(0, array.Length)];
		}
		if (Random.Range(0, 100) == 0)
		{
			return "HAVE A NICE DAY :)";
		}
		return "LOADING MOP...";
	}
}
}
