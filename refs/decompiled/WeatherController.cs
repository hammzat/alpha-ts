using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;
using UnityStandardAssets.ImageEffects;

[ExecuteInEditMode]
public class WeatherController : MonoBehaviour
{
	[Serializable]
	public class DebugMode
	{
		public enum Direction
		{
			East = 1,
			North,
			West,
			South,
			SE,
			SW,
			NW,
			NE
		}

		public bool Enabled;

		[Range(0f, 1f)]
		public float Wind;

		public Direction WindDirection = Direction.North;

		public Vector2 MainWindPosition;

		public Vector2 MainWindDirection;

		public Vector2 TopWindPosition;

		public Vector2 TopWindDirection;

		[Range(-1f, 1f)]
		public float CloudDensity;

		public float Fog;

		[Range(0f, 1f)]
		public float FallingWater;

		[Range(0f, 1f)]
		public float LightningProbobility;

		[Range(0f, 1f)]
		public float LyingWater;

		[Range(-50f, 50f)]
		public float Temperature;

		private _E8A5 _interpolator;

		private long _lastDateTime;

		public void _E000(_E8A5 _E000)
		{
			_interpolator = _E000;
		}

		public void _E001(long _E000)
		{
			if (Enabled)
			{
				float num = (float)(_E000 - _lastDateTime) / 8.64E+11f;
				_lastDateTime = _E000;
				MainWindDirection = _E5DB.WindDirections[(int)WindDirection] * Wind;
				MainWindPosition += MainWindDirection * num;
				TopWindPosition += TopWindDirection * num;
				_interpolator.MainWindPosition = MainWindPosition;
				_interpolator.MainWindDirection = MainWindDirection;
				_interpolator.TopWindPosition = TopWindPosition;
				_interpolator.TopWindDirection = TopWindDirection;
				_interpolator.Cloudness = CloudDensity;
				_interpolator.ScaterringFogDensity = Fog;
				_interpolator.Rain = FallingWater;
				_interpolator.LightningProbobility = LightningProbobility;
				_interpolator.LyingWater = LyingWater;
				_interpolator.Temperature = Temperature;
			}
			else
			{
				MainWindPosition = _interpolator.MainWindPosition;
				MainWindDirection = _interpolator.MainWindDirection;
				TopWindPosition = _interpolator.TopWindPosition;
				TopWindDirection = _interpolator.TopWindDirection;
				CloudDensity = _interpolator.Cloudness;
				Fog = _interpolator.ScaterringFogDensity;
				FallingWater = _interpolator.Rain;
				LightningProbobility = _interpolator.LightningProbobility;
				LyingWater = _interpolator.LyingWater;
				Temperature = _interpolator.Temperature;
			}
		}
	}

	private class _E8A4
	{
		public LightningController LightningController;

		private readonly long m__E000;

		public float Probobility;

		private long _E001;

		private int _E002;

		private long _E003;

		public _E8A4(float _E000)
		{
			this.m__E000 = (long)(_E000 * 10000000f);
		}

		public void Update(long dateTime)
		{
			long num = dateTime / this.m__E000;
			if (_E001 != num)
			{
				_E001 = num;
				_E002 = _E000(num);
				if (_E5B0._E007(_E002 ^ 0x7CB33B, 0f, 1f) < Probobility)
				{
					_E003 = num * this.m__E000 + (long)(_E5B0._E007(_E002 ^ 0xE2866, 0f, 1f) * (float)this.m__E000);
				}
				else
				{
					_E003 = long.MaxValue;
				}
			}
			if (dateTime > _E003)
			{
				LightningController._E000(_E002);
				_E003 = long.MaxValue;
			}
		}

		private static int _E000(long _E000)
		{
			_E000 ^= _E000 >> 32;
			int num = _E5B0._E002((int)_E000);
			num ^= num << 15;
			num ^= num << (((num & 0xF) + 8) & 0x1F);
			return _E5B0._E002(num);
		}
	}

	[Serializable]
	public class ToDController
	{
		[Header("midnight(-1) sunrize/sunset(0) midday(1)")]
		public Vector2 RayleighMultiplierMinMax;

		public AnimationCurve RayleighMultiplier;

		public Vector2 MieMultiplierMinMax;

		public AnimationCurve MieMultiplier;

		[Header("1 - DirectionalityMult * Directionality")]
		public float DirectionalityMult;

		public AnimationCurve Directionality;

		public Vector2 BrightnessMinMax;

		public AnimationCurve Brightness;

		public float BrightnessOvercast;

		public Vector2 ContrastMinMax;

		public AnimationCurve Contrast;

		[_E170(0f, 1f, -1f)]
		[Space(16f)]
		public Vector2 MoonLightMinMax;

		[Space(16f)]
		public Gradient LightColor;

		[Header("SHAmbient")]
		public AmbientLight AmbientLightScript;

		public AmbientHighlight AmbientHighlightScript;

