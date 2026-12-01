using UnityEngine;

public class SightView : MonoBehaviour
{
	public GameObject[] open;

	public GameObject[] close;

	public void _E000()
	{
		GameObject[] array = open;
		foreach (GameObject gameObject in array)
		{
			gameObject.SetActive(value: true);
		}
		GameObject[] array2 = close;
		foreach (GameObject gameObject2 in array2)
		{
			gameObject2.SetActive(value: false);
		}
	}

	public void _E001()
	{
		GameObject[] array = open;
		foreach (GameObject gameObject in array)
		{
			gameObject.SetActive(value: false);
		}
		GameObject[] array2 = close;
		foreach (GameObject gameObject2 in array2)
		{
			gameObject2.SetActive(value: true);
		}
	}
}
