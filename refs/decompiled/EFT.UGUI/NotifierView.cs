using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.UGUI;

public class NotifierView : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _E7E4
	{
		internal NotificationView _E000;

		internal void _E000()
		{
			Object.Destroy(this._E000.gameObject);
		}
	}

	[SerializeField]
	private NotificationView _notificationPrefab;

	[SerializeField]
	private RectTransform _container;

	[SerializeField]
	private float _animationTime = 0.5f;

	private _E6D2 m__E000;

	private Vector2 m__E001;

	private IEnumerator m__E002;

	private void OnEnable()
	{
		if (this.m__E000 != null)
		{
			this.m__E000._E000 += _E001;
		}
	}

	private void Awake()
	{
		this.m__E001 = _container.anchoredPosition;
	}

	public void _E000(_E6D2 _E000)
	{
		_E004();
		this.m__E000 = _E000;
		this.m__E000._E000 += _E001;
	}

	private void _E001(_E6C7 _E000)
	{
		_E002(_E000);
	}

	public void _E002(_E6C7 _E000)
	{
		NotificationView notificationView = Object.Instantiate(_notificationPrefab);
		notificationView.transform.SetParent(_container, worldPositionStays: false);
		notificationView.gameObject.SetActive(value: true);
		notificationView.Init(_E000, EFTHardSettings.Instance.StaticIcons._E002(_E000), delegate
		{
			Object.Destroy(notificationView.gameObject);
		});
		_container.anchoredPosition -= new Vector2(0f, (notificationView.transform as RectTransform).rect.height);
		if (this.m__E002 != null)
		{
			StopCoroutine(this.m__E002);
			this.m__E002 = null;
		}
		this.m__E002 = _E003(_container.anchoredPosition, this.m__E001, _animationTime);
		StartCoroutine(this.m__E002);
		if (_E049<GUISounds>.Instantiated)
		{
			_E049<GUISounds>.Instance._E006();
		}
	}

	private IEnumerator _E003(Vector2 _E000, Vector2 _E001, float _E002)
	{
		float num = 0f;
		float num2 = 0f;
		while (num2 <= 1f)
		{
			num2 = num / _E002;
			_container.anchoredPosition = Vector2.Lerp(_E000, _E001, num2);
			yield return null;
			num += Time.deltaTime;
		}
		this.m__E002 = null;
	}

	private void OnDisable()
	{
		_E004();
	}

	private void _E004()
	{
		if (this.m__E000 != null)
		{
			this.m__E000._E000 -= _E001;
		}
	}

	public void _E005()
	{
		_E6C7 obj = new _E6C7();
		_E002(obj);
	}
}
