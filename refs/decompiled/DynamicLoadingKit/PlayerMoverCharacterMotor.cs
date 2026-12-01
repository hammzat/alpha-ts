using System;
using System.Collections.Generic;
using UnityEngine;

namespace DynamicLoadingKit;

[AddComponentMenu("Dynamic Loading Kit/CharacterControl/Player Mover Character Motor")]
[RequireComponent(typeof(CharacterController))]
public class PlayerMoverCharacterMotor : PlayerMover
{
	[Serializable]
	public class CharacterMotorMovement
	{
		public float maxForwardSpeed = 10f;

		public float maxSidewaysSpeed = 10f;

		public float maxBackwardsSpeed = 10f;

		public AnimationCurve slopeSpeedMultiplier = new AnimationCurve(new Keyframe(-90f, 1f), new Keyframe(0f, 1f), new Keyframe(90f, 0f));

		public float maxGroundAcceleration = 30f;

		public float maxAirAcceleration = 20f;

		public float gravity = 10f;

		public float maxFallSpeed = 20f;

		[NonSerialized]
		[HideInInspector]
		public CollisionFlags collisionFlags;

		[NonSerialized]
		[HideInInspector]
		public Vector3 velocity;

		[NonSerialized]
		[HideInInspector]
		public Vector3 frameVelocity = Vector3.zero;

		[NonSerialized]
		[HideInInspector]
		public Vector3 hitPoint = Vector3.zero;

		[NonSerialized]
		[HideInInspector]
		public Vector3 lastHitPoint = new Vector3(float.PositiveInfinity, 0f, 0f);
	}

	public enum MovementTransferOnJump
	{
		None,
		InitTransfer,
		PermaTransfer,
		PermaLocked
	}

	[Serializable]
	public class CharacterMotorJumping
	{
		public bool enabled = true;

		public float baseHeight = 1f;

		public float extraHeight = 4.1f;

		public float perpAmount;

		public float steepPerpAmount = 0.5f;

		[NonSerialized]
		[HideInInspector]
		public bool jumping;

		[NonSerialized]
		[HideInInspector]
		public bool holdingJumpButton;

		[NonSerialized]
		[HideInInspector]
		public float lastStartTime;

		[NonSerialized]
		[HideInInspector]
		public float lastButtonDownTime = -100f;

		[NonSerialized]
		[HideInInspector]
		public Vector3 jumpDir = Vector3.up;
	}

	[Serializable]
	public class CharacterMotorMovingPlatform
	{
		public bool enabled = true;

		public MovementTransferOnJump movementTransfer = MovementTransferOnJump.PermaTransfer;

		[NonSerialized]
		[HideInInspector]
		public Transform hitPlatform;

		[NonSerialized]
		[HideInInspector]
		public Transform activePlatform;

		[NonSerialized]
		[HideInInspector]
		public Vector3 activeLocalPoint;

		[NonSerialized]
		[HideInInspector]
		public Vector3 activeGlobalPoint;

		[NonSerialized]
		[HideInInspector]
		public Quaternion activeLocalRotation;

		[NonSerialized]
		[HideInInspector]
		public Quaternion activeGlobalRotation;

		[NonSerialized]
		[HideInInspector]
		public Matrix4x4 lastMatrix;

		[NonSerialized]
		[HideInInspector]
		public Vector3 platformVelocity;

		[NonSerialized]
		[HideInInspector]
		public bool newPlatform;
	}

	[Serializable]
	public class CharacterMotorSliding
	{
		public bool enabled = true;

		public float slidingSpeed = 15f;

		public float sidewaysControl = 1f;

		public float speedControl = 0.4f;
	}

	public bool canControl = true;

	public bool useFixedUpdate = true;

	[NonSerialized]
	[HideInInspector]
	public Vector3 inputMoveDirection = Vector3.zero;

	[NonSerialized]
	[HideInInspector]
	public bool inputJump;

	private bool m__E000;

	private WaitForFixedUpdate m__E001;

	[SerializeField]
	private CharacterMotorMovement movement = new CharacterMotorMovement();

	[SerializeField]
	private CharacterMotorJumping jumping = new CharacterMotorJumping();

	[SerializeField]
	private CharacterMotorMovingPlatform movingPlatform = new CharacterMotorMovingPlatform();

	[SerializeField]
	private CharacterMotorSliding sliding = new CharacterMotorSliding();

	[NonSerialized]
	[HideInInspector]
	public bool grounded = true;

	[NonSerialized]
	[HideInInspector]
	private Vector3 m__E002 = Vector3.zero;

