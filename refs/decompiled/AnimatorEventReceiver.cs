using System;
using UnityEngine;

[Obsolete]
public class AnimatorEventReceiver : MonoBehaviour
{
	public event Action _E000;

	public event Action<int> _E001;

	public event Action _E002;

	public event Action _E003;

	public event Action _E004;

	public event Action _E005;

	public event Action _E006;

	public event Action _E007;

	public event Action _E008;

	public event Action _E009;

	public void _E000()
	{
		if (_E000 != null)
		{
			_E000();
		}
		Debug.Log(_E914._E000(43667));
	}

	public void _E001()
	{
		if (_E002 != null)
		{
			_E002();
		}
	}

	public void _E002()
	{
		if (_E004 != null)
		{
			_E004();
		}
	}

	public void _E003()
	{
		if (_E003 != null)
		{
			_E003();
		}
	}

	public void _E004()
	{
		if (_E005 != null)
		{
			_E005();
		}
	}

	public void _E005()
	{
		if (_E006 != null)
		{
			_E006();
		}
	}

	public void _E006()
	{
		if (_E007 != null)
		{
			_E007();
		}
	}

	public void _E007()
	{
		if (_E001 != null)
		{
			_E001(1);
		}
	}

	public void _E008()
	{
		if (_E001 != null)
		{
			_E001(0);
		}
	}

	public void _E009()
	{
		if (_E008 != null)
		{
			_E008();
		}
	}

	public void _E00A()
	{
		if (_E009 != null)
		{
			_E009();
		}
	}
}
