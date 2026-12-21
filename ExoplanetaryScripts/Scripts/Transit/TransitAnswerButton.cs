using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransitAnswerButton : MonoBehaviour {
	// Reference to the GameObject
	public GameObject theText;
	public int myAnswer;
	public void ButtonRunning() {
		if (!theText.activeInHierarchy) {
			TextScript2.whereFrom = myAnswer;
			theText.SetActive(true);
		}
	}
}
