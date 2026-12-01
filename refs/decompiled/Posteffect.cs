using System;
using UnityEngine;

[RequireComponent(typeof(Camera))]
[ExecuteInEditMode]
public class Posteffect : MonoBehaviour
{
	[SerializeField]
	protected Shader EffectShader;

	[SerializeField]
	protected string EffectValueName = _E914._E000(91816);

	[SerializeField]
	[Range(0f, 1f)]
	private float _effectAmount;

	protected Material EffectMaterial;

	public float EffectAmount
	{
		get
		{
			return _effectAmount;
		}
		set
		{
			_effectAmount = Mathf.Clamp01(value);
		}
	}

	protected virtual void Start()
	{
		if (!SystemInfo.supportsImageEffects)
		{
			base.enabled = false;
			return;
		}
		if (EffectShader == null)
		{
			Debug.Log(_E914._E000(92587));
			base.enabled = false;
		}
		else if (!EffectShader.isSupported)
		{
			Debug.Log(EffectShader.name + _E914._E000(92553));
			base.enabled = false;
		}
		EffectMaterial = new Material(EffectShader)
		{
			hideFlags = HideFlags.HideAndDontSave
		};
	}

	protected virtual void OnRenderImage(RenderTexture source, RenderTexture destanation)
	{
		if (Math.Abs(EffectAmount) < Mathf.Epsilon)
		{
			Graphics.Blit(source, destanation);
			return;
		}
		EffectMaterial.SetFloat(EffectValueName, EffectAmount);
		Graphics.Blit(source, destanation, EffectMaterial);
	}
}
