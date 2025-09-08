using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DontDestroyObject : MonoBehaviour
{
	public bool isDoneDestroyObject = false;
	// Use this for initialization
	void Awake () 
	{
		if (isDoneDestroyObject)
			DontDestroyOnLoad(this);
	}
}