	private Vector3 m__E003 = Vector3.zero;

	private Transform m__E004;

	private CharacterController m__E005;

	public sealed override bool PlayerMoved => true;

	private void Awake()
	{
		this.m__E005 = GetComponent<CharacterController>();
		this.m__E004 = base.transform;
	}

	public sealed override IEnumerator<YieldInstruction> MovePlayerByAmount(Transform player, Vector3 amountToMovePlayer)
	{
		player.position += amountToMovePlayer;
		this.m__E000 = true;
		if (this.m__E001 == null)
		{
			this.m__E001 = new WaitForFixedUpdate();
		}
		yield return this.m__E001;
		this.m__E000 = false;
	}

	public sealed override IEnumerator<YieldInstruction> MovePlayerToPosition(Transform player, Vector3 position)
	{
		player.position = position;
		this.m__E000 = true;
		if (this.m__E001 == null)
		{
			this.m__E001 = new WaitForFixedUpdate();
		}
		yield return this.m__E001;
		this.m__E000 = false;
	}

	private void _E000()
	{
		if (this.m__E000)
		{
			return;
		}
		Vector3 velocity = movement.velocity;
		velocity = _E001(velocity);
		velocity = _E002(velocity);
		Vector3 zero = Vector3.zero;
		if (_E004())
		{
			Vector3 vector = movingPlatform.activePlatform.TransformPoint(movingPlatform.activeLocalPoint);
			zero = vector - movingPlatform.activeGlobalPoint;
			if (zero != Vector3.zero)
			{
				this.m__E005.Move(zero);
			}
			Quaternion quaternion = movingPlatform.activePlatform.rotation * movingPlatform.activeLocalRotation;
			float y = (quaternion * Quaternion.Inverse(movingPlatform.activeGlobalRotation)).eulerAngles.y;
			if (y != 0f)
			{
				this.m__E004.Rotate(0f, y, 0f);
			}
		}
		Vector3 position = this.m__E004.position;
		Vector3 motion = velocity * Time.deltaTime;
		float num = Mathf.Max(this.m__E005.stepOffset, new Vector3(motion.x, 0f, motion.z).magnitude);
		if (grounded)
		{
			motion -= num * Vector3.up;
		}
		movingPlatform.hitPlatform = null;
		this.m__E002 = Vector3.zero;
		movement.collisionFlags = this.m__E005.Move(motion);
		movement.lastHitPoint = movement.hitPoint;
		this.m__E003 = this.m__E002;
		if (movingPlatform.enabled && movingPlatform.activePlatform != movingPlatform.hitPlatform && movingPlatform.hitPlatform != null)
		{
			movingPlatform.activePlatform = movingPlatform.hitPlatform;
			movingPlatform.lastMatrix = movingPlatform.hitPlatform.localToWorldMatrix;
			movingPlatform.newPlatform = true;
		}
		Vector3 vector2 = new Vector3(velocity.x, 0f, velocity.z);
		movement.velocity = (this.m__E004.position - position) / Time.deltaTime;
		Vector3 lhs = new Vector3(movement.velocity.x, 0f, movement.velocity.z);
		if (vector2 == Vector3.zero)
		{
			movement.velocity = new Vector3(0f, movement.velocity.y, 0f);
		}
		else
		{
			float value = Vector3.Dot(lhs, vector2) / vector2.sqrMagnitude;
			movement.velocity = vector2 * Mathf.Clamp01(value) + movement.velocity.y * Vector3.up;
		}
		if ((double)movement.velocity.y < (double)velocity.y - 0.001)
		{
			if (movement.velocity.y < 0f)
			{
				movement.velocity.y = velocity.y;
			}
			else
			{
				jumping.holdingJumpButton = false;
			}
		}
		if (grounded && !_E007())
		{
			grounded = false;
			if (movingPlatform.enabled && (movingPlatform.movementTransfer == MovementTransferOnJump.InitTransfer || movingPlatform.movementTransfer == MovementTransferOnJump.PermaTransfer))
			{
				movement.frameVelocity = movingPlatform.platformVelocity;
				movement.velocity += movingPlatform.platformVelocity;
			}
			SendMessage(_E914._E000(17865), SendMessageOptions.DontRequireReceiver);
			this.m__E004.position += num * Vector3.up;
		}
		else if (!grounded && _E007())
		{
			grounded = true;
			jumping.jumping = false;
			StartCoroutine(_E003());
			SendMessage(_E914._E000(17842), SendMessageOptions.DontRequireReceiver);
		}
		if (_E004())
		{
			movingPlatform.activeGlobalPoint = this.m__E004.position + Vector3.up * (this.m__E005.center.y - this.m__E005.height * 0.5f + this.m__E005.radius);
			movingPlatform.activeLocalPoint = movingPlatform.activePlatform.InverseTransformPoint(movingPlatform.activeGlobalPoint);
			movingPlatform.activeGlobalRotation = this.m__E004.rotation;
			movingPlatform.activeLocalRotation = Quaternion.Inverse(movingPlatform.activePlatform.rotation) * movingPlatform.activeGlobalRotation;
		}
	}

