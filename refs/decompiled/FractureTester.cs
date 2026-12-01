using UnityEngine;

public class FractureTester : MonoBehaviour
{
	private void Update()
	{
		if (!Input.GetMouseButtonDown(0))
		{
			return;
		}
		Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
		if (Physics.Raycast(ray, out var hitInfo, 1000f, -1))
		{
			Vector3[] array = new Vector3[75];
			FracturePointsPlacer._E000(hitInfo.transform, hitInfo.point, array);
			for (int i = 0; i < array.Length; i++)
			{
				Debug.DrawRay(array[i], hitInfo.normal * 0.2f * ((float)i / 75f), (i >= 50) ? Color.green : Color.red, 25f);
			}
		}
	}
}
