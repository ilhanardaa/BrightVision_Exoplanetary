using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransitValues : MonoBehaviour
{
	public static int norm = 70, planetCount;
	public static List<int> planetEnter = new List<int>(), planetVal = new List<int>(), planetLeave = new List<int>();
    // Start is called before the first frame update
    void Start()
    {
		//planetEnter = new List<int>();
		norm = 70;
		planetCount = 2;
		planetEnter.Add(5);
		planetLeave.Add(8);
		planetVal.Add(30);
		planetEnter.Add(4);
		planetLeave.Add(6);
		planetVal.Add(20);
		List<int> myList = GameObject.FindWithTag("WindowGraphTag").GetComponent<Window_Graph>().L1;
		//List<int> myList = theScript.L1;
		//myList[0] = 1;
		//myList[1] = 0;
		//if(theScript == null) {
		//	Debug.Log("dkdjkdkkddkdkk");
		//}
		for (int i = 0; i < myList.Count; i++) {
			myList[i] = norm;
		}
		for (int i = 0; i < planetCount; i++) {
			for(int j = planetEnter[i]; j <= planetLeave[i]; j++) {
				myList[j] -= planetVal[i];
				if (myList[j] < 1) {
					myList[j] = 1;
				}
			}
		}
    }
}
