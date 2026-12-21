using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetStarColorToDefault : MonoBehaviour
{
	[SerializeField]
	private Color myColor;
	[SerializeField]
	private Material myMaterial;
	// Start is called before the first frame update
    void Start()
    {
		myMaterial.SetColor("_EmissionColor", myColor);
    }
}