		public bool HighlightWithoutTopHarmonics = true;

		[Space(16f)]
		public AnimationCurve TopHarmonicIntensity;

		public AnimationCurve HorizontHarmonicIntensity;

		public AnimationCurve BounceHarmonicIntensity;

		public AnimationCurve ForwarHarmonicIntensity;

		[Space(16f)]
		public Gradient ForwarHarmonicMultiplyer = new Gradient
		{
			colorKeys = new GradientColorKey[1]
			{
				new GradientColorKey(new Color(0.5f, 0.5f, 0.5f), 0f)
			}
		};

		public Gradient BackwardHarmonicMultiplyer = new Gradient
		{
			colorKeys = new GradientColorKey[1]
			{
				new GradientColorKey(new Color(0.5f, 0.5f, 0.5f), 0f)
			}
		};

		[Space(16f)]
		public Gradient AddTopAmbient;

		public Gradient AddAmbient;

		[Space(16f)]
		public AnimationCurve AmbientBrightness;

		public AnimationCurve AmbientSaturation;

		public AnimationCurve AmbientContrast;

		public Color CloudnessLightColor;

		public float Писька;

		[Header("Delete please!")]
		public Color IndorAmbientColor;

		public float MinOutdorAmbientValue;

		public SphericalHarmonicsL2 SH { get; private set; }

		public void Update()
		{
			TOD_Sky instance = TOD_Sky.Instance;
			float y = instance.SunDirection.y;
			instance.Atmosphere.RayleighMultiplier = Mathf.LerpUnclamped(RayleighMultiplierMinMax.x, RayleighMultiplierMinMax.y, RayleighMultiplier.Evaluate(y));
			instance.Atmosphere.MieMultiplier = Mathf.LerpUnclamped(MieMultiplierMinMax.x, MieMultiplierMinMax.y, MieMultiplier.Evaluate(y));
			instance.Atmosphere.Directionality = 1f - Directionality.Evaluate(y) * DirectionalityMult;
			instance.Atmosphere.Brightness = Mathf.LerpUnclamped(BrightnessMinMax.x, BrightnessMinMax.y, Brightness.Evaluate(y));
			instance.Atmosphere.Brightness *= 1f - instance.Atmosphere.Fogginess * BrightnessOvercast;
			instance.Atmosphere.Contrast = Mathf.LerpUnclamped(ContrastMinMax.x, ContrastMinMax.y, Contrast.Evaluate(y));
			float num = y * 0.5f + 0.5f;
			instance.Components.LightSource.color = _E003(LightColor.Evaluate(num), 1f - instance.Atmosphere.Fogginess);
			float t = 0.5f - 0.5f * Vector3.Dot(instance.MoonDirection, instance.SunDirection);
			instance.Night.ColorMultiplier = Mathf.LerpUnclamped(MoonLightMinMax.x, MoonLightMinMax.y, t);
			SH = _E000(instance, y, num);
			if (AmbientLightScript != null)
			{
				AmbientLightScript._E007(SH);
				if (AmbientHighlightScript != null)
				{
					AmbientHighlightScript._E002((!HighlightWithoutTopHarmonics) ? SH : _E001(instance, y, num));
				}
				RenderSettings.ambientMode = AmbientMode.Flat;
				RenderSettings.ambientLight = Color.black;
				RenderSettings.ambientIntensity = 0f;
			}
			else
			{
				RenderSettings.ambientMode = AmbientMode.Skybox;
				RenderSettings.skybox = instance.Resources.SkyboxMaterial;
				RenderSettings.ambientLight = Color.black;
				RenderSettings.ambientIntensity = 1f;
				RenderSettings.ambientProbe = SH;
			}
		}

