using UnityEngine;

namespace UnityTest;

public class CallTesting : MonoBehaviour
{
	public enum Functions
	{
		CallAfterSeconds,
		CallAfterFrames,
		Start,
		Update,
		FixedUpdate,
		LateUpdate,
		OnDestroy,
		OnEnable,
		OnDisable,
		OnControllerColliderHit,
		OnParticleCollision,
		OnJointBreak,
		OnBecameInvisible,
		OnBecameVisible,
		OnTriggerEnter,
		OnTriggerExit,
		OnTriggerStay,
		OnCollisionEnter,
		OnCollisionExit,
		OnCollisionStay,
		OnTriggerEnter2D,
		OnTriggerExit2D,
		OnTriggerStay2D,
		OnCollisionEnter2D,
		OnCollisionExit2D,
		OnCollisionStay2D
	}

	public enum Method
	{
		Pass,
		Fail
	}

	public int afterFrames;

	public float afterSeconds;

	public Functions callOnMethod = Functions.Start;

	public Method methodToCall;

	private int m__E000;

	private float m__E001;

	private void _E000(Functions _E000)
	{
		if (_E000 == callOnMethod)
		{
			if (methodToCall == Method.Pass)
			{
				_E582._E001(base.gameObject);
			}
			else
			{
				_E582._E005(base.gameObject);
			}
			afterFrames = 0;
			afterSeconds = 0f;
			this.m__E001 = float.PositiveInfinity;
			this.m__E000 = int.MinValue;
		}
	}

	public void Start()
	{
		this.m__E001 = Time.time;
		this.m__E000 = afterFrames;
		_E000(Functions.Start);
	}

	public void Update()
	{
		_E000(Functions.Update);
		_E002();
		_E001();
	}

	private void _E001()
	{
		if (afterFrames > 0 && this.m__E000 + afterFrames <= Time.frameCount)
		{
			_E000(Functions.CallAfterFrames);
		}
	}

	private void _E002()
	{
		if (this.m__E001 + afterSeconds <= Time.time)
		{
			_E000(Functions.CallAfterSeconds);
		}
	}

	public void OnDisable()
	{
		_E000(Functions.OnDisable);
	}

	public void OnEnable()
	{
		_E000(Functions.OnEnable);
	}

	public void OnDestroy()
	{
		_E000(Functions.OnDestroy);
	}

	public void FixedUpdate()
	{
		_E000(Functions.FixedUpdate);
	}

	public void LateUpdate()
	{
		_E000(Functions.LateUpdate);
	}

	public void OnControllerColliderHit()
	{
		_E000(Functions.OnControllerColliderHit);
	}

	public void OnParticleCollision()
	{
		_E000(Functions.OnParticleCollision);
	}

	public void OnJointBreak()
	{
		_E000(Functions.OnJointBreak);
	}

	public void OnBecameInvisible()
	{
		_E000(Functions.OnBecameInvisible);
	}

	public void OnBecameVisible()
	{
		_E000(Functions.OnBecameVisible);
	}

	public void OnTriggerEnter()
	{
		_E000(Functions.OnTriggerEnter);
	}

	public void OnTriggerExit()
	{
		_E000(Functions.OnTriggerExit);
	}

	public void OnTriggerStay()
	{
		_E000(Functions.OnTriggerStay);
	}

	public void OnCollisionEnter()
	{
		_E000(Functions.OnCollisionEnter);
	}

	public void OnCollisionExit()
	{
		_E000(Functions.OnCollisionExit);
	}

	public void OnCollisionStay()
	{
		_E000(Functions.OnCollisionStay);
	}

	public void OnTriggerEnter2D()
	{
		_E000(Functions.OnTriggerEnter2D);
	}

	public void OnTriggerExit2D()
	{
		_E000(Functions.OnTriggerExit2D);
	}

	public void OnTriggerStay2D()
	{
		_E000(Functions.OnTriggerStay2D);
	}

	public void OnCollisionEnter2D()
	{
		_E000(Functions.OnCollisionEnter2D);
	}

	public void OnCollisionExit2D()
	{
		_E000(Functions.OnCollisionExit2D);
	}

	public void OnCollisionStay2D()
	{
		_E000(Functions.OnCollisionStay2D);
	}
}
