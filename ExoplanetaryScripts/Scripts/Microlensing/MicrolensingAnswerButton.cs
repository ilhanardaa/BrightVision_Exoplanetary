using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MicrolensingAnswerButton : MonoBehaviour {
	// Reference to the GameObject
	public GameObject theText;
	public int myAnswer;
	public void ButtonRunning() {
		if (!theText.activeInHierarchy) {
			MicroLensingText.whereFrom = myAnswer;
			theText.SetActive(true);
		}
	}
}
