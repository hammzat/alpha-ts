using EFT;
using UnityEngine;

[DisallowMultipleComponent]
public class ShadowController : MonoBehaviour
{
	[_E170(0f, 24f, -1f)]
	[SerializeField]
	private Vector2 _shadowInterval1 = new Vector2(5f, 10f);

	[SerializeField]
	[_E170(0f, 24f, -1f)]
	private Vector2 _shadowInterval2 = new Vector2(17f, 23f);

	[SerializeField]
	private float _shadowDecreaseFactor = 3f;

	private float _E000 = 1f;

	private void Awake()
	{
		_E000 = 1f / _shadowDecreaseFactor;
	}

	private void Update()
	{
		if (!(TOD_Sky.Instance == null) && GameSettings.Instance != null && GameSettings.Instance.Local != null)
		{
			float hour = TOD_Sky.Instance.Cycle.Hour;
			if (hour > _shadowInterval1.x && hour < _shadowInterval1.y)
			{
				float t = (hour - _shadowInterval1.x) / (_shadowInterval1.y - _shadowInterval1.x);
				float num = Mathf.Lerp(_E000, 1f, t);
				QualitySettings.shadowDistance = GameSettings.Instance.Local.StatedShadowDistance * num;
			}
			if (hour > _shadowInterval2.x && hour < _shadowInterval2.y)
			{
				float num2 = (hour - _shadowInterval2.x) / (_shadowInterval2.y - _shadowInterval2.x);
				float num3 = Mathf.Lerp(_E000, 1f, 1f - num2);
				QualitySettings.shadowDistance = GameSettings.Instance.Local.StatedShadowDistance * num3;
			}
		}
	}

	private void OnDisable()
	{
		if (GameSettings.Instance != null && GameSettings.Instance.Local != null)
		{
			QualitySettings.shadowDistance = GameSettings.Instance.Local.StatedShadowDistance;
		}
	}

	private void OnDestroy()
	{
		if (GameSettings.Instance != null && GameSettings.Instance.Local != null)
		{
			QualitySettings.shadowDistance = GameSettings.Instance.Local.StatedShadowDistance;
		}
	}
}
