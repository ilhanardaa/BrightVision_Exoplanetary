using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RadialVelocityValues : MonoBehaviour
{
	// Start is called before the first frame update
	public static int norm = 50, delta = 30, increaseDuration = 3, incDec = 1; //1 ise ilk inc -1 ise ilk dec
	public static float unitIncrease;
	void Start()
    {
		List<int> myList = GameObject.FindWithTag("WindowGraphTag").GetComponent<Window_Graph>().L1;
		float s = 0;
		for (int i = 1; i <= increaseDuration; i++) s += i*2;
		unitIncrease = delta*2 / s;
	}
}
