using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RadialVelocityButton : MonoBehaviour {
	// Reference to the GameObject
	public GameObject theText;
	public int myAnswer;
	public void ButtonRunning() {
		if (!theText.activeInHierarchy) {
			RadialVelocityText.whereFrom = myAnswer;
			theText.SetActive(true);
		}
	}
}
