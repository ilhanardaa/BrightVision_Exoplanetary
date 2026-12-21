using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MicrolensingValues : MonoBehaviour {
	public static int norm = 60, peakVal = 90 , peakInd = 8, increaseDuration = 4;
	// Start is called before the first frame update
	void Start() {

		List<int> myList = GameObject.FindWithTag("WindowGraphTag").GetComponent<Window_Graph>().L1;
		for (int i = 0; i < myList.Count; i++) {
			myList[i] = norm;
		}
		float s = 0;
		for (int i = 1; i <= increaseDuration; i++) s += i;
		float unitIncrease = (peakVal - norm) / s;
		for (int i = increaseDuration-1; i >= 0; i--) {
			myList[peakInd - i] = (int)(myList[peakInd - i - 1] + unitIncrease * (increaseDuration - i + 1));
			if (myList[i] > 100) {
				myList[i] = 100;
			}
			myList[peakInd + i] = myList[peakInd - i];
		}
	}
}