		public SphericalHarmonicsL2 _E000(TOD_Sky _E000, float _E001, float _E002)
		{
			SphericalHarmonicsL2 sphericalHarmonicsL = default(SphericalHarmonicsL2);
			Color color = ForwarHarmonicMultiplyer.Evaluate(_E002) * 2f * ForwarHarmonicIntensity.Evaluate(_E002);
			Color color2 = BackwardHarmonicMultiplyer.Evaluate(_E002) * 2f;
			float num = TopHarmonicIntensity.Evaluate(_E001);
			float num2 = HorizontHarmonicIntensity.Evaluate(_E002);
			float fogginess = _E000.Atmosphere.Fogginess;
			float density = Instance.CloudsController.Density;
			Vector3 sunDirection = _E000.SunDirection;
			sunDirection.y = 0f;
			sunDirection.Normalize();
			Vector3[] array = new Vector3[5]
			{
				Vector3.up,
				sunDirection,
				-sunDirection,
				new Vector3(sunDirection.z, 0f, 0f - sunDirection.x),
				new Vector3(0f - sunDirection.z, 0f, sunDirection.x)
			};
			float num3 = AmbientContrast.Evaluate(_E001);
			float num4 = AmbientSaturation.Evaluate(_E001);
			float num5 = AmbientBrightness.Evaluate(_E001);
			float num6 = Mathf.Lerp(0.003f, 0.25f, Mathf.InverseLerp(0.07f, 1f, _E001));
			float num7 = Mathf.Lerp(1f, 0.3f, fogginess);
			num4 *= 1f - fogginess;
			float num8 = Mathf.InverseLerp(-0.4f, 0.2f, density);
			float num9 = 1f + num8;
			num *= num9;
			float num10 = Mathf.Max(1f - (density + fogginess) * 1.3f, 0f);
			for (int i = 0; i < array.Length; i++)
			{
				Vector3 vector = array[i];
				Color color3 = _E000._E003(vector, _E001: false);
				if (i == 1)
				{
					color3 *= color;
				}
				if (i == 2)
				{
					color3 *= color2;
				}
				color3 = _E004(color3, num3);
				color3 = _E005(num6, color3, num7);
				color3 = _E003(color3, num4);
				color3 *= num5;
				color3 = ToDController._E002(color3);
				float intensity = ((i != 0) ? num2 : num);
				sphericalHarmonicsL.AddDirectionalLight(vector, color3, intensity);
			}
			Color color4 = _E000.Components.LightSource.color;
			color4 = _E004(color4, num3);
			color4 = _E005(num6, color4, num7);
			color4 = _E003(color4, num4);
			color4 *= num5;
			color4 = ToDController._E002(color4);
			Vector3 vector2 = -_E000.SunDirection;
			vector2 = (vector2 + Vector3.down).normalized;
			float intensity2 = BounceHarmonicIntensity.Evaluate(_E001) * num10;
			sphericalHarmonicsL.AddDirectionalLight(vector2, color4, intensity2);
			Color color5 = AddTopAmbient.Evaluate(_E002);
			color5 = _E004(color5, num3);
			color5 = _E005(num6, color5, num7);
			color5 = _E003(color5, num4);
			color5 *= num5;
			color5 = ToDController._E002(color5);
			sphericalHarmonicsL.AddDirectionalLight(Vector3.up, color5, 1f);
			Color color6 = AddAmbient.Evaluate(_E002);
			color6 += CloudnessLightColor * Mathf.Clamp01(_E001) * num9;
			color6 = _E004(color6, num3);
			color6 = _E005(num6, color6, num7);
			color6 = _E003(color6, num4);
			color6 *= num5;
			color6 = ToDController._E002(color6);
			sphericalHarmonicsL.AddAmbientLight(color6);
			SphericalHarmonicsL2 sphericalHarmonicsL2 = default(SphericalHarmonicsL2);
			if (!Application.isPlaying)
			{
				sphericalHarmonicsL2.AddAmbientLight(IndorAmbientColor);
			}
			else
			{
				sphericalHarmonicsL2.AddAmbientLight(EnvironmentManager.IndorColor);
			}
			float harmonicsDaylight = EnvironmentManager.HarmonicsDaylight;
			harmonicsDaylight = Mathf.Lerp(MinOutdorAmbientValue, 1f, harmonicsDaylight);
			return sphericalHarmonicsL * (1f - harmonicsDaylight) + sphericalHarmonicsL2 * harmonicsDaylight;
		}

