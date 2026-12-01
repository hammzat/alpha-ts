using System;
using UnityEngine;

[ExecuteInEditMode]
public class MultiFlareLight : MonoBehaviour
{
	private class _E871
	{
		private CullingLightObject _E000;

		private Light _E001;

		public bool IsEnabled
		{
			get
			{
				if (_E000 != null && _E000.TakeFlareParametersFromCullingLight)
				{
					return _E000.IsLightEnabled;
				}
				return _E001.enabled;
			}
		}

		public float Intensity
		{
			get
			{
				if (_E000 != null && _E000.TakeFlareParametersFromCullingLight)
				{
					return _E000.CurrentLightIntensity;
				}
				return _E001.intensity;
			}
		}

		public _E871(Light _E000)
		{
			_E001 = _E000;
			this._E000 = _E000.gameObject.GetComponent<CullingLightObject>();
		}
	}

	[Serializable]
	public class Flare
	{
		public int TextureId;

		public MultiFlare.FlareType Type;

		public Vector2 Scale;

		public float Alpha;

		public float CenterShift = 1f;

		public float MinDist;

		public float MaxDist;

		public float MinScale;

		public float MaxScale;

		public float MinAlpha;

		public float MaxAlpha;

		public float SvWidth;

		public float SvShift;

		public MultiFlare.RotationType RotType;

		public Color Color;

		public void _E000(int _E000, ProFlareAtlas _E001, MultiFlareLight _E002, Vector4[] _E003, Vector3[] _E004, Vector2[] _E005, Vector2[] _E006, Vector2[] _E007, Vector2[] _E008, Color32[] _E009)
		{
			Vector2 vector = Scale * MinScale * _E002.Scale;
			Vector3 checkFadeOffset = _E002.CheckFadeOffset;
			float num = Alpha * MinAlpha;
			float y = 1f / (MaxDist - MinDist);
			int num2 = _E000 << 2;
			int num3 = num2++;
			int num4 = num2++;
			int num5 = num2++;
			Rect uV = _E001.elementsList[TextureId].UV;
			if (RotType == MultiFlare.RotationType.Normal)
			{
				uV.xMin -= 2f;
				uV.xMax -= 2f;
			}
			else if (RotType == MultiFlare.RotationType.Inverse)
			{
				uV.yMin -= 2f;
				uV.yMax -= 2f;
			}
			ref Vector2 reference = ref _E005[num3];
			reference = new Vector2(uV.xMin, uV.yMax);
			ref Vector2 reference2 = ref _E005[num4];
			reference2 = new Vector2(uV.xMin, uV.yMin);
			ref Vector2 reference3 = ref _E005[num5];
			reference3 = new Vector2(uV.xMax, uV.yMin);
			ref Vector2 reference4 = ref _E005[num2];
			reference4 = new Vector2(uV.xMax, uV.yMax);
			ref Vector2 reference5 = ref _E006[num3];
			reference5 = new Vector2(0f - vector.x, vector.y);
			ref Vector2 reference6 = ref _E006[num4];
			reference6 = new Vector2(0f - vector.x, 0f - vector.y);
			ref Vector2 reference7 = ref _E006[num5];
			reference7 = new Vector2(vector.x, 0f - vector.y);
			ref Vector2 reference8 = ref _E006[num2];
			reference8 = new Vector2(vector.x, vector.y);
			ref Vector2 reference9 = ref _E007[num3];
			reference9 = new Vector2(checkFadeOffset.x, checkFadeOffset.y);
			ref Vector2 reference10 = ref _E007[num4];
			reference10 = new Vector2(checkFadeOffset.x, checkFadeOffset.y);
			ref Vector2 reference11 = ref _E007[num5];
			reference11 = new Vector2(checkFadeOffset.x, checkFadeOffset.y);
			ref Vector2 reference12 = ref _E007[num2];
			reference12 = new Vector2(checkFadeOffset.x, checkFadeOffset.y);
			ref Vector2 reference13 = ref _E008[num3];
			reference13 = new Vector2(checkFadeOffset.z, 0f);
			ref Vector2 reference14 = ref _E008[num4];
			reference14 = new Vector2(checkFadeOffset.z, 0f);
			ref Vector2 reference15 = ref _E008[num5];
			reference15 = new Vector2(checkFadeOffset.z, 0f);
			ref Vector2 reference16 = ref _E008[num2];
			reference16 = new Vector2(checkFadeOffset.z, 0f);
			Color32 color = Color * _E002.Color * num;
			color.a = (byte)(_E002.Alpha * 255f);
			ref Color32 reference17 = ref _E009[num3];
			ref Color32 reference18 = ref _E009[num4];
			ref Color32 reference19 = ref _E009[num5];
			reference17 = (reference18 = (reference19 = (_E009[num2] = color)));
			ref Vector3 reference20 = ref _E004[num3];
			ref Vector3 reference21 = ref _E004[num4];
			ref Vector3 reference22 = ref _E004[num5];
			ref Vector3 reference23 = ref _E004[num2];
			reference20 = (reference21 = (reference22 = (reference23 = new Vector3(MinDist, y, CenterShift))));
			ref Vector4 reference24 = ref _E003[num3];
			ref Vector4 reference25 = ref _E003[num4];
			ref Vector4 reference26 = ref _E003[num5];
			ref Vector4 reference27 = ref _E003[num2];
			reference24 = (reference25 = (reference26 = (reference27 = new Vector4((MaxScale - MinScale) / MinScale, (MaxAlpha - MinAlpha) / MinAlpha, SvShift, SvWidth))));
		}
	}

