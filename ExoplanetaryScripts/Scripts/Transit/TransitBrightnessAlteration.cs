using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class TransitBrightnessAlteration : MonoBehaviour
{
	[SerializeField]
	float myConstant = 1f;
	private int ind = 0;
	private float preVal, temp;
	private List<int> myList;
	PostProcessVolume m_Volume;
	Bloom m_Bloom;
	// Start is called before the first frame update
	void Start() {
		myList = GameObject.FindWithTag("WindowGraphTag").GetComponent<Window_Graph>().L1;
		m_Bloom = ScriptableObject.CreateInstance<Bloom>();
		m_Bloom.enabled.Override(true);
		m_Bloom.intensity.Override(1f);
		m_Volume = PostProcessManager.instance.QuickVolume(gameObject.layer, 1f, m_Bloom);
		m_Bloom.intensity.value = TransitValues.norm/10f * myConstant;
		preVal = TransitValues.norm/10f * myConstant;
		temp = preVal;
		InvokeRepeating("Running", 1.5f, 1.0f);
	}
	void Update() {
		temp += (myList[ind] / 10f * myConstant - preVal) * Time.deltaTime;
		//m_Bloom.intensity.value = (myList[ind] / 10f - preVal) * Time.deltaTime;
		m_Bloom.intensity.value = temp;
	}
	private void Running() {
		preVal = myList[ind] / 10f * myConstant;
		ind++;
		if (ind == 15) {
			ind = 0;
		}
		//m_Bloom.intensity.value = myList[ind]/10f;
	}
	private void OnDestroy() {
		RuntimeUtilities.DestroyVolume(m_Volume, true, true);
	}
}