		public SphericalHarmonicsL2 _E001(TOD_Sky _E000, float _E001, float _E002)
		{
			SphericalHarmonicsL2 sphericalHarmonicsL = default(SphericalHarmonicsL2);
			Color color = ForwarHarmonicMultiplyer.Evaluate(_E002) * 2f * ForwarHarmonicIntensity.Evaluate(_E002);
			Color color2 = BackwardHarmonicMultiplyer.Evaluate(_E002) * 2f;
			float num = 0f;
			float num2 = HorizontHarmonicIntensity.Evaluate(_E002);
			float fogginess = _E000.Atmosphere.Fogginess;
			float density = Instance.CloudsController.Density;
			Vector3 sunDirection = _E000.SunDirection;
			sunDirection.y = 0f;
			sunDirection.Normalize();
			Vector3[] array = new Vector3[5]
			{
				Vector3.up,
				sunDirection,
				-sunDirection,
				new Vector3(sunDirection.z, 0f, 0f - sunDirection.x),
				new Vector3(0f - sunDirection.z, 0f, sunDirection.x)
			};
			float num3 = AmbientContrast.Evaluate(_E001);
			float num4 = AmbientSaturation.Evaluate(_E001);
			float num5 = AmbientBrightness.Evaluate(_E001);
			float num6 = Mathf.Lerp(0.003f, 0.25f, Mathf.InverseLerp(0.07f, 1f, _E001));
			float num7 = Mathf.Lerp(1f, 0.3f, fogginess);
			num4 *= 1f - fogginess;
			float num8 = Mathf.InverseLerp(-0.4f, 0.2f, density);
			float num9 = 1f + num8;
			float num10 = Mathf.Max(1f - (density + fogginess) * 1.3f, 0f);
			for (int i = 0; i < array.Length; i++)
			{
				Vector3 vector = array[i];
				Color color3 = _E000._E003(vector, _E001: false);
				if (i == 1)
				{
					color3 *= color;
				}
				if (i == 2)
				{
					color3 *= color2;
				}
				color3 = _E004(color3, num3);
				color3 = _E005(num6, color3, num7);
				color3 = _E003(color3, num4);
				color3 *= num5;
				color3 = ToDController._E002(color3);
				float intensity = ((i != 0) ? num2 : num);
				sphericalHarmonicsL.AddDirectionalLight(vector, color3, intensity);
			}
			Color color4 = _E000.Components.LightSource.color;
			color4 = _E004(color4, num3);
			color4 = _E005(num6, color4, num7);
			color4 = _E003(color4, num4);
			color4 *= num5;
			color4 = ToDController._E002(color4);
			Vector3 vector2 = -_E000.SunDirection;
			vector2 = (vector2 + Vector3.down).normalized;
			float intensity2 = BounceHarmonicIntensity.Evaluate(_E001) * num10;
			sphericalHarmonicsL.AddDirectionalLight(vector2, color4, intensity2);
			Color color5 = AddAmbient.Evaluate(_E002);
			color5 += CloudnessLightColor * Mathf.Clamp01(_E001) * num9;
			color5 = _E004(color5, num3);
			color5 = _E005(num6, color5, num7);
			color5 = _E003(color5, num4);
			color5 *= num5;
			color5 = ToDController._E002(color5);
			sphericalHarmonicsL.AddAmbientLight(color5);
			SphericalHarmonicsL2 sphericalHarmonicsL2 = default(SphericalHarmonicsL2);
			if (!Application.isPlaying)
			{
				sphericalHarmonicsL2.AddAmbientLight(IndorAmbientColor);
			}
			else
			{
				sphericalHarmonicsL2.AddAmbientLight(EnvironmentManager.IndorColor);
			}
			float harmonicsDaylight = EnvironmentManager.HarmonicsDaylight;
			harmonicsDaylight = Mathf.Lerp(MinOutdorAmbientValue, 1f, harmonicsDaylight);
			return sphericalHarmonicsL * (1f - harmonicsDaylight) + sphericalHarmonicsL2 * harmonicsDaylight;
		}

		private static Color _E002(Color _E000)
		{
			return new Color(Mathf.Max(0f, _E000.r), Mathf.Max(0f, _E000.g), Mathf.Max(0f, _E000.b));
		}

		public static Color _E003(Color _E000, float _E001)
		{
			float a = (_E000.r + _E000.g + _E000.b) * (1f / 3f);
			return new Color(Mathf.LerpUnclamped(a, _E000.r, _E001), Mathf.LerpUnclamped(a, _E000.g, _E001), Mathf.LerpUnclamped(a, _E000.b, _E001));
		}

		public static Color _E004(Color _E000, float _E001)
		{
			return new Color(Mathf.LerpUnclamped(0.5f, _E000.r, _E001), Mathf.LerpUnclamped(0.5f, _E000.g, _E001), Mathf.LerpUnclamped(0.5f, _E000.b, _E001));
		}

		private static Color _E005(float _E000, Color _E001, float _E002)
		{
			return new Color(Mathf.LerpUnclamped(_E000, _E001.r, _E002), Mathf.LerpUnclamped(_E000, _E001.g, _E002), Mathf.LerpUnclamped(_E000, _E001.b, _E002));
		}
	}

	public class _E8A5
	{
		public readonly Queue<_E5DC> WeatherNodes = new Queue<_E5DC>();

		public double2 MainWindPosition;

		public double2 MainWindDirection;

		public double2 TopWindPosition;

		public double2 TopWindDirection;

		public float Cloudness;

		public float ScaterringFogDensity;

		public float ScaterringFogHeight;

		public float Rain;

		public float LightningProbobility;

		public float LyingWater;

		public float Temperature;

		private _E5DC m__E000;

		private _E5DC m__E001;

		private long m__E002;

		public void _E000()
		{
			GUILayout.BeginVertical(_E914._E000(91306));
			GUILayout.Label(_E914._E000(95096) + _E5C4._E004(this.m__E000));
			GUILayout.Label(_E914._E000(95057) + _E5C4._E004(this.m__E001));
			GUILayout.Label(_E914._E000(95046) + MainWindPosition);
			GUILayout.Label(_E914._E000(95028) + MainWindDirection);
			GUILayout.Label(_E914._E000(95017) + Cloudness);
			GUILayout.Label(_E914._E000(94998) + ScaterringFogDensity);
			GUILayout.Label(_E914._E000(94984) + ScaterringFogHeight);
			GUILayout.Label(_E914._E000(95203) + Rain);
			GUILayout.Label(_E914._E000(95205) + LightningProbobility);
			GUILayout.Label(_E914._E000(95199) + LyingWater);
			GUILayout.Label(_E914._E000(95179) + Temperature);
			GUILayout.EndVertical();
		}

