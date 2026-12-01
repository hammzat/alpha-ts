using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public abstract class UIScreen : UIInputNode
{
	[CompilerGenerated]
	private sealed class _E831
	{
		internal CanvasGroup _E000;

		internal Action _E001;

		internal UIScreen _E002;

		internal void _E000()
		{
			_E002.m__E000 = null;
			this._E000.alpha = 1f;
			_E001();
		}
	}

	[CompilerGenerated]
	private sealed class _E832
	{
		internal CanvasGroup _E000;

		internal Action _E001;

		internal UIScreen _E002;

		internal void _E000()
		{
			_E002._E001 = null;
			this._E000.alpha = 0f;
			_E001();
		}
	}

	private new Coroutine m__E000;

	private Coroutine _E001;

	private new CanvasGroup _E000
	{
		get
		{
			CanvasGroup canvasGroup = base.gameObject.GetComponent<CanvasGroup>();
			if (canvasGroup == null)
			{
				Debug.LogWarning(_E914._E000(87457) + base.gameObject.name + _E914._E000(87427));
				canvasGroup = base.gameObject.AddComponent<CanvasGroup>();
			}
			return canvasGroup;
		}
	}

	protected void SoftShow(CanvasGroup group, Action callback)
	{
		base.gameObject.SetActive(value: true);
		if (this.m__E000 != null)
		{
			StaticManager._E004(this.m__E000);
			this.m__E000 = null;
			group.alpha = 1f;
			callback();
		}
		else
		{
			this.m__E000 = StaticManager._E003(group._E000(0f, 1f, 4f, delegate
			{
				this.m__E000 = null;
				group.alpha = 1f;
				callback();
			}));
		}
	}

	protected void SoftHide(CanvasGroup group, Action callback)
	{
		if (_E001 != null)
		{
			StaticManager._E004(_E001);
			_E001 = null;
			group.alpha = 0f;
			callback();
		}
		else
		{
			_E001 = StaticManager._E003(group._E000(1f, 0f, -4f, delegate
			{
				_E001 = null;
				group.alpha = 0f;
				callback();
			}));
		}
	}

	public override void _E2D4(bool _E000 = false)
	{
		if (_E000)
		{
			base._E2D4(_E000: true);
			_E830._E000(base.gameObject.name);
		}
		else
		{
			SoftShow(this._E000, delegate
			{
				_E830._E000(base.gameObject.name);
			});
		}
	}

	public override void _E2D5()
	{
		_E830._E001(base.gameObject.name);
		base._E2D5();
	}

	protected override void TranslateAxes(ref float[] axes)
	{
		axes = null;
	}

	protected override ECursorResult ShouldLockCursor()
	{
		return ECursorResult.ShowCursor;
	}

	[CompilerGenerated]
	private new void _E000()
	{
		_E830._E000(base.gameObject.name);
	}
}
