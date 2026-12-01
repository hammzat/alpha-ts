using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MaterialStreamer : MonoBehaviour, IDisposable, _E6FC
{
	[Serializable]
	private class MaterialInfo
	{
		[Serializable]
		public struct Haha
		{
			public Renderer Renderer;

			public int MaterialIndex;
		}

		public string BundleKey;

		public string AssetName;

		public List<Haha> Links = new List<Haha>();

		public Material LowResMaterial;
	}

	[CompilerGenerated]
	private sealed class _E6FB
	{
		internal _E01F<_E02C>._E020 _E000;

		internal MaterialInfo _E001;

		internal void _E000(bool _E000)
		{
			if (!this._E000.Loaded)
			{
				return;
			}
			Material material = (Material)this._E000.Value.Assets.FirstOrDefault((UnityEngine.Object obj) => obj.name == this._E001.AssetName);
			if (material != null)
			{
				foreach (MaterialInfo.Haha link in this._E001.Links)
				{
					Material[] sharedMaterials = link.Renderer.sharedMaterials;
					sharedMaterials[link.MaterialIndex] = material;
					link.Renderer.sharedMaterials = sharedMaterials;
				}
				return;
			}
			Debug.LogError(_E914._E000(41297));
		}

		internal bool _E001(UnityEngine.Object _E000)
		{
			return _E000.name == this._E001.AssetName;
		}
	}

	[SerializeField]
	private MaterialInfo[] _materialInfos;

	private List<_E01F<_E02C>._E020> m__E000;

	private List<Action> m__E001 = new List<Action>();

	private _E6FD m__E002;

	private int m__E003;

	public bool Loaded => this.m__E000 != null;

	public void _E000(_E6FD _E000)
	{
		this.m__E002 = _E000;
		this.m__E003 = _E000.Add(this, base.transform.position, 2f);
		if (_E049<_E024>.Instantiated)
		{
			_E001();
		}
	}

	private void _E001()
	{
		MaterialInfo[] materialInfos = _materialInfos;
		foreach (MaterialInfo materialInfo in materialInfos)
		{
			foreach (MaterialInfo.Haha link in materialInfo.Links)
			{
				Material[] sharedMaterials = link.Renderer.sharedMaterials;
				sharedMaterials[link.MaterialIndex] = materialInfo.LowResMaterial;
				link.Renderer.sharedMaterials = sharedMaterials;
			}
		}
	}

	private void Update()
	{
		if (this.m__E002 != null && base.transform.hasChanged)
		{
			this.m__E002._E002(this.m__E003, base.transform.position);
			base.transform.hasChanged = false;
		}
	}

	public void _E002()
	{
		this.m__E000 = new List<_E01F<_E02C>._E020>(_materialInfos.Length);
		MaterialInfo[] materialInfos = _materialInfos;
		foreach (MaterialInfo materialInfo in materialInfos)
		{
			MaterialInfo materialInfo2 = materialInfo;
			_E01F<_E02C>._E020 obj = _E049<_E024>.Instance._E004(materialInfo.BundleKey);
			this.m__E000.Add(obj);
			this.m__E001.Add(obj.LoadedChanged._E002(delegate
			{
				if (obj.Loaded)
				{
					Material material = (Material)obj.Value.Assets.FirstOrDefault((UnityEngine.Object obj2) => obj2.name == materialInfo2.AssetName);
					if (material != null)
					{
						foreach (MaterialInfo.Haha link in materialInfo2.Links)
						{
							Material[] sharedMaterials = link.Renderer.sharedMaterials;
							sharedMaterials[link.MaterialIndex] = material;
							link.Renderer.sharedMaterials = sharedMaterials;
						}
						return;
					}
					Debug.LogError(_E914._E000(41297));
				}
			}));
		}
	}

	public void _E003()
	{
		foreach (Action item in this.m__E001)
		{
			item();
		}
		_E01E._E000(this.m__E000);
		this.m__E000 = null;
		_E001();
	}

	public void _E2B0(bool _E000)
	{
		if (_E000)
		{
			_E002();
			return;
		}
		_E003();
		_E049<_E024>.Instance.System._E008();
	}

	public void Dispose()
	{
		if (Loaded)
		{
			_E003();
		}
		if (this.m__E002 != null)
		{
			this.m__E002._E003(this.m__E003);
		}
	}
}