		public void _E001(long _E000)
		{
			double num = (double)(_E000 - this.m__E002) / 864000000000.0;
			this.m__E002 = _E000;
			if (this.m__E001 == null || _E000 > this.m__E001.Time)
			{
				if (WeatherNodes.Count == 0)
				{
					if (this.m__E001 != null)
					{
						float num2 = 1.1574074E-05f;
						double num3 = (double)(_E000 - this.m__E001.Time) / 864000000000.0;
						MainWindPosition += (double2)this.m__E001.MainWindDirection * num;
						MainWindDirection = this.m__E001.MainWindDirection * num2;
						Temperature = this.m__E001.Temperature;
						Cloudness = this.m__E001.Cloudness;
						ScaterringFogDensity = this.m__E001.ScaterringFogDensity;
						ScaterringFogHeight = this.m__E001.ScaterringFogHeight;
						Rain = this.m__E001.Rain;
						LightningProbobility = Mathf.InverseLerp(0.7f, 1f, this.m__E001.Rain);
						LyingWater = _E5DB._E005(this.m__E001.LyingWater, this.m__E001.Rain, this.m__E001.Rain, this.m__E001.Temperature, this.m__E001.Temperature, 1f, (float)num3);
						LyingWater = Math.Max(LyingWater, Instance.MinLaingVater);
					}
					return;
				}
				this.m__E000 = this.m__E001;
				this.m__E001 = WeatherNodes.Dequeue();
				if (this.m__E000 == null)
				{
					if (WeatherNodes.Count == 0)
					{
						return;
					}
					this.m__E000 = this.m__E001;
					this.m__E001 = WeatherNodes.Dequeue();
				}
			}
			double num4 = this.m__E001.Time - this.m__E000.Time;
			double num5 = (double)(_E000 - this.m__E000.Time) / num4;
			double num6 = _E003(num5);
			double num7 = num4 / 864000000000.0;
			_E004(num5, num7, this.m__E000.MainWindPosition, this.m__E000.MainWindDirection, this.m__E001.MainWindPosition, this.m__E001.MainWindDirection, out MainWindPosition, out MainWindDirection);
			_E004(num5, num7, this.m__E000.TopWindPosition, this.m__E000.TopWindDirection, this.m__E001.TopWindPosition, this.m__E001.TopWindDirection, out TopWindPosition, out TopWindDirection);
			Temperature = Mathf.Lerp(this.m__E000.Temperature, this.m__E001.Temperature, (float)num6);
			Cloudness = Mathf.Lerp(this.m__E000.Cloudness, this.m__E001.Cloudness, (float)num6);
			ScaterringFogDensity = Mathf.Lerp(this.m__E000.ScaterringFogDensity, this.m__E001.ScaterringFogDensity, (float)num6);
			ScaterringFogHeight = Mathf.Lerp(this.m__E000.ScaterringFogHeight, this.m__E001.ScaterringFogHeight, (float)num6);
			Rain = Mathf.Lerp(this.m__E000.Rain, this.m__E001.Rain, (float)num5);
			LightningProbobility = Mathf.InverseLerp(0.7f, 1f, Rain);
			LyingWater = _E5DB._E005(this.m__E000.LyingWater, this.m__E000.Rain, this.m__E001.Rain, this.m__E000.Temperature, this.m__E001.Temperature, (float)num7, (float)num5);
			LyingWater = Math.Max(LyingWater, Instance.MinLaingVater);
		}

		public _E5DC _E002(long _E000)
		{
			_E5DC obj = new _E5DC();
			obj.Time = _E000;
			_E5DC obj2 = null;
			_E5DC obj3 = null;
			foreach (_E5DC weatherNode in WeatherNodes)
			{
				if (obj2 == null)
				{
					if (_E000 > weatherNode.Time)
					{
						obj2 = weatherNode;
					}
				}
				else
				{
					obj3 = weatherNode;
				}
			}
			if (obj2 == null)
			{
				return null;
			}
			if (obj3 == null)
			{
				obj.Wind = obj2.Wind;
				obj.AtmospherePressure = obj2.AtmospherePressure;
				obj.Temperature = obj2.Temperature;
				obj.Cloudness = obj2.Cloudness;
				obj.ScaterringFogDensity = obj2.ScaterringFogDensity;
				obj.ScaterringFogHeight = obj2.ScaterringFogHeight;
				obj.Rain = obj2.Rain;
				obj.LyingWater = obj2.LyingWater;
			}
			double num = obj3.Time - obj2.Time;
			double num2 = (double)(_E000 - obj2.Time) / num;
			double num3 = _E003(num2);
			double num4 = num / 864000000000.0;
			obj.Wind = Mathf.Lerp(obj2.Wind, obj3.Wind, (float)num3);
			obj.AtmospherePressure = Mathf.Lerp(obj2.AtmospherePressure, obj3.AtmospherePressure, (float)num3);
			obj.Temperature = Mathf.Lerp(obj2.Temperature, obj3.Temperature, (float)num3);
			obj.Cloudness = Mathf.Lerp(obj2.Cloudness, obj3.Cloudness, (float)num3);
			obj.ScaterringFogDensity = Mathf.Lerp(obj2.ScaterringFogDensity, obj3.ScaterringFogDensity, (float)num3);
			obj.ScaterringFogHeight = Mathf.Lerp(obj2.ScaterringFogHeight, obj3.ScaterringFogHeight, (float)num3);
			obj.Rain = Mathf.Lerp(obj2.Rain, obj3.Rain, (float)num2);
			obj.LyingWater = _E5DB._E005(obj2.LyingWater, obj2.Rain, obj3.Rain, obj2.Temperature, obj3.Temperature, (float)num4, (float)num2);
			obj.LyingWater = Math.Max(obj.LyingWater, Instance.MinLaingVater);
			return obj;
		}

