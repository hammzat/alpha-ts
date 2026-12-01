using System;
using System.Collections;
using UnityEngine;

namespace EFT.UGUI;

public sealed class EnvironmentUI : MonoBehaviourSingleton<EnvironmentUI>
{
	private const float m__E000 = 250f;

	[SerializeField]
	private GameObject _lamp;

	[SerializeField]
	private Light _lampLight;

	[SerializeField]
	private GameObject _caption;

	[SerializeField]
	private AnimationCurve _curve;

	[SerializeField]
	private Transform _cameraContainer;

	[SerializeField]
	private RectTransform _topGlow;

	private bool m__E001;

	public override void Awake()
	{
		base.Awake();
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	public void _E000()
	{
		_cameraContainer.localRotation = Quaternion.identity;
	}

	public void _E001()
	{
		if (!this.m__E001)
		{
			StopAllCoroutines();
			StartCoroutine(_E003(0f - _cameraContainer.localRotation.eulerAngles.y, 250f - _topGlow.anchoredPosition.y));
			_lamp.SetActive(value: true);
			_lampLight.enabled = true;
			_caption.SetActive(value: true);
			this.m__E001 = true;
		}
	}

	public void _E002()
	{
		bool flag = new System.Random().Next(0, 2) == 0;
		float min = ((!flag) ? (-110f) : 70f);
		float max = ((!flag) ? (-70f) : 110f);
		float num = ((!this.m__E001) ? 0f : (0f - _topGlow.anchoredPosition.y));
		StopAllCoroutines();
		StartCoroutine(_E003(UnityEngine.Random.Range(min, max), num));
		if (this.m__E001)
		{
			_lamp.SetActive(value: false);
			_lampLight.enabled = false;
			_caption.SetActive(value: false);
		}
		this.m__E001 = false;
	}

	private IEnumerator _E003(float _E000, float _E001)
	{
		float num = 0f;
		float y = _cameraContainer.localRotation.eulerAngles.y;
		float y2 = _topGlow.anchoredPosition.y;
		while (num <= 1f)
		{
			_cameraContainer.localRotation = Quaternion.Euler(0f, y + _curve.Evaluate(num) * _E000, 0f);
			_topGlow.anchoredPosition = new Vector2(_topGlow.anchoredPosition.x, y2 + num * _E001);
			num += 0.02f;
			yield return null;
		}
	}
}
