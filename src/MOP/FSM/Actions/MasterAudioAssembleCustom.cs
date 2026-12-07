using HutongGames.PlayMaker;
using UnityEngine;

namespace MOP.FSM.Actions
{
public class MasterAudioAssembleCustom : FsmStateAction
{
	private Transform player;

	private Transform thisTransform;

	private Transform masterAudioTransform;

	private AudioSource masterAudioSource;

	public override void OnEnter()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)player == (Object)null)
		{
			player = GameObject.Find("PLAYER").transform;
			thisTransform = ((FsmStateAction)this).Fsm.GameObject.transform;
			masterAudioTransform = GameObject.Find("MasterAudio/CarBuilding/assemble").transform;
			masterAudioSource = ((Component)masterAudioTransform).gameObject.GetComponent<AudioSource>();
		}
		if (Vector3.Distance(player.position, thisTransform.position) < 5f)
		{
			masterAudioTransform.position = thisTransform.position;
			masterAudioSource.Play();
		}
		((FsmStateAction)this).Finish();
	}
}
}
