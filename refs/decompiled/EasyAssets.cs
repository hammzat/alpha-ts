using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

public class EasyAssets : MonoBehaviour, _E024
{
	[CompilerGenerated]
	private sealed class _E025 : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal AssetBundleCreateRequest _E000;

		internal AssetBundle _E001;

		internal AssetBundleRequest _E002;

		internal int _E003;

		internal object _E004;

		internal EasyAssets _E005;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return _E004;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _E004;
			}
		}

		public bool MoveNext()
		{
			uint num = (uint)_E003;
			_E003 = -1;
			switch (num)
			{
			case 0u:
				Path = _E14B._E003().Replace(_E914._E000(20989), string.Empty).Replace(_E914._E000(20964), string.Empty) + _E914._E000(20972);
				_E005.System = new _E01F<_E02C>();
				this._E000 = AssetBundle.LoadFromFileAsync(Path + _E914._E000(20954));
				_E004 = this._E000;
				_E003 = 1;
				break;
			case 1u:
				_E001 = this._E000.assetBundle;
				_E002 = _E001.LoadAllAssetsAsync();
				_E004 = _E002;
				_E003 = 2;
				break;
			case 2u:
				_E005.Manifest = (AssetBundleManifest)_E002.allAssets[0];
				_E005.m__E000 = _E005.Manifest.GetAllAssetBundles().Select(_E000).ToArray();
				_E005.System._E000(_E005.m__E000, _E914._E000(20930));
				_E003 = -1;
				goto default;
			default:
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public void Dispose()
		{
			_E003 = -1;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		internal _E02D _E000(string _E000)
		{
			return new _E02D(_E005, _E000, _E005.Manifest);
		}
	}

	public List<string> Log = new List<string>();

	private _E02D[] m__E000;

	public static string Path;

	public AssetBundleManifest Manifest;

	private readonly Queue<_E02D> m__E001 = new Queue<_E02D>();

	private _E02D m__E002;

	[CompilerGenerated]
	private _E01F<_E02C> _E003;

	public _E01F<_E02C> System
	{
		[CompilerGenerated]
		get
		{
			return _E003;
		}
		[CompilerGenerated]
		private set
		{
			_E003 = value;
		}
	}

	public IEnumerator _E004()
	{
		Path = _E14B._E003().Replace(_E914._E000(20989), string.Empty).Replace(_E914._E000(20964), string.Empty) + _E914._E000(20972);
		System = new _E01F<_E02C>();
		AssetBundleCreateRequest assetBundleCreateRequest = AssetBundle.LoadFromFileAsync(Path + _E914._E000(20954));
		yield return assetBundleCreateRequest;
		AssetBundle assetBundle = assetBundleCreateRequest.assetBundle;
		AssetBundleRequest assetBundleRequest = assetBundle.LoadAllAssetsAsync();
		yield return assetBundleRequest;
		Manifest = (AssetBundleManifest)assetBundleRequest.allAssets[0];
		this.m__E000 = Manifest.GetAllAssetBundles().Select(((_E025)(object)this)._E000).ToArray();
		System._E000(this.m__E000, _E914._E000(20930));
	}

	private void Update()
	{
		_E000();
	}

	private void _E000()
	{
		if (this.m__E002 == null && this.m__E001.Count > 0)
		{
			this.m__E002 = this.m__E001.Dequeue();
			StartCoroutine(_E002());
		}
	}

	public void _E001(_E02D _E000)
	{
		this.m__E001.Enqueue(_E000);
	}

	private IEnumerator _E002()
	{
		yield return this.m__E002._E000();
		this.m__E002 = null;
	}
}
