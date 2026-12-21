using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TextScript2 : MonoBehaviour {
	// Start is called before the first frame update
	public GameObject myCanvas;
	public GameObject myTextBoxObject, myself;
	private TMP_Text myTextMesh;
	private int ind = 0;
	public static int whereFrom;
	List<string> myList = new List<string>();
	void OnEnable() {
		if (whereFrom == 1) {
			myList.Add("Yes, you may not be seeing one but we can observe the effects it has on the star's brightness.");
			myList.Add("Since the planet is passing in front of the star it blocks some of the light.");
			myList.Add("And this can be a great indication to the existance of a planet.");
			myList.Add(".");
		}
		else {
			myList.Add("Yes, in fact there are 2 planets.");
			myList.Add("Since the planets are passing in front of the star they block some of the light.");
			myList.Add("And since we can see two different shifts in the brightness we can make out that there are 2 planets.");
			myList.Add("Now that you've learned this method you can go back and learn other methods.");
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