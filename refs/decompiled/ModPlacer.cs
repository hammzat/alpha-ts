using System.Collections;
using UnityEngine;

public class ModPlacer : MonoBehaviour
{
	public Vector3 ModPosition = Vector3.zero;

	public Vector3 ModRotation = Vector3.zero;

	public Vector3 ModScale = Vector3.one;

	public IEnumerator _E000()
	{
		yield return new WaitForFixedUpdate();
		_E001();
	}

	public void LateUpdate()
	{
		_E001();
	}

	private void _E001()
	{
		base.transform.localPosition = ModPosition;
		base.transform.localRotation = Quaternion.Euler(ModRotation);
		base.transform.localScale = ModScale;
	}
}
