#pragma warning disable
using UnityEngine;
using System.Collections.Generic;

public class Level1 : MaxyGames.UNode.RuntimeBehaviour {	
	public string helloworld = "hi";
	private MaxyGames.Runtime.EventCoroutine coroutine1 = new MaxyGames.Runtime.EventCoroutine();
	
	private void Start() {
		coroutine1.Run();
	}
	
	private void Update() {
	}
	
	private System.Collections.IEnumerable _ExecuteCoroutineEvent(int uid) {
		switch(uid) {
			case 0: {
				switch(WaitConditionType.CoinsReach) {
					case WaitConditionType.CoinsReach: {
						yield return new UnityEngine.WaitUntil(() => CoinManager.Instance.Coins >= 50);
						break;
					}
					break;
				}
				UnityEngine.Debug.Log(helloworld);
			}
			break;
		}
		yield break;
	}
	
	public override void OnAwake() {
		coroutine1.Setup(this, _ExecuteCoroutineEvent(0));
	}
}

