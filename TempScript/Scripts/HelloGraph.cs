#pragma warning disable
using UnityEngine;
using System.Collections.Generic;

public class HelloGraph : MaxyGames.UNode.RuntimeBehaviour {	
	public int myInt;
	
	private void Start() {
		myInt = MultiplyByTwo(myInt);
		UnityEngine.Debug.Log(myInt);
	}
	
	private void Update() {
	}
	
	public int MultiplyByTwo(int number) {
		return (number * 2);
	}
}

