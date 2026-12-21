using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class MicroLensingText : MonoBehaviour {
	// Start is called before the first frame update
	public GameObject myCanvas;
	public GameObject myTextBoxObject, myself;
	private TMP_Text myTextMesh;
	private int ind = 0;
	public static int whereFrom;
	List<string> myList = new List<string>();
	void OnEnable() {
		if (whereFrom == 1) {
			myList.Add("You may not have seen a planet itself because it's not a light source in itself and it's so far away.");
			myList.Add("Yet, we can observe the brightness of this star and come to a conclusion that there does exist a planet.");
			myList.Add("Sometimes planets may act almost like a magnifying glass, by bending the light coming from the star and focusing it onto us.");
			myList.Add("This will increase the star's brightness for a while and sometimes even create a flash when they align perfectly.");
			myList.Add("And if we rule out other reasons the star may have shone brighter this proves that a planet exists.");
			myList.Add("And as a fun fact this planet is most likely a \"Rouge Planet\" which is a planet that doesn't orbit a star.");
			myList.Add(".");
		}
		else {
			myList.Add("Yes, there is a planet here! We may not be able to see it.");
			myList.Add("However, it bends the light from the star like a magnifying glass and focuses its light onto us.");
			myList.Add("Which increases the star's brightness for a while and sometimes even creates a flash when they align perfectly");
			myList.Add("And if we rule out other reasons the star may have shone brighter this proves that a planet exists.");
			myList.Add("And as a fun fact this planet is most likely a \"Rouge Planet\" which is a planet that doesn't orbit a star.");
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
