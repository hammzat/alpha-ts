using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.AssetsManager;
using EFT.InventoryLogic;
using UnityEngine;

namespace Assets.Scripts.UGUI.WeaponPreview;

public class WeaponPreview : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _E836
	{
		internal Item _E000;

		internal _E8D5 _E001;

		internal WeaponPreview _E002;

		internal void _E000()
		{
			_E002._E001();
			_E002.m__E001 = _E049<_E4E2>.Instance._E00E(this._E000);
			_E002.m__E000 = _E002(_E002.m__E001).transform;
			_E002.m__E000.SetParent(_E002._E000, worldPositionStays: false);
			_E002.m__E000.localPosition = Vector3.zero;
			_E002.m__E000.localRotation = Quaternion.identity;
			_E002.m__E000.localScale = Vector3.one;
			_E002.m__E003 = _E003(_E002.m__E000.gameObject);
			_E002.enabled = true;
			_E5BB._E01A(_E002.m__E001, LayerMask.NameToLayer(_E914._E000(47120)));
			if (_E001 != null)
			{
				_E001();
			}
		}
	}

	public Camera WeaponPreviewCamera;

	private Transform m__E000;

	private GameObject m__E001;

	private _E01F<_E02C>._E020[] m__E002;

	private Bounds m__E003;

	private _E1A8 m__E004;

	private readonly List<bool> m__E005 = new List<bool>();

	private Item m__E006;

	private Transform m__E007;

	private float m__E008;

	private float m__E009;

	[CompilerGenerated]
	private static Func<Renderer, Bounds> m__E00A;

	[CompilerGenerated]
	private static Func<Bounds, bool> _E00B;

	[CompilerGenerated]
	private static Func<Bounds, Bounds, Bounds> _E00C;

	private Transform _E000
	{
		get
		{
			if (this.m__E007 == null)
			{
				this.m__E007 = new GameObject(_E914._E000(87439)).transform;
				this.m__E007.SetParent(base.transform);
				this.m__E007.localScale = Vector3.one;
				this.m__E007.localRotation = Quaternion.identity;
				this.m__E007.localPosition = Vector3.zero;
			}
			return this.m__E007;
		}
	}

	public void _E000(Item _E000, _E8D5 _E001 = null)
	{
		if (this.m__E002 != null)
		{
			_E01E._E000(this.m__E002);
			this.m__E002 = null;
		}
		if (this.m__E004 != null)
		{
			this.m__E004._E000();
		}
		if (this.m__E006 != _E000)
		{
			_E005(-1f);
		}
		this.m__E006 = _E000;
		if (this.m__E006 == null)
		{
			this._E001();
			return;
		}
		this.m__E005.Clear();
		if (_E000 is Weapon weapon)
		{
			foreach (_E28B item in weapon.GetMods.OfType<_E28B>())
			{
				this.m__E005.Add(item.IsActive);
				item.IsActive = true;
			}
		}
		this.m__E002 = _E000._E006();
		_E027._E006(this.m__E002, delegate
		{
			this._E001();
			this.m__E001 = _E049<_E4E2>.Instance._E00E(_E000);
			this.m__E000 = _E002(this.m__E001).transform;
			this.m__E000.SetParent(this._E000, worldPositionStays: false);
			this.m__E000.localPosition = Vector3.zero;
			this.m__E000.localRotation = Quaternion.identity;
			this.m__E000.localScale = Vector3.one;
			this.m__E003 = _E003(this.m__E000.gameObject);
			base.enabled = true;
			_E5BB._E01A(this.m__E001, LayerMask.NameToLayer(_E914._E000(47120)));
			if (_E001 != null)
			{
				_E001();
			}
		}, this.m__E004 = new _E1A8());
	}

	private void _E001()
	{
		if (this.m__E001 != null)
		{
			AssetPoolObject._E000(this.m__E001);
			this.m__E001 = null;
			UnityEngine.Object.DestroyImmediate(this.m__E000.gameObject);
			this.m__E000 = null;
		}
	}

	public static GameObject _E002(GameObject _E000)
	{
		_E000.transform.localPosition = Vector3.zero;
		_E000.transform.localRotation = Quaternion.identity;
		_E000.transform.localScale = Vector3.one;
		Transform transform = new GameObject(_E914._E000(92791)).transform;
		PreviewPivot component = _E000.GetComponent<PreviewPivot>();
		if (component != null)
		{
			transform.localPosition = component.pivotPosition;
			transform.localRotation = component.pivotRotation;
		}
		else
		{
			transform.localPosition = _E003(_E000).center;
		}
		ModPlacer component2 = _E000.GetComponent<ModPlacer>();
		if (component2 != null)
		{
			component2.enabled = false;
		}
		_E000.transform.SetParent(transform, worldPositionStays: true);
		GameObject gameObject = new GameObject(_E914._E000(92769));
		Animator[] componentsInChildren = transform.GetComponentsInChildren<Animator>(includeInactive: true);
		foreach (Animator obj in componentsInChildren)
		{
			UnityEngine.Object.DestroyImmediate(obj);
		}
		transform.SetParent(gameObject.transform);
		transform.localPosition = Vector3.zero;
		transform.localRotation = Quaternion.identity;
		transform.localScale = ((!(component != null)) ? Vector3.one : component.scale);
		return gameObject;
	}

	public static Bounds _E003(GameObject _E000)
	{
		IEnumerable<Bounds> enumerable = from renderer in _E000.GetComponentsInChildren<Renderer>(includeInactive: false)
			select renderer.bounds into bounds
			where bounds.extents != Vector3.zero
			select bounds;
		Bounds[] source = (enumerable as Bounds[]) ?? enumerable.ToArray();
		return (!source.Any()) ? default(Bounds) : source.Aggregate(delegate(Bounds result, Bounds _E001)
		{
			result.Encapsulate(_E001);
			return result;
		});
	}

	private void OnDisable()
	{
		_E004();
	}

	public void _E004()
	{
		if (this.m__E006 is Weapon weapon)
		{
			for (int i = 0; i < this.m__E005.Count; i++)
			{
				weapon.GetMods.OfType<_E28B>().ElementAt(i).IsActive = this.m__E005[i];
			}
		}
		_E000(null);
	}

	public void _E005(float _E000)
	{
		this._E000.localRotation = Quaternion.identity;
		WeaponPreviewCamera.transform.position = new Vector3(WeaponPreviewCamera.transform.position.x, WeaponPreviewCamera.transform.position.y, 0f);
		Vector3 localPosition = WeaponPreviewCamera.transform.localPosition;
		localPosition.z = _E000;
		WeaponPreviewCamera.transform.localPosition = localPosition;
		this.m__E008 = 0f;
		this.m__E009 = 0f;
	}

	public void _E006(float _E000, float _E001 = 0f)
	{
		this.m__E008 -= _E000 * 0.3f;
		if (this.m__E008 >= 360f)
		{
			this.m__E008 -= 360f;
		}
		else if (this.m__E008 < -360f)
		{
			this.m__E008 += 360f;
		}
		int num = ((Mathf.Cos((float)Math.PI / 180f * this.m__E008) >= 0f) ? 1 : (-1));
		this.m__E009 += _E001 * 0.3f * (float)num;
		this.m__E009 = Mathf.Clamp(this.m__E009, -30f, 30f);
		this._E000.localRotation = Quaternion.Euler(this.m__E009, this.m__E008, 0f);
	}

	public void _E007(float _E000)
	{
		Transform transform = WeaponPreviewCamera.transform;
		transform.Translate(new Vector3(0f, 0f, _E000));
		if (_E000 > 0f && !WeaponPreviewCamera._E002(this.m__E003))
		{
			transform.Translate(new Vector3(0f, 0f, 0f - _E000));
		}
		Vector3 localPosition = transform.localPosition;
		localPosition.z = Mathf.Clamp(transform.localPosition.z, -2.7f, 3f);
		transform.localPosition = localPosition;
	}

	[CompilerGenerated]
	private static Bounds _E008(Renderer _E000)
	{
		return _E000.bounds;
	}

	[CompilerGenerated]
	private static bool _E009(Bounds _E000)
	{
		return _E000.extents != Vector3.zero;
	}

	[CompilerGenerated]
	private static Bounds _E00A(Bounds _E000, Bounds _E001)
	{
		_E000.Encapsulate(_E001);
		return _E000;
	}
}
