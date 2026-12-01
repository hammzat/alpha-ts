using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace UnityTest;

[Serializable]
public class AssertionComponent : MonoBehaviour, IAssertionComponentConfigurator
{
	[SerializeField]
	public float checkAfterTime = 1f;

	[SerializeField]
	public bool repeatCheckTime = true;

	[SerializeField]
	public float repeatEveryTime = 1f;

	[SerializeField]
	public int checkAfterFrames = 1;

	[SerializeField]
	public bool repeatCheckFrame = true;

	[SerializeField]
	public int repeatEveryFrame = 1;

	[SerializeField]
	public bool hasFailed;

	[SerializeField]
	public CheckMethod checkMethods = CheckMethod.Start;

	[SerializeField]
	private ActionBase m_ActionBase;

	[SerializeField]
	public int checksPerformed;

	private int m_CheckOnFrame;

	private string m_CreatedInFilePath = string.Empty;

	private int m_CreatedInFileLine = -1;

	public ActionBase Action
	{
		get
		{
			return m_ActionBase;
		}
		set
		{
			m_ActionBase = value;
			m_ActionBase.go = base.gameObject;
		}
	}

	public int UpdateCheckStartOnFrame
	{
		set
		{
			checkAfterFrames = value;
		}
	}

	public int UpdateCheckRepeatFrequency
	{
		set
		{
			repeatEveryFrame = value;
		}
	}

	public bool UpdateCheckRepeat
	{
		set
		{
			repeatCheckFrame = value;
		}
	}

	public float TimeCheckStartAfter
	{
		set
		{
			checkAfterTime = value;
		}
	}

	public float TimeCheckRepeatFrequency
	{
		set
		{
			repeatEveryTime = value;
		}
	}

	public bool TimeCheckRepeat
	{
		set
		{
			repeatCheckTime = value;
		}
	}

	public AssertionComponent Component => this;

	public UnityEngine.Object _E000()
	{
		return this;
	}

	public string _E001()
	{
		if (!string.IsNullOrEmpty(m_CreatedInFilePath))
		{
			int startIndex = m_CreatedInFilePath.LastIndexOf(_E914._E000(835)) + 1;
			return string.Format(_E914._E000(57765), m_CreatedInFilePath.Substring(startIndex), m_CreatedInFileLine, m_CreatedInFilePath);
		}
		return string.Empty;
	}

	public void Awake()
	{
		if (!UnityEngine.Debug.isDebugBuild)
		{
			UnityEngine.Object.Destroy(this);
		}
		_E002();
	}

	public void OnValidate()
	{
		if (Application.isEditor)
		{
			_E002();
		}
	}

	private void _E002()
	{
		if (m_ActionBase == null)
		{
			return;
		}
		IEnumerable<UnityEngine.Object> source = from _E000 in Resources.FindObjectsOfTypeAll(typeof(AssertionComponent))
			where ((AssertionComponent)_E000).m_ActionBase == m_ActionBase && _E000 != this
			select _E000;
		if (source.Any())
		{
			if (source.Count() > 1)
			{
				UnityEngine.Debug.LogWarning(_E914._E000(57753));
			}
			AssertionComponent assertionComponent = source.First() as AssertionComponent;
			m_ActionBase = assertionComponent.m_ActionBase._E002(assertionComponent.gameObject, base.gameObject);
		}
	}

	public void Start()
	{
		_E005(CheckMethod.Start);
		if (_E006(CheckMethod.AfterPeriodOfTime))
		{
			StartCoroutine(_E914._E000(58970));
		}
		if (_E006(CheckMethod.Update))
		{
			m_CheckOnFrame = Time.frameCount + checkAfterFrames;
		}
	}

	public IEnumerator _E003()
	{
		yield return new WaitForSeconds(checkAfterTime);
		_E005(CheckMethod.AfterPeriodOfTime);
		while (repeatCheckTime)
		{
			yield return new WaitForSeconds(repeatEveryTime);
			_E005(CheckMethod.AfterPeriodOfTime);
		}
	}

	public bool _E004()
	{
		if (Time.frameCount > m_CheckOnFrame)
		{
			if (repeatCheckFrame)
			{
				m_CheckOnFrame += repeatEveryFrame;
			}
			else
			{
				m_CheckOnFrame = int.MaxValue;
			}
			return true;
		}
		return false;
	}

	public void OnDisable()
	{
		_E005(CheckMethod.OnDisable);
	}

	public void OnEnable()
	{
		_E005(CheckMethod.OnEnable);
	}

	public void OnDestroy()
	{
		_E005(CheckMethod.OnDestroy);
	}

	public void Update()
	{
		if (_E006(CheckMethod.Update) && _E004())
		{
			_E005(CheckMethod.Update);
		}
	}

	public void FixedUpdate()
	{
		_E005(CheckMethod.FixedUpdate);
	}

	public void LateUpdate()
	{
		_E005(CheckMethod.LateUpdate);
	}

	public void OnControllerColliderHit()
	{
		_E005(CheckMethod.OnControllerColliderHit);
	}

	public void OnParticleCollision()
	{
		_E005(CheckMethod.OnParticleCollision);
	}

	public void OnJointBreak()
	{
		_E005(CheckMethod.OnJointBreak);
	}

	public void OnBecameInvisible()
	{
		_E005(CheckMethod.OnBecameInvisible);
	}

