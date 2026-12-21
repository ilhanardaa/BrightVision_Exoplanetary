using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using CodeMonkey.Utils;

public class Window_Graph : MonoBehaviour {

	[SerializeField] private Sprite circleSprite;
	private RectTransform graphContainer;
	public float yMaximum = 110f;
	private int ind = 0;
	public List<int> L1 = new List<int>() { 5, 100, 56, 45, 30, 22, 17, 15, 13, 17, 25, 37, 40, 36, 33 };
	private List<GameObject> myCirclesAndLines = new List<GameObject>();
	GameObject lastCircleGameObject = null;
	//private List<int> = new List<int>();
	private void Awake() {
		graphContainer = transform.Find("GraphContainer").GetComponent<RectTransform>();
		List<int> valueList = new List<int>() { 5, 100, 56, 45, 30, 22, 17, 15, 13, 17, 25, 37, 40, 36, 33 };
		InvokeRepeating("Running", 1.0f, 1.0f);
		//ShowGraph(valueList);
		//CreateCircle(new Vector2(50, 50));
	}
	private void Running() {
		if(ind == L1.Count) {
			ind = 0;
			for (int i = 0; i < myCirclesAndLines.Count; i++) {
				Destroy(myCirclesAndLines[i]);
			}
			myCirclesAndLines.Clear();
			lastCircleGameObject = null;
		}
		ShowGraph(L1[ind]);
		ind++;
	}
	private GameObject CreateCircle(Vector2 anchoredPosition) {
		GameObject gameObject = new GameObject("Circle", typeof(Image));
		gameObject.transform.SetParent(graphContainer, false);
		gameObject.GetComponent<Image>().sprite = circleSprite;
		RectTransform rectTransform = gameObject.GetComponent<RectTransform>();
		rectTransform.anchoredPosition = anchoredPosition;
		rectTransform.sizeDelta = new Vector2(2, 2);
		rectTransform.anchorMin = new Vector2(0, 0);
		rectTransform.anchorMax = new Vector2(0, 0);
		return gameObject;
	}

	private void ShowGraph(int value/*List<int> valueList*/) {
		float graphHeight = graphContainer.sizeDelta.y;
		//float yMaximum = 95f;
		float xSize = 50f;
		xSize = (graphContainer.sizeDelta.x - 3) / (float)15;//valueList.Count;
		//for (int i = 0; i < valueList.Count; i++) {
		float xPosition = xSize + ind * xSize;
		float yPosition = (value / yMaximum) * graphHeight;
		GameObject circleGameObject = CreateCircle(new Vector2(xPosition, yPosition));
		myCirclesAndLines.Add(circleGameObject); 
		if (lastCircleGameObject != null) {
			CreateDotConnection(lastCircleGameObject.GetComponent<RectTransform>().anchoredPosition, circleGameObject.GetComponent<RectTransform>().anchoredPosition);
		}
		lastCircleGameObject = circleGameObject;
		//}
	}

	private void CreateDotConnection(Vector2 dotPositionA, Vector2 dotPositionB) {
		GameObject gameObject = new GameObject("dotConnection", typeof(Image));
		gameObject.transform.SetParent(graphContainer, false);
		gameObject.GetComponent<Image>().color = new Color(1, 1, 1, .5f);
		RectTransform rectTransform = gameObject.GetComponent<RectTransform>();
		Vector2 dir = (dotPositionB - dotPositionA).normalized;
		float distance = Vector2.Distance(dotPositionA, dotPositionB);
		rectTransform.anchorMin = new Vector2(0, 0);
		rectTransform.anchorMax = new Vector2(0, 0);
		rectTransform.sizeDelta = new Vector2(distance, 2f);
		rectTransform.anchoredPosition = dotPositionA + dir * distance * .5f;
		rectTransform.localEulerAngles = new Vector3(0, 0, UtilsClass.GetAngleFromVectorFloat(dir));
		myCirclesAndLines.Add(gameObject);
	}

}