		private static double _E003(double _E000)
		{
			return _E000 * _E000 * (3.0 - 2.0 * _E000);
		}

		private static void _E004(double _E000, double _E001, double2 _E002, double2 _E003, double2 _E004, double2 _E005, out double2 _E006, out double2 _E007)
		{
			double2 double3 = _E003 * _E001;
			double2 double4 = _E005 * _E001;
			double2 double5 = _E8A5._E005(_E000, _E002, double3, _E004, double4);
			double2 double6 = _E8A5._E005(_E000 + 0.001, _E002, double3, _E004, double4);
			double2 double7 = double6 - double5;
			double magnitude = double7.magnitude;
			double num = _E8A5._E006(_E003.magnitude, _E005.magnitude, _E000);
			double7 *= num / magnitude;
			if (magnitude == 0.0)
			{
				double7 = default(double2);
			}
			_E006 = double5;
			_E007 = double7 * 0.001;
		}

		private static double2 _E005(double _E000, double2 _E001, double2 _E002, double2 _E003, double2 _E004)
		{
			double num = _E000 * _E000;
			double num2 = num * _E000;
			double num3 = 3.0 * num;
			double num4 = 2.0 * num2;
			return (num4 - num3 + 1.0) * _E001 + (num2 - 2.0 * num + _E000) * _E002 + (num3 - num4) * _E003 + (num2 - num) * _E004;
		}

		public static double _E006(double _E000, double _E001, double _E002)
		{
			return _E000 + (_E001 - _E000) * _E002;
		}
	}

	[Serializable]
	public struct double2(double _E000, double _E001)
	{
		public const double kEpsilon = 9.999999747378752E-06;

		public double x = _E000;

		public double y = _E001;

		public double this[int index]
		{
			get
			{
				return index switch
				{
					0 => x, 
					1 => y, 
					_ => throw new IndexOutOfRangeException(_E914._E000(95158)), 
				};
			}
			set
			{
				switch (index)
				{
				case 0:
					x = value;
					break;
				case 1:
					y = value;
					break;
				default:
					throw new IndexOutOfRangeException(_E914._E000(95158));
				}
			}
		}

		public double magnitude => Math.Sqrt(x * x + y * y);

		public double sqrMagnitude => x * x + y * y;

		public override string ToString()
		{
			return string.Format(_E914._E000(95151), x, y);
		}

		public string _E000(string _E000)
		{
			return string.Format(_E914._E000(51422), x.ToString(_E000), y.ToString(_E000));
		}

		public override bool Equals(object other)
		{
			if (!(other is Vector2 vector))
			{
				return false;
			}
			return x.Equals(vector.x) && y.Equals(vector.y);
		}

		public override int GetHashCode()
		{
			return x.GetHashCode() ^ (y.GetHashCode() << 2);
		}

		public static implicit operator double2(Vector2 v)
		{
			return new double2(v.x, v.y);
		}

		public static implicit operator Vector2(double2 v)
		{
			return new Vector2((float)v.x, (float)v.y);
		}

		public static double2 operator +(double2 a, double2 b)
		{
			return new double2(a.x + b.x, a.y + b.y);
		}

		public static double2 operator -(double2 a, double2 b)
		{
			return new double2(a.x - b.x, a.y - b.y);
		}

		public static double2 operator -(double2 a)
		{
			return new double2(0.0 - a.x, 0.0 - a.y);
		}

		public static double2 operator *(double2 a, double d)
		{
			return new double2(a.x * d, a.y * d);
		}

		public static double2 operator *(double d, double2 a)
		{
			return new double2(a.x * d, a.y * d);
		}

		public static double2 operator *(double2 d, double2 a)
		{
			return new double2(a.x * d.x, a.y * d.y);
		}

