using System.Collections.Generic;
using UnityEngine;

public class LocationPath : UIElement
{
	[SerializeField]
	private Transform _dotsContainer;

	[SerializeField]
	private GameObject _lineDot;

	private new readonly List<GameObject> m__E000 = new List<GameObject>();

	public void _E000(_E18C._E18D _E000, _E18C._E18D _E001, float _E002)
	{
		base._E000();
		Vector2 vector = _E000._E000() * _E002;
		Vector2 vector2 = _E001._E000() * _E002;
		Vector2 vector3 = vector2 - vector;
		Vector2 normalized = vector3.normalized;
		float num = vector3.magnitude / 12f;
		for (int i = 1; (float)i < num - 1f; i++)
		{
			GameObject gameObject = Object.Instantiate(_lineDot);
			gameObject.transform.SetParent(_dotsContainer, worldPositionStays: false);
			((RectTransform)gameObject.transform).anchoredPosition = vector + normalized * 12f * i;
			gameObject.SetActive(value: true);
			this.m__E000.Add(gameObject);
		}
	}

	public override void Close()
	{
		foreach (GameObject item in this.m__E000)
		{
			Object.DestroyImmediate(item);
		}
		this.m__E000.Clear();
		base.Close();
	}
}
