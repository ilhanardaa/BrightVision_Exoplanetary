using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class TextBoxSampleScene : MonoBehaviour
{
	public GameObject myCanvas;
	public GameObject myTextBoxObject;
	private TMP_Text myTextMesh;
	public static int ind = 1;
	private List<string> myList = new List<string>();
    // Start is called before the first frame update
    void Start()
    {
		myList.Add("Hey there! I'm your \"Cool Grandpa\". You must be lost first you should press the \"Enter\" key to progress the conversation.");
		myList.Add("If you're stuck in your place you use the \"WASD\" keys to navigate, the \"Shift\" key to run and the \" C \" key to crouch!");
		myList.Add("To your right is a library, full of books about exoplanets, go into it to explore the archive.");
		myList.Add("And infront of you is a telescope equipped with all the necessary equipment to detect your favorite exoplanets!");
		myList.Add("(dont ask me how I fit a spectrograph, photometer and a coronagraph all in a single telescope)");
		myList.Add("Feel free to go to the telescope to discover planet with different methods in doing so.");
		myList.Add(".");
		if (ind == 1) {
			myCanvas.SetActive(true);
			myTextMesh = myTextBoxObject.GetComponent<TMP_Text>();
			myTextMesh.text = myList[0];
		}
		//ind++;
		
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
			myCanvas.SetActive(false);
		}
	}
}

