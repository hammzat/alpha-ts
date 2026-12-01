using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using NLog;
using UnityEngine;

public class MecanimEventEmitter : MonoBehaviour
{
	public class _E438 : _E11F
	{
		private new readonly MecanimEventEmitter m__E000;

		public _E438(MecanimEventEmitter _E000, LoggerMode _E001)
			: base(_E914._E000(51482), _E001)
		{
			this.m__E000 = _E000;
		}

		public void _E000(MecanimEvent _E000, bool _E001)
		{
			_E007(LogLevel.Trace, _E914._E000(51463), _E000.functionName, _E000.normalizedTime, (!_E001) ? _E914._E000(51676) : _E914._E000(51669), (!_E001) ? _E914._E000(51663) : _E914._E000(51653), this.m__E000.animatorController.name);
		}
	}

	public UnityEngine.Object animatorController;

	public Animator animator;

	public MecanimEventEmitTypes emitType;

	private readonly List<MecanimEvent> m__E000 = new List<MecanimEvent>(10);

	protected _E438 _mecanimEventEmitterLogger;

	private Action<string> m__E001;

	public event Action<string> _E000
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			this.m__E001 = (Action<string>)Delegate.Combine(this.m__E001, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			this.m__E001 = (Action<string>)Delegate.Remove(this.m__E001, value);
		}
	}

	protected virtual void Start()
	{
		_mecanimEventEmitterLogger = new _E438(this, LoggerMode.Add);
		if (animator == null)
		{
			Debug.LogWarning(_E914._E000(51335));
			base.enabled = false;
		}
		else if (animatorController == null)
		{
			Debug.LogWarning(_E914._E000(51559));
			base.enabled = false;
		}
	}

	private void _E000(string _E000)
	{
		if (this.m__E001 != null)
		{
			this.m__E001(_E000);
		}
	}

	private void Update()
	{
		if (!_E5BD.DisabledForNow && animator != null && animator.enabled && animator.updateMode != AnimatorUpdateMode.AnimatePhysics)
		{
			_E002();
		}
	}

	private void FixedUpdate()
	{
		if (!_E5BD.DisabledForNow && animator != null && (!animator.enabled || animator.updateMode == AnimatorUpdateMode.AnimatePhysics))
		{
			_E002();
		}
	}

	public void _E001()
	{
		if (animator != null)
		{
			_E002();
		}
	}

	private void _E002()
	{
		this.m__E000.Clear();
		GetMecanimEvents(this.m__E000);
		for (int i = 0; i < this.m__E000.Count; i++)
		{
			MecanimEvent mecanimEvent = this.m__E000[i];
			bool flag = mecanimEvent.condition._E000(animator);
			_mecanimEventEmitterLogger._E000(mecanimEvent, flag);
			if (!flag)
			{
				continue;
			}
			MecanimEvent._E001(mecanimEvent);
			switch (emitType)
			{
			case MecanimEventEmitTypes.Upwards:
				if (mecanimEvent.paramType != MecanimEventParamTypes.None)
				{
					SendMessageUpwards(mecanimEvent.functionName, mecanimEvent.parameter, SendMessageOptions.DontRequireReceiver);
					_E000(mecanimEvent.functionName);
				}
				else
				{
					SendMessageUpwards(mecanimEvent.functionName, SendMessageOptions.DontRequireReceiver);
					_E000(mecanimEvent.functionName);
				}
				break;
			case MecanimEventEmitTypes.Broadcast:
				if (mecanimEvent.paramType != MecanimEventParamTypes.None)
				{
					BroadcastMessage(mecanimEvent.functionName, mecanimEvent.parameter, SendMessageOptions.DontRequireReceiver);
					_E000(mecanimEvent.functionName);
				}
				else
				{
					BroadcastMessage(mecanimEvent.functionName, SendMessageOptions.DontRequireReceiver);
					_E000(mecanimEvent.functionName);
				}
				break;
			default:
				if (mecanimEvent.paramType != MecanimEventParamTypes.None)
				{
					SendMessage(mecanimEvent.functionName, mecanimEvent.parameter, SendMessageOptions.DontRequireReceiver);
					_E000(mecanimEvent.functionName);
				}
				else
				{
					SendMessage(mecanimEvent.functionName, SendMessageOptions.DontRequireReceiver);
					_E000(mecanimEvent.functionName);
				}
				break;
			}
		}
	}

	protected virtual void GetMecanimEvents(List<MecanimEvent> results)
	{
		_E439._E003(results, animatorController.GetInstanceID(), animator);
	}
}