		public static double2 operator /(double2 a, double d)
		{
			return new double2(a.x / d, a.y / d);
		}

		public static bool operator ==(double2 lhs, double2 rhs)
		{
			return (lhs - rhs).sqrMagnitude < 0.0;
		}

		public static bool operator !=(double2 lhs, double2 rhs)
		{
			return (lhs - rhs).sqrMagnitude >= 0.0;
		}
	}

	public static WeatherController Instance;

	public CloudsController CloudsController;

	public LightningController LightningController;

	public WindController WindController;

	public RainController RainController;

	public Camera PlayerCamera;

	public AnimationCurve SunPosition;

	[Header("GlobalFog")]
	public Gradient GlobalFogColor;

	public float GlobalFogOvercast;

	public AnimationCurve GlobalFogY;

	public AnimationCurve GlobalFogStrength;

	[_E170(-0.5f, 1f, -1f)]
	[Header("Desaturate")]
	public Vector2 MinMaxAmmount;

	[Header("SunShafts")]
	public Gradient SunShaftsColor;

	public AnimationCurve SunShaftsSunRadius = AnimationCurve.Linear(-1f, 1f, 1f, 1f);

	public AnimationCurve SunShaftsIntensity = AnimationCurve.Linear(-1f, 1f, 1f, 1f);

	public AnimationCurve SunShaftsRayLength = AnimationCurve.Linear(-1f, 1f, 1f, 1f);

	[Tooltip("bigger value summons lightning rarely")]
	[Space(16f)]
	public float LightningSummonBandWidth = 20f;

	public float MinLaingVater;

	public AnimationCurve FogMultyplyer;

	public ToDController TimeOfDayController;

	public DebugMode Debug;

	private TOD_Scattering m__E000;

	private CustomGlobalFog m__E001;

	private DesaturateEffect m__E002;

	private UnityStandardAssets.ImageEffects.SunShafts m__E003;

	private _E8A5 m__E004;

	private _E8A4 m__E005;

	public float CubemapDayMult = 0.55f;

	public float CubemapNightMult = -0.78f;

	private static Action m__E006;

	[CompilerGenerated]
	private float _E007;

	public float SunHeight
	{
		[CompilerGenerated]
		get
		{
			return _E007;
		}
		[CompilerGenerated]
		set
		{
			_E007 = value;
		}
	}

