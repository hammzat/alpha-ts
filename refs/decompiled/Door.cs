using System.Collections;
using UnityEngine;

public class Door : WorldInteractiveObject
{
	private new BrokenDoor m__E000;

	public bool CanBeBreached = true;

	[Space(10f)]
	public AnimationCurve KickCurve = new AnimationCurve(new Keyframe(0f, 0f, 1f, 1f), new Keyframe(0.5f, 1f, 1f, 1f));

	public ParticleSystem HitEffect;

	public AudioClip HitClip;

	public AudioClip BreachSound;

	public override EDoorState DoorState
	{
		get
		{
			return _doorState;
		}
		set
		{
			_doorState = value;
			if (!(Obstacle == null))
			{
				if (value == EDoorState.Open)
				{
					Obstacle.enabled = true;
					NavMeshObstacle obstacle = Obstacle;
					bool flag = true;
					Obstacle.carveOnlyStationary = flag;
					obstacle.carving = flag;
				}
				if (value == EDoorState.Shut)
				{
					Obstacle.enabled = false;
				}
			}
		}
	}

	public new bool _E000(Vector3 _E000)
	{
		Vector3 vector = base.transform.TransformPoint(viewTarget1) - _E000;
		Vector3 vector2 = GetDoorRotation(GetAngle(EDoorState.Shut)) * WorldInteractiveObject.GetRotationAxis(DoorForward, base.transform);
		Vector3 vector3 = GetDoorRotation(GetAngle(EDoorState.Open)) * WorldInteractiveObject.GetRotationAxis(DoorForward, base.transform);
		Vector3 vector4 = vector2 + vector3;
		float num = Vector2.Dot(new Vector2(vector.x, vector.z).normalized, new Vector2(vector4.x, vector4.z).normalized);
		return num > 0f && CanBeBreached && Operatable;
	}

	public void _E001(Vector3 _E000)
	{
		if (this._E000(_E000))
		{
			StartCoroutine(_E002());
			if ((bool)this.m__E000)
			{
				this.m__E000._E001(_E000);
			}
			if (BreachSound != null)
			{
				Vector3 vector = base.transform.TransformPoint(viewTarget1);
				Vector3 vector2 = _E000 - vector;
				_E049<BetterAudio>.Instance._E00B(vector + vector2.normalized / 3f, BreachSound, _E6C3._E00A(base.transform.position), BetterAudio.AudioSourceGroupType.Impacts, 60, 1f, _E006: true);
			}
		}
		else
		{
			if (HitEffect != null)
			{
				HitEffect.Play();
			}
			if (HitClip != null)
			{
				Vector3 vector3 = base.transform.TransformPoint(viewTarget1);
				Vector3 vector4 = _E000 - vector3;
				_E049<BetterAudio>.Instance._E00B(vector3 + vector4.normalized / 3f, HitClip, 0f, BetterAudio.AudioSourceGroupType.Collisions, 40, 1f, _E006: true);
			}
			DoorState = base.FallbackState;
		}
	}

	private IEnumerator _E002()
	{
		float num = 0f;
		float angle = GetAngle(EDoorState.Open);
		float currentAngle = base.CurrentAngle;
		DoorState = EDoorState.Interacting;
		float num2 = Mathf.DeltaAngle(base.CurrentAngle, angle);
		while (num < KickCurve[KickCurve.length - 1].time)
		{
			base.CurrentAngle = currentAngle + KickCurve.Evaluate(num) * num2;
			num += Time.deltaTime;
			yield return null;
		}
		DoorState = EDoorState.Open;
	}

	protected override void Start()
	{
		Obstacle = base.transform.parent.gameObject.GetComponentInChildren<NavMeshObstacle>(includeInactive: true);
		if (Obstacle == null)
		{
			Debug.LogError(_E914._E000(10265) + Id + _E914._E000(10488));
		}
		else
		{
			NavMeshObstacle obstacle = Obstacle;
			bool carving = (int)(DoorState & EDoorState.Locked) > 0;
			Obstacle.carving = carving;
			obstacle.enabled = carving;
		}
		base.Start();
		this.m__E000 = base.transform.parent.GetComponentInChildren<BrokenDoor>(includeInactive: true);
		if ((bool)this.m__E000)
		{
			this.m__E000._E000();
		}
	}

	public _E236 _E003(Vector3 _E000)
	{
		Vector3 interactionPosition = _E004(_E000);
		Vector3 viewTarget = _E0C0(_E000);
		Vector3 vector = WorldInteractiveObject.GetRotationAxis(DoorForward, base.transform) * 0.5f + base.transform.position;
		viewTarget.x = vector.x;
		viewTarget.z = vector.z;
		return new _E236
		{
			InteractionPosition = interactionPosition,
			Grip = null,
			AnimationId = 0,
			ViewTarget = viewTarget,
			Snap = ((DoorState & Snap) != 0),
			InitialState = DoorState,
			ZeroPitch = true
		};
	}

	private new Vector3 _E004(Vector3 _E000)
	{
		Vector3 rotationAxis = WorldInteractiveObject.GetRotationAxis(DoorForward, base.transform);
		Vector3 vector = Vector3.Cross(rotationAxis, Vector3.up);
		Vector3 vector2 = base.transform.position + vector * 1.3f + rotationAxis * 0.5f;
		vector2.y = _E000.y;
		Vector3 vector3 = base.transform.position - vector * 1.3f + rotationAxis * 0.5f;
		vector3.y = _E000.y;
		return (!(Vector3.Distance(vector2, _E000) < Vector3.Distance(vector3, _E000))) ? vector3 : vector2;
	}
}
