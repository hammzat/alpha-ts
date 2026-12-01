using System.Collections.Generic;
using EFT.InventoryLogic;
using UnityEngine;

public class ItemCamera : MonoBehaviour
{
	public class _E6D8
	{
		public string name;

		public GameObject prefab;

		public int width;

		public int height;
	}

	private Camera m__E000;

	public bool UseLocalFile;

	public TextAsset LocalFile;

	public Transform PrefabContainer;

	public GameObject GO;

	public List<_E6D8> Prefabs = new List<_E6D8>();

	public _E6D8 CurrentPrefab;

	public Dictionary<string, ItemTemplate> Templates;

	private void Awake()
	{
		this.m__E000 = GetComponent<Camera>();
		_E049<_E25F>._E000(new _E25F());
	}

	public void _E000(GameObject _E000, int _E001, int _E002)
	{
	}
}
