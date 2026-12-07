using System;
using System.Collections.Generic;
using System.Linq;
using HutongGames.PlayMaker;
using MOP.FSM.Actions;
using MOP.FSM;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MOP
{
internal static class PlayMakerExtensions
{
	public static PlayMakerFSM GetPlayMaker(this GameObject gm, string name)
	{
		if (gm == null)
		{
			return null;
		}
		return gm.GetComponents<PlayMakerFSM>()?.FirstOrDefault((PlayMakerFSM fsm) => fsm.FsmName == name);
	}

	public static PlayMakerFSM GetPlayMaker(this Transform t, string name)
	{
		return ((Component)t).gameObject.GetPlayMaker(name);
	}

	public static FsmState GetState(this PlayMakerFSM fsm, string name)
	{
		return fsm.FsmStates.FirstOrDefault((FsmState s) => s.Name == name);
	}

	public static void MakePickable(this GameObject gm)
	{
		gm.layer = LayerMask.NameToLayer("Parts");
		gm.tag = "PART";
	}

	public static void RemoveAction(this FsmState state, int index)
	{
		List<FsmStateAction> list = state.Actions.ToList();
		list.RemoveAt(index);
		state.Actions = list.ToArray();
	}

	public static void FsmInject(this GameObject gm, string name, Action action)
	{
		PlayMakerFSM component = gm.GetComponent<PlayMakerFSM>();
		if ((component != null))
		{
			FsmState state = component.GetState(name);
			List<FsmStateAction> list = state.Actions.ToList();
			CustomStateAction item = new CustomStateAction(action);
			list.Add((FsmStateAction)(object)item);
			state.Actions = list.ToArray();
		}
	}

	public static void AddAction(this FsmState state, FsmStateAction action)
	{
		List<FsmStateAction> list = state.Actions.ToList();
		list.Add(action);
		state.Actions = list.ToArray();
	}

	public static void InsertAction(this FsmState state, int index, FsmStateAction action)
	{
		List<FsmStateAction> list = state.Actions.ToList();
		list.Insert(index, action);
		state.Actions = list.ToArray();
	}

	public static void ClearActions(this FsmState state)
	{
		FsmStateAction[] source = (FsmStateAction[])(object)new FsmStateAction[1]
		{
			new CustomStop()
		};
		state.Actions = source.ToArray();
		state.SaveActions();
	}
}
}
