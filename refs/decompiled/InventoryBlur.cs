using System;
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class InventoryBlur : MonoBehaviour
{
	[Serializable]
	public enum Dimensions
	{
		_128 = 0x80,
		_256 = 0x100,
		_512 = 0x200,
		_1024 = 0x400,
		_2048 = 0x800
	}

	[Header("Blur Setup")]
	[Range(0f, 1f)]
	[SerializeField]
	private float _value;

	[SerializeField]
	private Material _material;

	[SerializeField]
	private Dimensions _upsampleTexDimension = Dimensions._512;

	[SerializeField]
	private Dimensions _downsampleTexDimension = Dimensions._256;

	[Range(1f, 8f)]
	[SerializeField]
	private int _blurCount = 4;

	[SerializeField]
	private float _time = 0.5f;

	private bool m__E000;

	public void _E000()
	{
		this.m__E000 = true;
	}

	public void _E001()
	{
		this.m__E000 = false;
	}

	public void Update()
	{
		if (this.m__E000)
		{
			_value = Mathf.Clamp01(_value + Time.deltaTime / _time);
			return;
		}
		_value = Mathf.Clamp01(_value - Time.deltaTime / _time);
		if (_value < Mathf.Epsilon)
		{
			_value = 0f;
			base.enabled = false;
		}
	}

	protected void OnRenderImage(RenderTexture source, RenderTexture destanation)
	{
		if (Mathf.Abs(_value) < Mathf.Epsilon)
		{
			Graphics.Blit(source, destanation);
			return;
		}
		RenderTexture temporary = RenderTexture.GetTemporary((int)_upsampleTexDimension, (int)_upsampleTexDimension, 0);
		RenderTexture temporary2 = RenderTexture.GetTemporary((int)_downsampleTexDimension, (int)_downsampleTexDimension, 0);
		Graphics.Blit(source, temporary);
		for (int i = 0; i < _blurCount; i++)
		{
			Graphics.Blit(temporary, temporary2);
			Graphics.Blit(temporary2, temporary);
		}
		_material.SetTexture(_E914._E000(93446), temporary);
		_material.SetFloat(_E914._E000(94042), _value);
		Graphics.Blit(source, destanation, _material);
		RenderTexture.ReleaseTemporary(temporary);
		RenderTexture.ReleaseTemporary(temporary2);
	}
}