	private static event Action _E000
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			WeatherController.m__E006 = (Action)Delegate.Combine(WeatherController.m__E006, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			WeatherController.m__E006 = (Action)Delegate.Remove(WeatherController.m__E006, value);
		}
	}

	private void OnGUI()
	{
		if (WeatherController.m__E006 != null)
		{
			WeatherController.m__E006();
		}
	}

	private void Awake()
	{
		if (Instance != null && Instance != this && Instance.gameObject != null)
		{
			UnityEngine.Debug.LogError(_E914._E000(97549));
			UnityEngine.Debug.Break();
			return;
		}
		Instance = this;
		_E6C3._E001 += _E002;
		this.m__E004 = new _E8A5();
		Debug._E000(this.m__E004);
		this.m__E005 = new _E8A4(LightningSummonBandWidth);
		this.m__E005.LightningController = LightningController;
	}

	internal void _E000(_E5DC[] _E000, DateTime _E001)
	{
		_E5DB obj = new _E5DB();
		foreach (_E5DC obj2 in _E000)
		{
			obj._E001(obj2);
		}
		foreach (_E5DC obj3 in _E000)
		{
			_E005(obj3);
		}
		Debug.Enabled = false;
		UnityEngine.Debug.Log(_E5C4._E004(_E000));
		TOD_Sky.Instance.Cycle.DateTime = _E001;
	}

	private void Start()
	{
		if (TOD_Sky.Instances.Count != 1)
		{
			UnityEngine.Debug.LogError(_E914._E000(97754) + ((TOD_Sky.Instances.Count <= 1) ? _E914._E000(97699) : _E914._E000(97719)) + _E914._E000(97701));
			UnityEngine.Debug.Break();
			return;
		}
		if (Application.isEditor && PlayerCamera != null)
		{
			_E6C3._E005(PlayerCamera);
		}
		Shader.EnableKeyword(_E914._E000(97690));
		Shader.SetGlobalFloat(_E914._E000(97673), CubemapNightMult);
		Shader.SetGlobalFloat(_E914._E000(94817), CubemapDayMult);
	}

	public void _E001()
	{
		_E6C3._E005(PlayerCamera);
		CloudsController._E000();
	}

	private void _E002()
	{
		Camera camera = _E6C3.Camera;
		if (TOD_Sky.Instance == null)
		{
			UnityEngine.Debug.Log(_E914._E000(94811));
		}
		this.m__E001 = camera.GetComponent<CustomGlobalFog>();
		this.m__E000 = camera.GetComponent<TOD_Scattering>();
		this.m__E002 = camera.GetComponent<DesaturateEffect>();
		this.m__E003 = camera.GetComponent<UnityStandardAssets.ImageEffects.SunShafts>();
		if (this.m__E001 == null)
		{
			UnityEngine.Debug.Log(_E914._E000(94734));
		}
		if (this.m__E000 == null)
		{
			UnityEngine.Debug.Log(_E914._E000(94929));
		}
		if (this.m__E002 == null)
		{
			UnityEngine.Debug.Log(_E914._E000(94901));
		}
		if (this.m__E003 == null)
		{
			UnityEngine.Debug.Log(_E914._E000(94879));
		}
		if (this.m__E000 != null)
		{
			this.m__E000.sky = TOD_Sky.Instance;
		}
		if (this.m__E003 != null)
		{
			this.m__E003.sunTransform = TOD_Sky.Instance.Components.LightTransform;
		}
		CloudsController._E001(camera.transform);
	}

	private void OnDestroy()
	{
		_E6C3._E001 -= _E002;
		Shader.DisableKeyword(_E914._E000(97690));
	}

	private void LateUpdate()
	{
		_E003();
		if (this.m__E004 == null)
		{
			Awake();
		}
		long ticks = TOD_Sky.Instance.Cycle.DateTime.Ticks;
		this.m__E004._E001(ticks);
		TimeOfDayController.Update();
		Debug._E001(ticks);
		this.m__E005.Update(ticks);
		_E004();
	}

	private void _E003()
	{
		TOD_Sky instance = TOD_Sky.Instance;
		float y = instance.SunDirection.y;
		SunPosition = new AnimationCurve(new Keyframe(-1f, 0f), new Keyframe(y - 0.01f, 0f), new Keyframe(y, 1f), new Keyframe(y + 0.01f, 0f), new Keyframe(1f, 0f));
	}

	private void _E004()
	{
		TOD_Sky instance = TOD_Sky.Instance;
		float num = (SunHeight = instance.SunDirection.y);
		float num2 = num;
		float time = num2 * 0.5f + 0.5f;
		float num3 = this.m__E004.ScaterringFogDensity * FogMultyplyer.Evaluate(num2);
		if (this.m__E001 != null)
		{
			this.m__E001.FogColor = ToDController._E003(GlobalFogColor.Evaluate(time), 1f - instance.Atmosphere.Fogginess);
			this.m__E001.FogColor *= 1f - instance.Atmosphere.Fogginess * GlobalFogOvercast;
			this.m__E001.FogY = GlobalFogY.Evaluate(num2);
			this.m__E001.FogStrength = GlobalFogStrength.Evaluate(num2);
		}
		TimeOfDayController.ContrastMinMax.y = 1.5f - this.m__E004.Cloudness * 0.5f;
		CloudsController.Density = this.m__E004.Cloudness;
		double num4 = instance.Components.Time.GameDateTime?.TimeFactor ?? 1f;
		CloudsController.CloudPosition = -this.m__E004.MainWindPosition * (WindController.CloudWindMultiplier / num4);
		CloudsController.FogDensity = num3;
		instance.Components.Animation.CloudPosition = this.m__E004.TopWindPosition;
		Vector2 vector = this.m__E004.MainWindDirection;
		WindController._E000(vector);
		if (this.m__E000 != null)
		{
			this.m__E000.GlobalDensity = num3;
		}
		this.m__E005.Probobility = this.m__E004.LightningProbobility;
		float num5 = Mathf.Max(this.m__E004.Cloudness * 0.5f, 0f) + this.m__E004.Rain * 0.5f;
		instance.Atmosphere.Fogginess = Mathf.Clamp01(num5);
		RainController._E003(this.m__E004.Rain);
		RainController.FallingVector = vector * WindController.RainWindMultiplier;
		RainController._E002(this.m__E004.LyingWater);
		if (this.m__E002 != null)
		{
			this.m__E002.desaturateAmount = Mathf.Lerp(MinMaxAmmount.x, MinMaxAmmount.y, num5);
		}
		if (this.m__E003 != null)
		{
			this.m__E003.SunDirection = instance.SunDirection;
			this.m__E003.sunColor = ToDController._E003(SunShaftsColor.Evaluate(time), 1f - instance.Atmosphere.Fogginess);
			this.m__E003.maxRadius = SunShaftsSunRadius.Evaluate(num2);
			this.m__E003.sunShaftIntensity = SunShaftsIntensity.Evaluate(num2) * (1f - instance.Atmosphere.Fogginess);
			this.m__E003.sunShaftBlurRadius = SunShaftsRayLength.Evaluate(num2);
		}
	}

	public void _E005(_E5DC _E000)
	{
		this.m__E004.WeatherNodes.Enqueue(_E000);
	}

	public _E5DC _E006(DateTime _E000)
	{
		return this.m__E004._E002(_E000.Ticks);
	}
}
