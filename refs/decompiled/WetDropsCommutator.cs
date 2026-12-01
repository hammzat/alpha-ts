using UnityEngine;

public class WetDropsCommutator : MonoBehaviour
{
	public GameObject pref;

	private void Start()
	{
		Object.Instantiate(pref);
		pref.transform.parent = base.gameObject.transform;
		pref.transform.localPosition = Vector3.zero;
		pref.transform.localEulerAngles = Vector3.zero;
	}
}