	private void FixedUpdate()
	{
		if (movingPlatform.enabled)
		{
			if (movingPlatform.activePlatform != null)
			{
				if (!movingPlatform.newPlatform)
				{
					movingPlatform.platformVelocity = (movingPlatform.activePlatform.localToWorldMatrix.MultiplyPoint3x4(movingPlatform.activeLocalPoint) - movingPlatform.lastMatrix.MultiplyPoint3x4(movingPlatform.activeLocalPoint)) / Time.deltaTime;
				}
				movingPlatform.lastMatrix = movingPlatform.activePlatform.localToWorldMatrix;
				movingPlatform.newPlatform = false;
			}
			else
			{
				movingPlatform.platformVelocity = Vector3.zero;
			}
		}
		if (useFixedUpdate)
		{
			_E000();
		}
	}

	private void Update()
	{
		if (!useFixedUpdate)
		{
			_E000();
		}
	}

	private Vector3 _E001(Vector3 _E000)
	{
		if (!canControl)
		{
			inputMoveDirection = Vector3.zero;
		}
		Vector3 normalized;
		if (grounded && _E00E())
		{
			normalized = new Vector3(this.m__E002.x, 0f, this.m__E002.z).normalized;
			Vector3 vector = Vector3.Project(inputMoveDirection, normalized);
			normalized = normalized + vector * sliding.speedControl + (inputMoveDirection - vector) * sliding.sidewaysControl;
			normalized *= sliding.slidingSpeed;
		}
		else
		{
			normalized = _E005();
		}
		if (movingPlatform.enabled && movingPlatform.movementTransfer == MovementTransferOnJump.PermaTransfer)
		{
			normalized += movement.frameVelocity;
			normalized.y = 0f;
		}
		if (grounded)
		{
			normalized = _E006(normalized, this.m__E002);
		}
		else
		{
			_E000.y = 0f;
		}
		float num = _E008(grounded) * Time.deltaTime;
		Vector3 vector2 = normalized - _E000;
		if (vector2.sqrMagnitude > num * num)
		{
			vector2 = vector2.normalized * num;
		}
		if (grounded || canControl)
		{
			_E000 += vector2;
		}
		if (grounded)
		{
			_E000.y = Mathf.Min(_E000.y, 0f);
		}
		return _E000;
	}

	private Vector3 _E002(Vector3 _E000)
	{
		if (!inputJump || !canControl)
		{
			jumping.holdingJumpButton = false;
			jumping.lastButtonDownTime = -100f;
		}
		if (inputJump && jumping.lastButtonDownTime < 0f && canControl)
		{
			jumping.lastButtonDownTime = Time.time;
		}
		if (grounded)
		{
			_E000.y = Mathf.Min(0f, _E000.y) - movement.gravity * Time.deltaTime;
		}
		else
		{
			_E000.y = movement.velocity.y - movement.gravity * Time.deltaTime;
			if (jumping.jumping && jumping.holdingJumpButton && Time.time < jumping.lastStartTime + jumping.extraHeight / _E009(jumping.baseHeight))
			{
				_E000 += jumping.jumpDir * movement.gravity * Time.deltaTime;
			}
			_E000.y = Mathf.Max(_E000.y, 0f - movement.maxFallSpeed);
		}
		if (grounded)
		{
			if (jumping.enabled && canControl && (double)(Time.time - jumping.lastButtonDownTime) < 0.2)
			{
				grounded = false;
				jumping.jumping = true;
				jumping.lastStartTime = Time.time;
				jumping.lastButtonDownTime = -100f;
				jumping.holdingJumpButton = true;
				if (_E00E())
				{
					jumping.jumpDir = Vector3.Slerp(Vector3.up, this.m__E002, jumping.steepPerpAmount);
				}
				else
				{
					jumping.jumpDir = Vector3.Slerp(Vector3.up, this.m__E002, jumping.perpAmount);
				}
				_E000.y = 0f;
				_E000 += jumping.jumpDir * _E009(jumping.baseHeight);
				if (movingPlatform.enabled && (movingPlatform.movementTransfer == MovementTransferOnJump.InitTransfer || movingPlatform.movementTransfer == MovementTransferOnJump.PermaTransfer))
				{
					movement.frameVelocity = movingPlatform.platformVelocity;
					_E000 += movingPlatform.platformVelocity;
				}
				SendMessage(_E914._E000(17851), SendMessageOptions.DontRequireReceiver);
			}
			else
			{
				jumping.holdingJumpButton = false;
			}
		}
		return _E000;
	}

