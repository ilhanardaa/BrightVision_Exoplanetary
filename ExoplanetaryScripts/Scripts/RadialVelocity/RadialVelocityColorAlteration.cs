using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RadialVelocityColorAlteration : MonoBehaviour
{
	//public static Color myStartingColor;
	public Color myStartingColor;
	public float myConstant = 0.005f;
	private int cur = 0, nxtVal = 0, ind = 0, cnt = 1, incDec = 1;
	private bool control = true;
	List<int> myList;
	// Start is called before the first frame update
	[SerializeField]
	private Material myMaterial;
	private Color myColor;
    void Start() {
		myList = GameObject.FindWithTag("WindowGraphTag").GetComponent<Window_Graph>().L1;
		myList[ind] = RadialVelocityValues.norm;
		incDec = RadialVelocityValues.incDec;
		cur = RadialVelocityValues.norm;
		nxtVal = RadialVelocityValues.norm;
		control = true;
		myMaterial.SetColor("_EmissionColor", myStartingColor);
		myColor = myMaterial.GetColor("_EmissionColor");
		//cnt = 1;
		InvokeRepeating("Running", 1.5f, 1f);
	}
	void Running() {
		ind++;
		if(ind == 15) {
			ind = 0;
		}
		if(cnt > RadialVelocityValues.increaseDuration) {
			cnt = RadialVelocityValues.increaseDuration;
			if (control) {
				incDec = -1;
			}
			else {
				incDec = 1;
				//control = true;
			}
		}
		else if(cnt == 0) {
			cnt = 1;
			if (control) {
				incDec = -1;
				control = false;
			}
			else {
				incDec = 1;
				control = true;
			}
		}
		cur = nxtVal;
		int constantNum = RadialVelocityValues.increaseDuration - cnt + 1;
		nxtVal = (int)(cur + RadialVelocityValues.unitIncrease * constantNum * incDec);
		myList[ind] = nxtVal;
		if (control) cnt+= incDec;
		else cnt-= incDec;
	}
    // Update is called once per frame
    void Update()
    {
		float a, b, c;
		Color.RGBToHSV(myColor, out a, out b, out c);
		float A = a + (nxtVal - cur) * Time.deltaTime * myConstant;
		if (A > 1) A = 1;
		if (A < 0) A = 0;
		Debug.Log(A);
		myMaterial.SetColor("_EmissionColor", Color.HSVToRGB(A, b, c));
		myColor = myMaterial.GetColor("_EmissionColor");
    }
}







