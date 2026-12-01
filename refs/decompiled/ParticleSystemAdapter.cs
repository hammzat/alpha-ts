using UnityEngine;

public class ParticleSystemAdapter : Emitter
{
	public ParticleSystem ParticleSystemObject;

	public RundomRange Lifetime;

	public RundomRange Speed;

	public RundomRange Size;

	public bool RotationRandom;

	public float Rotation;

	public Color32 Color;

	private void Awake()
	{
		if (ParticleSystemObject == null)
		{
			ParticleSystemObject = GetComponent<ParticleSystem>();
		}
		Lifetime._E000();
		Speed._E000();
		Size._E000();
	}

	public override void _E2D9(Vector3 _E000, Vector3 _E001)
	{
		float value = Lifetime.Value;
		float value2 = Speed.Value;
		float value3 = Size.Value;
		float rotation = ((!RotationRandom) ? Rotation : _E5B0._E009());
		ParticleSystemObject.Emit(new ParticleSystem.EmitParams
		{
			position = _E000,
			startLifetime = value,
			velocity = _E001 * value2,
			randomSeed = _E5B0._E005(),
			startColor = Color,
			startSize = value3,
			rotation = rotation
		}, 1);
	}

	public void _E000(Vector3 _E000, Vector3 _E001, float _E002)
	{
		float value = Lifetime.Value;
		float value2 = Speed.Value;
		float value3 = Size.Value;
		float rotation = ((!RotationRandom) ? Rotation : _E5B0._E009());
		value3 *= _E002;
		ParticleSystemObject.Emit(new ParticleSystem.EmitParams
		{
			position = _E000,
			startLifetime = value,
			velocity = _E001 * value2,
			randomSeed = _E5B0._E005(),
			startColor = Color,
			startSize = value3,
			rotation = rotation
		}, 1);
	}
}
