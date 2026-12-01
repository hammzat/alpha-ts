using System.Collections;
using UnityEngine;

namespace UnityDiagnostics;

[_E0CE(30000)]
internal class FrameEnder : MonoBehaviour
{
	private _E1EF m__E000;

	private _E1EF m__E001;

	private _E1EF m__E002;

	private _E1EF _E003;

	private _E1EF _E004;

	private _E1ED _E005;

	private _E1ED _E006;

	private float _E007 = -1f;

	public static FrameEnder _E000(GameObject _E000, _E1EF _E001, _E1EF _E002, _E1EF _E003, _E1EF _E004, _E1EF _E005, _E1ED _E006, _E1ED _E007)
	{
		FrameEnder frameEnder = _E000.AddComponent<FrameEnder>();
		frameEnder.m__E000 = _E001;
		frameEnder.m__E001 = _E002;
		frameEnder.m__E002 = _E003;
		frameEnder._E003 = _E004;
		frameEnder._E004 = _E005;
		frameEnder._E005 = _E006;
		frameEnder._E006 = _E007;
		return frameEnder;
	}

	private void Start()
	{
		StartCoroutine(_E001());
	}

	private IEnumerator _E001()
	{
		while (true)
		{
			yield return new WaitForEndOfFrame();
			_E002();
		}
	}

	private void FixedUpdate()
	{
		_E006._E001();
	}

	private void LateUpdate()
	{
		_E006._E002();
		_E006._E000();
		this.m__E001._E001();
		_E004._E001();
		this.m__E002._E000();
		if (Time.realtimeSinceStartup - _E007 > 1f)
		{
			_E005._E002();
			_E005._E000();
			_E007 = Time.realtimeSinceStartup;
		}
		_E005._E001();
	}

	private void _E002()
	{
		this.m__E002._E001();
		_E003._E001();
		_E003._E000();
		this.m__E000._E000();
		_E004._E000();
	}
}
