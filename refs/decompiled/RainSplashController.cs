using UnityEngine;

public class RainSplashController : MonoBehaviour
{
	[SerializeField]
	private DepthPhotograper _depthPhoto;

	[SerializeField]
	private ParticleSystem _splashes;

	[SerializeField]
	private float _splashLifetime = 0.3f;

	[SerializeField]
	private Vector2 _particleSizeRange = new Vector2(0.01f, 0.08f);

	[SerializeField]
	private float _splashesOffset;

	[SerializeField]
	private float _maxDistance = 20f;

	[SerializeField]
	private float _maxGeneratedParticlesInFrame = 50f;

	[SerializeField]
	private AnimationCurve _falloffCurve;

	[SerializeField]
	private AnimationCurve _dispersionCurve;

	private Transform m__E000;

	private float _E001;

	public float Intensity
	{
		get
		{
			return _E001;
		}
		set
		{
			_E001 = Mathf.Clamp01(value);
		}
	}

	public void _E000(Camera _E000)
	{
		this.m__E000 = _E000.transform;
	}

	private void Update()
	{
		if (!(this.m__E000 == null))
		{
			int num = Mathf.FloorToInt(_maxGeneratedParticlesInFrame * _E001);
			for (int i = 0; i < num; i++)
			{
				Vector3 position = this.m__E000.position;
				float num2 = (1f - _dispersionCurve.Evaluate(Random.Range(0f, 1f))) * _maxDistance;
				Vector3 vector = new Vector3(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f)).normalized * num2;
				float num3 = 1f - _falloffCurve.Evaluate(num2 / _maxDistance);
				Vector3 vector2 = _depthPhoto._E004(position + vector);
				Color color = new Color(1f, 1f, 1f, Random.Range(num3 * 0.7f, num3));
				ParticleSystem.EmitParams emitParams = new ParticleSystem.EmitParams
				{
					position = vector2 + Vector3.up * _splashesOffset,
					velocity = Vector3.zero,
					startSize = Random.Range(_particleSizeRange.x, _particleSizeRange.y),
					startLifetime = Random.Range(_splashLifetime * 0.7f, _splashLifetime),
					startColor = color
				};
				_splashes.Emit(emitParams, 1);
			}
		}
	}
}
