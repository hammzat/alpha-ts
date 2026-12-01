using System.Threading;
using UnityEngine;

namespace UnityDiagnostics;

public class CPULagSimmulator : MonoBehaviour
{
	public bool UpdateLag;

	public int UpdateLagMS = 100;

	public int FramesForUpdateLag = 5;

	public bool FixedUpdateLag;

	public int FixedUpdateLagMS = 100;

	public int FramesForFixedUpdateLag = 5;

	private int _E000;

	private int _E001;

	private void Update()
	{
		if (UpdateLag)
		{
			UpdateLag = false;
			_E000 = FramesForUpdateLag;
		}
		if (_E000 != 0)
		{
			_E000 = Mathf.Max(-1, _E000 - 1);
			Thread.Sleep(UpdateLagMS);
		}
	}

	private void FixedUpdate()
	{
		if (FixedUpdateLag)
		{
			FixedUpdateLag = false;
			_E001 = FramesForFixedUpdateLag;
		}
		if (_E001 != 0)
		{
			_E001 = Mathf.Max(-1, _E001 - 1);
			Thread.Sleep(FixedUpdateLagMS);
		}
	}
}
