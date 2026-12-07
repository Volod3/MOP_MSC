using System;
using System.Collections.Generic;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using MOP.Common;
using MOP.FSM;
using MOP.Places.Cases.Misc;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MOP.Places
{
internal class Teimo : Place
{
	private readonly string[] blackList = new string[157]
	{
		"STORE", "SpawnToStore", "BikeStore", "BikeHome", "Inventory", "Collider", "TeimoInShop", "Bicycle", "bicycle_pedals", "Pedal",
		"Teimo", "bodymesh", "skeleton", "pelvs", "spine", "collar", "shoulder", "hand", "ItemPivot", "finger",
		"collar", "arm", "fingers", "HeadPivot", "head", "eye_glasses_regular", "teimo_hat", "thig", "knee", "ankle",
		"OriginalPos", "TeimoInBike", "Pivot", "pelvis", "bicycle", "Collider", "collider", "StoreCashRegister", "cash_register", "Register",
		"store_", "MESH", "tire", "rim", "MailBox", "GeneralItems", "(Clone)", "(itemx)", "Boxes", "n2obottle",
		"RagDoll", "thigh", "shopping bag", "Advert", "advert", "ActivateBar", "FoodSpawnPoint", "BagCreator", "ShoppingBagSpawn", "Post",
		"PayMoneyAdvert", "Name", "LOTTO", "Lottery", "lottery", "Products", "PRODUCST", "Microwave", "1", "2",
		"3", "4", "5", "6", "7", "8", "9", "0", "WoodSheetStore", "WoodSheetPub",
		"Bolt", "Pin", "pin", "Handle", "Explosion", "Fire", "Smoke", "Trail", "Fireball", "Shower",
		"Dust", "Shockwave", "Force", "Sound", "Point light", "smoke", "Flame", "Dynamics", "bottle", "needle",
		"Parts", "_gfx", "LookTarget", "Speak", "Functions", "Bottle", "GrillBox", "Food", "BeerBottle", "VodkaShot",
		"CoffeeCup", "Cigarettes", "Fighter2", "TargetPoint", "RayPivot", "TargetSelf", "AudioClips", "HitPosition", "HumanCol", "Ray",
		"bodymesh_fighter", "Char", "ThrowBody", "PlayerRigid", "GrillboxMicro", "PhysHead", "Shades", "hat", "glasses", "FighterFist",
		"GameLogic", "Buttons", "Bet", "Double", "Hold", "InsertCoin", "Deal", "TakeWin", "Pokeri", "CashSound",
		"videopoker_on", "Hatch", "HookSlot", "Disabled", "slot_machine_off", "Money", "Lock", "Cash", "Accessories", "VideoPoker",
		"videopoker", "Monitor", "screen", "button_", "BreakableWindows", "BreakableWindows", "teimo advert pile(itemx)"
	};

	public Teimo()
		: base("STORE")
	{
		RunInitialActions(BoxesFix, InjectVideoPoker, AdvertFix, delegate
		{
			GameObjectBlackList.AddRange(blackList);
		}, delegate
		{
			DisableableChilds = GetDisableableChilds();
		}, FixSlotAndPoker, TeimoShitFix, FixWindowBreaking, CheckMicrowaveDistanceFix, UncleRagdollFix, GrillBoxFix, base.Compress);
	}

	private void RunInitialActions(params Action[] actions)
	{
		foreach (Action action in actions)
		{
			try
			{
				action();
			}
			catch (Exception ex)
			{
				ExceptionManager.New(ex, isCritical: false, "ACTION_FAIL_" + action.Method.Name);
			}
		}
	}

	private void BoxesFix()
	{
		Transform val = base.transform.Find("Boxes");
		if ((Object)(object)val != (Object)null)
		{
			val.parent = null;
		}
	}

	private void AdvertFix()
	{
		((Component)base.transform.Find("AdvertSpawn")).transform.parent = null;
	}

	private void InjectVideoPoker()
	{
		Transform val = base.transform.Find("LOD/VideoPoker/HookSlot");
		if ((Object)(object)val != (Object)null)
		{
			((Component)val).gameObject.FsmInject("Activate cable", RemoveVideoPokerParent);
		}
	}

	private void FixSlotAndPoker()
	{
		DisableableChilds.Remove(base.transform.Find("LOD/VideoPoker/Hatch/Pivot/mesh"));
		((Component)base.transform.Find("LOD/GFX_Store/SlotMachine/slot_machine 1/slot_machine_glass")).gameObject.GetComponent<Renderer>().material.renderQueue = 3001;
	}

	private void TeimoShitFix()
	{
		PlayMakers.AddRange(((Component)base.transform.Find("TeimoInShop")).GetComponents<PlayMakerFSM>());
		PlayMakers.AddRange(((Component)base.transform.Find("TeimoInShop")).GetComponents<PlayMakerFSM>());
		List<Transform> collection = new List<Transform>
		{
			base.transform.Find("TeimoInShop/Pivot/Speak"),
			base.transform.Find("TeimoInShop/Pivot/FacePissTrigger"),
			base.transform.Find("TeimoInShop/Pivot/TeimoCollider"),
			base.transform.Find("GasolineFire")
		};
		DisableableChilds.AddRange(collection);
	}

	private static void FixWindowBreaking()
	{
		Transform val = GameObject.Find("STORE").transform.Find("LOD/GFX_Store/BreakableWindows/BreakableWindow");
		if ((Object)(object)val != (Object)null)
		{
			PlayMakerFSM[] components = ((Component)val).gameObject.GetComponents<PlayMakerFSM>();
			for (int i = 0; i < components.Length; i++)
			{
				components[i].Fsm.RestartOnEnable = false;
			}
		}
		Transform val2 = GameObject.Find("STORE").transform.Find("LOD/GFX_Pub/BreakableWindowsPub/BreakableWindowPub");
		if ((Object)(object)val2 != (Object)null)
		{
			PlayMakerFSM[] components = ((Component)val2).gameObject.GetComponents<PlayMakerFSM>();
			for (int i = 0; i < components.Length; i++)
			{
				components[i].Fsm.RestartOnEnable = false;
			}
		}
	}

	private void CheckMicrowaveDistanceFix()
	{
		FsmStateAction obj = ((Component)base.transform.Find("Inventory")).gameObject.GetComponent<PlayMakerFSM>().GetState("Check distance").Actions[1];
		((FloatCompare)((obj is FloatCompare) ? obj : null)).float2 = (FsmFloat)0f;
	}

	private void UncleRagdollFix()
	{
		Transform obj = base.transform.Find("RagDoll");
		if (obj != null)
		{
			obj.SetParent(base.transform.Find("LOD"));
		}
	}

	private void GrillBoxFix()
	{
		((Component)base.transform.Find("LOD/GFX_Pub/Microwave/GrillboxMicro")).gameObject.AddComponent<SausageInMicrowaveBehaviour>();
	}

	private void RemoveVideoPokerParent()
	{
		Transform val = GameObject.Find("VideoPoker").transform;
		DisableableChilds.Remove(val);
		((Component)val).transform.parent = null;
	}
}
}
