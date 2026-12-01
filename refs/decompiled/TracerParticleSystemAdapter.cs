using System.Collections;
using UnityEngine;

public class TracerParticleSystemAdapter : Emitter
{
	public ParticleSystem ParticleSystemObject;

	public ParticleSystemRenderer ParticleSystemRenderer;

	public float Speed = 1f;

	public float Size = 1f;

	public float Length = 1f;

	private void Awake()
	{
		if (ParticleSystemObject == null)
		{
			ParticleSystemObject = GetComponent<ParticleSystem>();
		}
		if (ParticleSystemRenderer == null)
		{
			ParticleSystemRenderer = GetComponent<ParticleSystemRenderer>();
		}
	}

	public void _E000(Vector3 _E000, Vector3 _E001, float _E002, float _E003, float _E004, Color _E005, AnimationCurve _E006)
	{
		StartCoroutine(this._E001(_E004));
		ParticleSystemRenderer.lengthScale = _E002 * Length;
		ParticleSystem.SizeOverLifetimeModule sizeOverLifetime = ParticleSystemObject.sizeOverLifetime;
		sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, _E006);
		ParticleSystemRenderer.material.SetVector(_E914._E000(18332), _E005);
		ParticleSystemObject.Emit(new ParticleSystem.EmitParams
		{
			position = _E000,
			startLifetime = _E003,
			velocity = _E001 * Speed * _E002,
			startSize = Size
		}, 1);
	}

	private IEnumerator _E001(float _E000)
	{
		yield return new WaitForSeconds(_E000);
	}
}