	public MultiFlare Parent;

	public bool TrackPosition;

	public Light LightObject;

	public float Scale = 1f;

	public Vector3 CheckFadeOffset;

	public float Alpha = 1f;

	public Color Color = Color.white;

	public Flare[] Flares;

	private float m__E000 = 1f;

	private float m__E001;

	private bool _E002;

	private bool _E003;

	private Vector3 _E004;

	private int _E005 = -1;

	private int _E006 = -1;

	private int _E007 = -1;

	private int _E008 = -1;

	private _E871 _E009;

	private void OnEnable()
	{
		if (LightObject != null)
		{
			_E009 = new _E871(LightObject);
		}
	}

	private void OnDisable()
	{
		_E009 = null;
	}

	private void OnDrawGizmos()
	{
		Gizmos.DrawIcon(base.transform.position, _E914._E000(90553), allowScaling: true);
	}

	public void _E000(ref int _E000, MultiFlare.FlareType _E001, ProFlareAtlas _E002, Vector3[] _E003, Vector4[] _E004, Vector3[] _E005, Vector2[] _E006, Vector2[] _E007, Vector2[] _E008, Vector2[] _E009, Color32[] _E00A, Space _E00B = Space.World)
	{
		if (LightObject != null && this._E009 == null)
		{
			this._E009 = new _E871(LightObject);
		}
		int num = _E000 << 2;
		Vector3 vector = ((_E00B != Space.World) ? base.transform.localPosition : base.transform.position);
		switch (_E001)
		{
		case MultiFlare.FlareType.Normal:
			this._E005 = num;
			break;
		case MultiFlare.FlareType.Shit:
			this._E007 = num;
			break;
		}
		Flare[] flares = Flares;
		foreach (Flare flare in flares)
		{
			if (flare.Type == _E001)
			{
				int num2 = num++;
				int num3 = num++;
				int num4 = num++;
				int num5 = num++;
				ref Vector3 reference = ref _E003[num2];
				ref Vector3 reference2 = ref _E003[num3];
				ref Vector3 reference3 = ref _E003[num4];
				reference = (reference2 = (reference3 = (_E003[num5] = vector)));
				flare._E000(_E000, _E002, this, _E004, _E005, _E006, _E007, _E008, _E009, _E00A);
				_E000++;
			}
		}
		switch (_E001)
		{
		case MultiFlare.FlareType.Normal:
			this._E006 = num;
			break;
		case MultiFlare.FlareType.Shit:
			this._E008 = num;
			break;
		}
		this.m__E000 = Alpha;
		this.m__E001 = ((this._E009 == null) ? 8f : this._E009.Intensity);
		this._E002 = this._E009 != null && this._E009.IsEnabled;
		this._E003 = base.enabled;
	}

	public void _E001(MultiFlare._E870 _E000, MultiFlare._E870 _E001)
	{
		if (LightObject != null && _E009 == null)
		{
			_E009 = new _E871(LightObject);
		}
		else if (LightObject == null && _E009 != null)
		{
			_E009 = null;
		}
		bool flag = false;
		bool flag2 = false;
		if (_E009 != null && (Math.Abs(_E009.Intensity - this.m__E001) > 0.0001f || _E009.IsEnabled != _E002))
		{
			_E002 = _E009.IsEnabled;
			this.m__E001 = ((!_E002) ? 0f : _E009.Intensity);
			flag = true;
		}
		if (Math.Abs(this.m__E000 - Alpha) > 0.0001f || base.enabled != _E003)
		{
			_E003 = base.enabled;
			this.m__E000 = ((!_E003) ? 0f : Alpha);
			flag = true;
		}
		if (TrackPosition)
		{
			Transform transform = base.transform;
			if (LightObject != null)
			{
				transform = LightObject.transform;
			}
			Vector3 position = transform.position;
			if (position != _E004)
			{
				_E004 = position;
				flag2 = true;
			}
		}
		if (flag)
		{
			byte a = ((_E009 == null) ? ((byte)(this.m__E000 * 255f)) : ((byte)(this.m__E000 * this.m__E001 * 31.875f)));
			if (_E005 != -1)
			{
				Color32[] colors = _E000.Colors;
				for (int i = _E005; i < _E006; i++)
				{
					colors[i].a = a;
				}
				_E000.ColorsWasChange = true;
			}
			if (_E007 != -1)
			{
				Color32[] colors2 = _E001.Colors;
				for (int j = _E007; j < _E008; j++)
				{
					colors2[j].a = a;
				}
				_E001.ColorsWasChange = true;
			}
		}
		if (!flag2)
		{
			return;
		}
		Vector3 vector = _E004;
		if (_E005 != -1)
		{
			Vector3[] positions = _E000.Positions;
			for (int k = _E005; k < _E006; k++)
			{
				positions[k] = vector;
			}
			_E000.PositionsWasChange = true;
		}
		if (_E007 != -1)
		{
			Vector3[] positions2 = _E001.Positions;
			for (int l = _E007; l < _E008; l++)
			{
				positions2[l] = vector;
			}
			_E001.PositionsWasChange = true;
		}
	}
}
