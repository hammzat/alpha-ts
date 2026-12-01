using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class PocketMap : MonoBehaviour
{
	public class JsonMapConfig
	{
		public int mapSizeX;

		public int mapSizeY;

		public int tileSizeX;

		public int tileSizeY;

		public int scaledVariantsCount;

		public string tileNamePattern;

		public string path;
	}

	[SerializeField]
	private GameObject _pocketMapTilePrefab;

	[Range(0f, 1f)]
	[SerializeField]
	private float _scaleStart = 0.8f;

	[Range(0f, 1f)]
	[SerializeField]
	private float _scaleStep = 0.1f;

	[SerializeField]
	private float _inputScaleSensitivity = 2f;

	[SerializeField]
	private Scrollbar _scrollbar;

	[SerializeField]
	private float _animationSpeed = 0.2f;

	[SerializeField]
	private GameObject _loader;

	private string _tilesDirectory;

	private string _tileNamePattern;

	private Vector2 _mapSize;

	private Vector2 _tileSize;

	private readonly List<int> _tileScaleVariants = new List<int>();

	private readonly List<PocketMapTile> _tiles = new List<PocketMapTile>();

	private _E2B9 _map;

	public bool Shown;

	private IEnumerator _scaleAnimation;

	private _E01F<_E02C>._E020 _mapToken;

	private _E1A8 _loadingCancellation;

	public void Show(_E2B9 map)
	{
		Shown = true;
		_map = map;
		_mapToken = _E049<_E024>.Instance.System._E001(map.ConfigPath.path);
		_loader.SetActive(value: true);
		_E027._E006(new _E01F<_E02C>._E020[1] { _mapToken }, delegate
		{
			_loader.SetActive(value: false);
			LoadConfig(map.Config.Path);
			int num = Mathf.CeilToInt(_mapSize.x / _tileSize.x);
			int num2 = Mathf.CeilToInt(_mapSize.y / _tileSize.y);
			(base.transform as RectTransform).sizeDelta = _mapSize;
			for (int i = 0; i < num2; i++)
			{
				for (int j = 0; j < num; j++)
				{
					GameObject gameObject = Object.Instantiate(_pocketMapTilePrefab);
					gameObject.transform.SetParent(base.transform);
					gameObject.transform.position = Vector3.one;
					gameObject.transform.localScale = Vector3.one;
					gameObject.name = $"{_pocketMapTilePrefab.name}_{j}x{i}";
					gameObject.SetActive(value: true);
					PocketMapTile component = gameObject.GetComponent<PocketMapTile>();
					_tiles.Add(component);
					string text = Path.Combine(_tilesDirectory, _tileNamePattern.Replace("{x}", j.ToString()).Replace("{y}", i.ToString()));
					component._E000(text, _tileScaleVariants, _tileSize);
					(component.transform as RectTransform).anchoredPosition3D = new Vector3((float)j * _tileSize.x, (float)(-i) * _tileSize.y);
				}
			}
			SetScale(_scaleStart);
			base.transform.localPosition = Vector3.zero;
			CheckTilesForUpdate();
		}, _loadingCancellation = new _E1A8());
	}

	public void Hide()
	{
		_loadingCancellation._E000();
		_loadingCancellation = null;
		_mapToken._E001();
		_mapToken = null;
		foreach (PocketMapTile tile in _tiles)
		{
			Object.Destroy(tile.gameObject);
		}
		_tiles.Clear();
		Shown = false;
	}

	private void LoadConfig(string configRelativePath)
	{
		JsonMapConfig jsonMapConfig = Resources.Load<TextAsset>(configRelativePath).text._E001<JsonMapConfig>();
		_tilesDirectory = jsonMapConfig.path;
		_tileNamePattern = jsonMapConfig.tileNamePattern;
		_mapSize = new Vector2(jsonMapConfig.mapSizeX, jsonMapConfig.mapSizeY);
		_tileSize = new Vector2(jsonMapConfig.tileSizeX, jsonMapConfig.tileSizeY);
		_tileScaleVariants.Clear();
		int scaledVariantsCount = jsonMapConfig.scaledVariantsCount;
		int num = 1;
		for (int i = 0; i < scaledVariantsCount; i++)
		{
			_tileScaleVariants.Add(num);
			num *= 2;
		}
		_tileScaleVariants.Sort((int x, int y) => y - x);
	}

	private void CheckTilesForUpdate()
	{
		for (int i = 0; i < _tiles.Count; i++)
		{
			_tiles[i]._E004();
		}
	}

	public void OnScroll()
	{
		CheckTilesForUpdate();
	}

	private void FixedUpdate()
	{
		float num = Input.GetAxis("Mouse ScrollWheel") * _inputScaleSensitivity;
		if (num != 0f)
		{
			float to = base.transform.localScale.x + num;
			AnimateScaleStart(base.transform.localScale.x, to, _animationSpeed);
		}
	}

	private void SetScale(float scale)
	{
		float x = base.transform.localScale.x;
		if (scale < _map.ScaleMin)
		{
			scale = _map.ScaleMin;
		}
		if (scale > _map.ScaleMax)
		{
			scale = _map.ScaleMax;
		}
		base.transform.localScale = new Vector3(scale, scale, scale);
		(base.transform as RectTransform).anchoredPosition *= scale / x;
		UpdateScrollbar();
		CheckTilesForUpdate();
	}

	private void UnloadAllTiles()
	{
		foreach (PocketMapTile tile in _tiles)
		{
			tile._E002();
		}
	}

	private IEnumerator AnimateScale(float from, float to, float time)
	{
		float num = 0f;
		float num2 = 0f;
		while (num2 <= 1f)
		{
			num2 = num / time;
			SetScale(Mathf.Lerp(from, to, num2));
			yield return null;
			num += Time.deltaTime;
		}
		_scaleAnimation = null;
	}

	private void AnimateScaleStart(float from, float to, float time)
	{
		AnimateScaleStop();
		_scaleAnimation = AnimateScale(from, to, time);
		StartCoroutine(_scaleAnimation);
	}

	private void AnimateScaleStop()
	{
		if (_scaleAnimation != null)
		{
			StopCoroutine(_scaleAnimation);
			_scaleAnimation = null;
		}
	}

	private void UpdateScrollbar()
	{
		_scrollbar.value = 1f - Mathf.InverseLerp(_map.ScaleMin, _map.ScaleMax, base.transform.localScale.x);
	}

	public void SetScaleFromBar()
	{
		if (_scaleAnimation == null)
		{
			AnimateScaleStop();
			SetScale(Mathf.Lerp(_map.ScaleMin, _map.ScaleMax, 1f - _scrollbar.value));
		}
	}

	public void IncreaseScale()
	{
		float to = base.transform.localScale.x + _scaleStep;
		AnimateScaleStart(base.transform.localScale.x, to, _animationSpeed);
	}

	public void DecreaseScale()
	{
		float to = base.transform.localScale.x - _scaleStep;
		AnimateScaleStart(base.transform.localScale.x, to, _animationSpeed);
	}

	public List<PocketMapTile> GetTiles()
	{
		return _tiles;
	}

	public Vector2 GetSize()
	{
		return _mapSize;
	}
}
