using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class RadialVelocityText : MonoBehaviour {
	// Start is called before the first frame update
	public GameObject myCanvas;
	public GameObject myTextBoxObject, myself;
	private TMP_Text myTextMesh;
	private int ind = 0;
	public static int whereFrom;
	List<string> myList = new List<string>();
	void OnEnable() {
		if (whereFrom == 1) {
			myList.Add("It may seem confusing at first but there actually is a planet orbiting this star.");
			myList.Add("We can understand this by the change of frequency of the electromagnetic waves emitted by the star.");
			myList.Add("See the planet orbits its star but altough in a much smaller scale, the star also wobbles with the planet.");
			myList.Add("Squeezing the waves when it wobbles closer to Earth creating a higher frequency of light.");
			myList.Add("And seperating the waves when it wobbles further from Earth creating a lower frequency of light.");
			myList.Add("Which we observe as the color of the light this effect is known as the \"Doppler Effect\".");
			myList.Add("And this indicates a planet which causes the wobble in the first place.");
			myList.Add(".");
		}
		else {
			myList.Add("There indeed is a planet orbiting the star you see.");
			myList.Add("We can understand this by the change of frequency of the electromagnetic waves emitted by the star.");
			myList.Add("See the planet orbits its star but altough in a much smaller scale, the star also wobbles with the planet.");
			myList.Add("Squeezing the waves when it wobbles closer to Earth creating a higher frequency of light.");
			myList.Add("And seperating the waves when it wobbles further from Earth creating a lower frequency of light.");
			myList.Add("Which we observe as the color of the light this effect is known as the \"Doppler Effect\".");
			myList.Add("And this indicates a planet which causes the wobble in the first place.");
			myList.Add(".");
		}
		myCanvas.SetActive(true);
		ind = 0;
		myTextMesh = myTextBoxObject.GetComponent<TMP_Text>();
		myTextMesh.text = myList[ind];
		ind++;
	}
	void Update() {
		if (Input.GetKeyDown(KeyCode.Return)) {
			if (ind < myList.Count) {
				myTextMesh = myTextBoxObject.GetComponent<TMP_Text>();
				myTextMesh.text = myList[ind];
				ind++;
			}
		}
		else if (ind == myList.Count) {
			myList.Clear();
			myCanvas.SetActive(false);
			myself.SetActive(false);
		}
	}
}