	public void OnBecameVisible()
	{
		_E005(CheckMethod.OnBecameVisible);
	}

	public void OnTriggerEnter()
	{
		_E005(CheckMethod.OnTriggerEnter);
	}

	public void OnTriggerExit()
	{
		_E005(CheckMethod.OnTriggerExit);
	}

	public void OnTriggerStay()
	{
		_E005(CheckMethod.OnTriggerStay);
	}

	public void OnCollisionEnter()
	{
		_E005(CheckMethod.OnCollisionEnter);
	}

	public void OnCollisionExit()
	{
		_E005(CheckMethod.OnCollisionExit);
	}

	public void OnCollisionStay()
	{
		_E005(CheckMethod.OnCollisionStay);
	}

	public void OnTriggerEnter2D()
	{
		_E005(CheckMethod.OnTriggerEnter2D);
	}

	public void OnTriggerExit2D()
	{
		_E005(CheckMethod.OnTriggerExit2D);
	}

	public void OnTriggerStay2D()
	{
		_E005(CheckMethod.OnTriggerStay2D);
	}

	public void OnCollisionEnter2D()
	{
		_E005(CheckMethod.OnCollisionEnter2D);
	}

	public void OnCollisionExit2D()
	{
		_E005(CheckMethod.OnCollisionExit2D);
	}

	public void OnCollisionStay2D()
	{
		_E005(CheckMethod.OnCollisionStay2D);
	}

	private void _E005(CheckMethod _E000)
	{
		if (_E006(_E000))
		{
			_E57A._E001(this);
		}
	}

	public bool _E006(CheckMethod _E000)
	{
		return _E000 == (checkMethods & _E000);
	}

	public static _E000 _E007<_E000>(CheckMethod _E000, GameObject _E001, string _E002) where _E000 : ActionBase
	{
		IAssertionComponentConfigurator assertionComponentConfigurator;
		return _E008<_E000>(out assertionComponentConfigurator, _E000, _E001, _E002);
	}

	public static _E000 _E008<_E000>(out IAssertionComponentConfigurator _E000, CheckMethod _E001, GameObject _E002, string _E003) where _E000 : ActionBase
	{
		return _E00D<_E000>(out _E000, _E001, _E002, _E003);
	}

	public static _E000 _E009<_E000>(CheckMethod _E000, GameObject _E001, string _E002, GameObject _E003, string _E004) where _E000 : ComparerBase
	{
		IAssertionComponentConfigurator assertionComponentConfigurator;
		return _E00A<_E000>(out assertionComponentConfigurator, _E000, _E001, _E002, _E003, _E004);
	}

	public static _E000 _E00A<_E000>(out IAssertionComponentConfigurator _E000, CheckMethod _E001, GameObject _E002, string _E003, GameObject _E004, string _E005) where _E000 : ComparerBase
	{
		_E000 val = _E00D<_E000>(out _E000, _E001, _E002, _E003);
		val.compareToType = ComparerBase.CompareToType.CompareToObject;
		val.other = _E004;
		val.otherPropertyPath = _E005;
		return val;
	}

	public static _E000 _E00B<_E000>(CheckMethod _E000, GameObject _E001, string _E002, object _E003) where _E000 : ComparerBase
	{
		IAssertionComponentConfigurator assertionComponentConfigurator;
		return _E00C<_E000>(out assertionComponentConfigurator, _E000, _E001, _E002, _E003);
	}

	public static _E000 _E00C<_E000>(out IAssertionComponentConfigurator _E000, CheckMethod _E001, GameObject _E002, string _E003, object _E004) where _E000 : ComparerBase
	{
		_E000 val = _E00D<_E000>(out _E000, _E001, _E002, _E003);
		if (_E004 == null)
		{
			val.compareToType = ComparerBase.CompareToType.CompareToNull;
			return val;
		}
		val.compareToType = ComparerBase.CompareToType.CompareToConstantValue;
		val.ConstValue = _E004;
		return val;
	}

	private static _E000 _E00D<_E000>(out IAssertionComponentConfigurator _E000, CheckMethod _E001, GameObject _E002, string _E003) where _E000 : ActionBase
	{
		AssertionComponent assertionComponent = _E002.AddComponent<AssertionComponent>();
		assertionComponent.checkMethods = _E001;
		_E000 result = (_E000)(assertionComponent.Action = ScriptableObject.CreateInstance<_E000>());
		assertionComponent.Action.go = _E002;
		assertionComponent.Action.thisPropertyPath = _E003;
		_E000 = assertionComponent;
		StackTrace stackTrace = new StackTrace(fNeedFileInfo: true);
		string fileName = stackTrace.GetFrame(0).GetFileName();
		for (int i = 1; i < stackTrace.FrameCount; i++)
		{
			StackFrame frame = stackTrace.GetFrame(i);
			if (frame.GetFileName() != fileName)
			{
				string createdInFilePath = frame.GetFileName().Substring(Application.dataPath.Length - _E914._E000(58952).Length);
				assertionComponent.m_CreatedInFilePath = createdInFilePath;
				assertionComponent.m_CreatedInFileLine = frame.GetFileLineNumber();
				break;
			}
		}
		return result;
	}

	[CompilerGenerated]
	private bool _E00E(UnityEngine.Object _E000)
	{
		return ((AssertionComponent)_E000).m_ActionBase == m_ActionBase && _E000 != this;
	}
}
