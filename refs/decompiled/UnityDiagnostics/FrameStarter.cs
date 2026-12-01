using UnityEngine;

namespace UnityDiagnostics;

[_E0CE(-30000)]
internal class FrameStarter : MonoBehaviour
{
	private _E1EF m__E000;

	private _E1EF _E001;

	private _E1EF _E002;

	public static FrameStarter _E000(GameObject _E000, _E1EF _E001, _E1EF _E002, _E1EF _E003)
	{
		FrameStarter frameStarter = _E000.AddComponent<FrameStarter>();
		frameStarter.m__E000 = _E001;
		frameStarter._E001 = _E002;
		frameStarter._E002 = _E003;
		return frameStarter;
	}

	private void Update()
	{
		this.m__E000._E001();
		_E001._E001();
		_E002._E000();
	}

	private void FixedUpdate()
	{
		this.m__E000._E001();
		this.m__E000._E000();
	}
}