	public void OnControllerColliderHit(ControllerColliderHit hit)
	{
		if (hit.normal.y > 0f && hit.normal.y > this.m__E002.y && hit.moveDirection.y < 0f)
		{
			if ((double)(hit.point - movement.lastHitPoint).sqrMagnitude > 0.001 || this.m__E003 == Vector3.zero)
			{
				this.m__E002 = hit.normal;
			}
			else
			{
				this.m__E002 = this.m__E003;
			}
			movingPlatform.hitPlatform = hit.collider.transform;
			movement.hitPoint = hit.point;
			movement.frameVelocity = Vector3.zero;
		}
	}

	private IEnumerator<YieldInstruction> _E003()
	{
		if (!movingPlatform.enabled || (movingPlatform.movementTransfer != MovementTransferOnJump.InitTransfer && movingPlatform.movementTransfer != MovementTransferOnJump.PermaTransfer))
		{
			yield break;
		}
		if (movingPlatform.newPlatform)
		{
			Transform activePlatform = movingPlatform.activePlatform;
			yield return new WaitForFixedUpdate();
			yield return new WaitForFixedUpdate();
			if (grounded && activePlatform == movingPlatform.activePlatform)
			{
				yield return null;
			}
		}
		movement.velocity -= movingPlatform.platformVelocity;
	}

	private bool _E004()
	{
		return movingPlatform.enabled && (grounded || movingPlatform.movementTransfer == MovementTransferOnJump.PermaLocked) && movingPlatform.activePlatform != null;
	}

	private Vector3 _E005()
	{
		Vector3 vector = this.m__E004.InverseTransformDirection(inputMoveDirection);
		float num = _E011(vector);
		if (grounded)
		{
			float time = Mathf.Asin(movement.velocity.normalized.y) * 57.29578f;
			num *= movement.slopeSpeedMultiplier.Evaluate(time);
		}
		return this.m__E004.TransformDirection(vector * num);
	}

	private Vector3 _E006(Vector3 _E000, Vector3 _E001)
	{
		Vector3 lhs = Vector3.Cross(Vector3.up, _E000);
		return Vector3.Cross(lhs, _E001).normalized * _E000.magnitude;
	}

	private bool _E007()
	{
		return (double)this.m__E002.y > 0.01;
	}

	public float _E008(bool _E000)
	{
		if (_E000)
		{
			return movement.maxGroundAcceleration;
		}
		return movement.maxAirAcceleration;
	}

	public float _E009(float _E000)
	{
		return Mathf.Sqrt(2f * _E000 * movement.gravity);
	}

	public bool _E00A()
	{
		return jumping.jumping;
	}

	public bool _E00B()
	{
		return grounded && sliding.enabled && _E00E();
	}

	public bool _E00C()
	{
		return (movement.collisionFlags & CollisionFlags.Above) != 0;
	}

	public bool _E00D()
	{
		return grounded;
	}

	public bool _E00E()
	{
		return this.m__E002.y <= Mathf.Cos(this.m__E005.slopeLimit * ((float)Math.PI / 180f));
	}

	public Vector3 _E00F()
	{
		return inputMoveDirection;
	}

	public void _E010(bool _E000)
	{
		canControl = _E000;
	}

	public float _E011(Vector3 _E000)
	{
		if (_E000 == Vector3.zero)
		{
			return 0f;
		}
		float num = ((!(_E000.z > 0f)) ? movement.maxBackwardsSpeed : movement.maxForwardSpeed) / movement.maxSidewaysSpeed;
		Vector3 normalized = new Vector3(_E000.x, 0f, _E000.z / num).normalized;
		return new Vector3(normalized.x, 0f, normalized.z * num).magnitude * movement.maxSidewaysSpeed;
	}

	public void _E012(Vector3 _E000)
	{
		grounded = false;
		movement.velocity = _E000;
		movement.frameVelocity = Vector3.zero;
		SendMessage(_E914._E000(17852));
	}
}
