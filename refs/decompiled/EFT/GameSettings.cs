using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Prism.Utils;
using UnityEngine;
using UnityEngine.Audio;
using UnityStandardAssets.CinematicEffects;
using UnityStandardAssets.ImageEffects;

namespace EFT;

[Serializable]
public sealed class GameSettings
{
	public class _E561
	{
		[CompilerGenerated]
		private sealed class _E562
		{
			private sealed class _E563
			{
				internal AmbientOcclusion _E000;

				internal _E562 _E001;

				internal void _E000(float _E000)
				{
					this._E000.enabled = false;
				}

				internal void _E001(float _E000)
				{
					this._E000.enabled = true;
					this._E000.settings.sampleCount = AmbientOcclusion.SampleCount.Low;
					this._E000.settings.downsampling = true;
				}

				internal void _E002(float _E000)
				{
					this._E000.enabled = true;
					this._E000.settings.sampleCount = AmbientOcclusion.SampleCount.Medium;
				}

				internal void _E003(float _E000)
				{
					this._E000.enabled = true;
					this._E000.settings.sampleCount = AmbientOcclusion.SampleCount.High;
				}
			}

			internal float _E000;

			internal void _E000(AmbientOcclusion _E000)
			{
				GameSettings._E001((int)this._E000, (Action<float>)delegate
				{
					_E000.enabled = false;
				}, (Action<float>)delegate
				{
					_E000.enabled = true;
					_E000.settings.sampleCount = AmbientOcclusion.SampleCount.Low;
					_E000.settings.downsampling = true;
				}, (Action<float>)delegate
				{
					_E000.enabled = true;
					_E000.settings.sampleCount = AmbientOcclusion.SampleCount.Medium;
				}, (Action<float>)delegate
				{
					_E000.enabled = true;
					_E000.settings.sampleCount = AmbientOcclusion.SampleCount.High;
				}, (Action<float>)null);
			}
		}

		[CompilerGenerated]
		private sealed class _E564
		{
			internal float _E000;

			internal void _E000(ChromaticAberration _E000)
			{
				_E000.enabled = this._E000 > 0f;
			}
		}

		[CompilerGenerated]
		private sealed class _E565
		{
			internal float _E000;

			internal void _E000(PrismEffects _E000)
			{
				_E000.useNoise = this._E000 > 0f;
			}
		}

		[CompilerGenerated]
		private sealed class _E566
		{
			private sealed class _E567
			{
				internal CandelaSSRR _E000;

				internal _E566 _E001;

				internal void _E000(float _E000)
				{
					this._E000.enabled = false;
				}

				internal void _E001(float _E000)
				{
					this._E000.enabled = true;
					this._E000.qualityIndex = 1;
				}

				internal void _E002(float _E000)
				{
					this._E000.enabled = true;
					this._E000.qualityIndex = 1;
				}

				internal void _E003(float _E000)
				{
					this._E000.enabled = true;
					this._E000.qualityIndex = 2;
				}

				internal void _E004(float _E000)
				{
					this._E000.enabled = true;
					this._E000.qualityIndex = 3;
				}
			}

			internal float _E000;

			internal void _E000(CandelaSSRR _E000)
			{
				GameSettings._E001((int)this._E000, (Action<float>)delegate
				{
					_E000.enabled = false;
				}, (Action<float>)delegate
				{
					_E000.enabled = true;
					_E000.qualityIndex = 1;
				}, (Action<float>)delegate
				{
					_E000.enabled = true;
					_E000.qualityIndex = 1;
				}, (Action<float>)delegate
				{
					_E000.enabled = true;
					_E000.qualityIndex = 2;
				}, (Action<float>)delegate
				{
					_E000.enabled = true;
					_E000.qualityIndex = 3;
				});
			}
		}

		[CompilerGenerated]
		private sealed class _E568
		{
			private sealed class _E569
			{
				internal PrismEffects _E000;

				internal _E568 _E001;

				internal void _E000(float _E000)
				{
					this._E000.useAmbientObscurance = false;
				}

				internal void _E001(float _E000)
				{
					this._E000.useAmbientObscurance = true;
					this._E000.aoSampleCount = SampleCount.Low;
					this._E000.aoDownsample = true;
					this._E000.aoBlurType = AOBlurType.Fast;
				}

				internal void _E002(float _E000)
				{
					this._E000.useAmbientObscurance = true;
					this._E000.aoSampleCount = SampleCount.Medium;
					this._E000.aoDownsample = true;
					this._E000.aoBlurType = AOBlurType.Fast;
				}

				internal void _E003(float _E000)
				{
					this._E000.useAmbientObscurance = true;
					this._E000.aoSampleCount = SampleCount.High;
					this._E000.aoBlurType = AOBlurType.Fast;
				}
			}

			internal float _E000;

			internal void _E000(PrismEffects _E000)
			{
				GameSettings._E001((int)this._E000, (Action<float>)delegate
				{
					_E000.useAmbientObscurance = false;
				}, (Action<float>)delegate
				{
					_E000.useAmbientObscurance = true;
					_E000.aoSampleCount = SampleCount.Low;
					_E000.aoDownsample = true;
					_E000.aoBlurType = AOBlurType.Fast;
				}, (Action<float>)delegate
				{
					_E000.useAmbientObscurance = true;
					_E000.aoSampleCount = SampleCount.Medium;
					_E000.aoDownsample = true;
					_E000.aoBlurType = AOBlurType.Fast;
				}, (Action<float>)delegate
				{
					_E000.useAmbientObscurance = true;
					_E000.aoSampleCount = SampleCount.High;
					_E000.aoBlurType = AOBlurType.Fast;
				}, (Action<float>)null);
			}
		}

		[CompilerGenerated]
		private sealed class _E56A
		{
			internal float _E000;

			internal void _E000(Antialiasing _E000)
			{
				_E000.enabled = this._E000 > 0f;
			}
		}

		[CompilerGenerated]
		private sealed class _E56B
		{
			internal float _E000;

			internal void _E000(DepthOfField _E000)
			{
				_E000.enabled = this._E000 > 0f;
			}
		}

		[CompilerGenerated]
		private sealed class _E56C
		{
			internal float _E000;

			internal void _E000(UltimateBloom _E000)
			{
				_E000.enabled = this._E000 > 0f;
			}
		}

		[CompilerGenerated]
		private sealed class _E56D
		{
			internal float _E000;

			internal void _E000(BloomAndLensFlares _E000)
			{
				_E000.enabled = this._E000 > 0f;
			}
		}

		public _E570 Resolution;

		public int ResolutionIndex;

		public int AspectRatio;

		public int GraphicsQuality;

		public bool CustomGraphicsQuality;

		public bool MultimonitorSupport;

		public int VSync;

		public bool IsFullscreen;

		public bool LimitFramerate;

		public int TextureQuality;

		public int ShadowsQuality;

		public int LightingQuality;

		public int ObjectLodQuality;

		public int ContactSSAO;

		public int AnisotropicFiltering;

		public int OverallVisibility;

		public int ShadowVisibility;

		public int Ssao;

		public int MotionBlur;

		public int SSR;

		public int AntiAliasing;

		public int Bloom;

		public int ChromaticAberrations;

		public int Noise;

		public int Hdr;

		public int ZBlur;

		public int Ssaa;

		[_E064]
		public float StatedShadowDistance;

		[_E064]
		public string[] OverallVisibilityNotches = new string[6]
		{
			_E914._E000(60770),
			_E914._E000(60774),
			_E914._E000(60777),
			_E914._E000(60780),
			_E914._E000(60759),
			_E914._E000(60762)
		};

		[_E064]
		public string[] ShadowsVisibilityNotches = new string[23]
		{
			_E914._E000(60765),
			_E914._E000(60738),
			_E914._E000(60743),
			_E914._E000(60740),
			_E914._E000(60745),
			_E914._E000(60750),
			_E914._E000(60723),
			_E914._E000(60720),
			_E914._E000(60725),
			_E914._E000(60730),
			_E914._E000(60735),
			_E914._E000(60732),
			_E914._E000(60705),
			_E914._E000(60709),
			_E914._E000(60713),
			_E914._E000(4629),
			_E914._E000(60717),
			_E914._E000(60689),
			_E914._E000(60693),
			_E914._E000(60697),
			_E914._E000(60701),
			_E914._E000(60673),
			_E914._E000(60677)
		};

		[_E064]
		public string[] LodBiasNotches = new string[5]
		{
			_E914._E000(60681),
			_E914._E000(60687),
			_E914._E000(60915),
			_E914._E000(60913),
			_E914._E000(60917)
		};

		private static readonly float[] m__E000;

		public readonly _E6F8 LowSettings = new _E6F8(0, 0, 0, 0, 0, 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1);

		public readonly _E6F8 MediumSettings = new _E6F8(1, 1, 1, 0, 1, 5, 1, 1, 0, 0, 0, 0, 1, 0, 0, 1, 1);

		public readonly _E6F8 HighSettings = new _E6F8(2, 2, 2, 0, 3, 12, 2, 2, 0, 1, 0, 1, 1, 1, 1, 1, 1);

		public readonly _E6F8 UltraSettings = new _E6F8(2, 3, 3, 0, 5, 12, 2, 3, 0, 2, 0, 1, 1, 1, 1, 1, 1);

		[_E064]
		public readonly List<Action<int>> GraphicQualitiesUpdateActions;

		private List<Resolution> m__E001;

		[CompilerGenerated]
		private string m__E002;

		[CompilerGenerated]
		private static Func<Resolution, bool> m__E003;

		[CompilerGenerated]
		private static Action<float> m__E004;

		[CompilerGenerated]
		private static Action<float> m__E005;

		[CompilerGenerated]
		private static Action<float> m__E006;

		[CompilerGenerated]
		private static Action<float> m__E007;

		[CompilerGenerated]
		private static Action<float> m__E008;

		[CompilerGenerated]
		private static Action<float> m__E009;

		[CompilerGenerated]
		private static Action<float> m__E00A;

		[CompilerGenerated]
		private static Action<float> m__E00B;

		[CompilerGenerated]
		private static Action<float> m__E00C;

		[CompilerGenerated]
		private static Action<float> m__E00D;

		[CompilerGenerated]
		private static Action<float> m__E00E;

		[CompilerGenerated]
		private static Action<float> m__E00F;

		[CompilerGenerated]
		private static Action<float> m__E010;

		[CompilerGenerated]
		private static Action<float> m__E011;

		[CompilerGenerated]
		private static Action<float> m__E012;

		[CompilerGenerated]
		private static Action<float> m__E013;

		[CompilerGenerated]
		private static Action<float> m__E014;

		[CompilerGenerated]
		private static Action<float> m__E015;

		[CompilerGenerated]
		private static Action<float> m__E016;

		[CompilerGenerated]
		private static Action<float> m__E017;

		[CompilerGenerated]
		private static Action<float> m__E018;

		[CompilerGenerated]
		private static Action<float> m__E019;

		[CompilerGenerated]
		private static Action<float> m__E01A;

		[CompilerGenerated]
		private static Action<float> m__E01B;

		public List<Resolution> AvailableResolutions
		{
			get
			{
				if (this.m__E001 == null)
				{
					this.m__E001 = new List<Resolution>();
					foreach (Resolution item in Screen.resolutions.Where((Resolution _E000) => _E000.width > 800 && _E000.height > 600))
					{
						this.m__E001.Add(item);
					}
				}
				return this.m__E001;
			}
		}

		public string LocationId
		{
			[CompilerGenerated]
			get
			{
				return this.m__E002;
			}
			[CompilerGenerated]
			private set
			{
				this.m__E002 = value;
			}
		}

		public _E561()
		{
			GraphicQualitiesUpdateActions = new List<Action<int>>
			{
				_E00A, _E00C, _E00B, _E01A, _E012, _E013, _E014, _E017, _E011, _E010,
				_E01B, _E018, _E015, _E016, _E019, _E00E, _E00F
			};
		}

		static _E561()
		{
			_E561.m__E000 = new float[2] { 1.7777778f, 1.3333334f };
		}

		public void _E000(string _E000)
		{
			LocationId = _E000;
			if (LocationId == _E914._E000(60923))
			{
				QualitySettings.shadowDistance = 110f;
			}
		}

		private static _E000 _E001<_E000>(_E000[] _E000, int _E001)
		{
			return (_E001 < _E000.Length) ? _E000[_E001] : _E000[_E000.Length - 1];
		}

		public void _E002(bool _E000)
		{
			QualitySettings.SetQualityLevel(ShadowsQuality);
			_E00D(VSync);
			_E009(LimitFramerate ? 1 : 0);
			for (int i = 0; i < GraphicQualitiesUpdateActions.Count; i++)
			{
				GraphicQualitiesUpdateActions[i](_E004(i));
			}
			if (_E000)
			{
				_E01C(IsFullscreen);
			}
		}

		public void _E003(_E6F8 _E000)
		{
			TextureQuality = _E000.TextureQuality;
			ShadowsQuality = _E000.ShadowsQuality;
			ContactSSAO = _E000.TerrainQuality;
			ObjectLodQuality = _E000.ObjectLodQuality;
			OverallVisibility = _E000.OverallVisibility;
			ShadowVisibility = _E000.ShadowVisibility;
			Ssao = _E000.Ssao;
			MotionBlur = _E000.MotionBlur;
			SSR = _E000.SSR;
			AnisotropicFiltering = _E000.AnisotropicFiltering;
			AntiAliasing = _E000.AntiAliasing;
			Bloom = _E000.Bloom;
			Ssaa = _E000.Ssaa;
			ZBlur = _E000.ZBlur;
			Hdr = _E000.Hdr;
			ChromaticAberrations = _E000.ChromaticAberrations;
			Noise = _E000.Noise;
		}

		public int _E004(int _E000)
		{
			return _E000 switch
			{
				0 => TextureQuality, 
				1 => ShadowsQuality, 
				2 => ContactSSAO, 
				3 => ObjectLodQuality, 
				4 => OverallVisibility, 
				5 => ShadowVisibility, 
				6 => Ssao, 
				7 => MotionBlur, 
				8 => SSR, 
				9 => AnisotropicFiltering, 
				10 => AntiAliasing, 
				11 => Bloom, 
				12 => Ssaa, 
				13 => ZBlur, 
				14 => Hdr, 
				15 => ChromaticAberrations, 
				16 => Noise, 
				_ => 0, 
			};
		}

		public void _E005(int _E000)
		{
			if (GraphicsQuality != _E000)
			{
				GraphicsQuality = _E000;
				GameSettings._E001(_E000, (Action<float>)delegate
				{
					_E003(LowSettings);
				}, (Action<float>)delegate
				{
					_E003(MediumSettings);
				}, (Action<float>)delegate
				{
					_E003(HighSettings);
				}, (Action<float>)delegate
				{
					_E003(UltraSettings);
				}, (Action<float>)null);
				CustomGraphicsQuality = false;
			}
		}

		public void _E006(int _E000)
		{
			Resolution resolution = ((AvailableResolutions.Count <= _E000) ? AvailableResolutions[AvailableResolutions.Count - 1] : AvailableResolutions[_E000]);
			Resolution.Width = resolution.width;
			Resolution.Height = resolution.height;
			Resolution.RefreshRate = resolution.refreshRate;
			ResolutionIndex = _E000;
			_E01C(IsFullscreen);
		}

		public void _E007(int _E000)
		{
			_E002<Camera>(delegate(float num)
			{
				_E6C3.Camera.aspect = _E561.m__E000[(int)num];
			}, _E000, ECamerBasedValue.AspectRatio);
			AspectRatio = _E000;
		}

		public void _E008(bool _E000)
		{
			_E01C(_E000);
			IsFullscreen = _E000;
		}

		public void _E009(int _E000)
		{
			Application.targetFrameRate = ((_E000 <= 0) ? (-1) : 60);
			LimitFramerate = _E000 > 0;
		}

		public void _E00A(int _E000)
		{
			GameSettings._E001(_E000, (Action<float>)delegate
			{
				QualitySettings.masterTextureLimit = 2;
			}, (Action<float>)delegate
			{
				QualitySettings.masterTextureLimit = 1;
			}, (Action<float>)delegate
			{
				QualitySettings.masterTextureLimit = 0;
			}, (Action<float>)delegate
			{
				QualitySettings.masterTextureLimit = 0;
			}, (Action<float>)null);
			TextureQuality = _E000;
		}

		public void _E00B(int _E000)
		{
			_E002<AmbientOcclusion>(delegate(float num)
			{
				GameSettings._E004(_E6C3.Camera.gameObject, (Action<AmbientOcclusion>)delegate(AmbientOcclusion ambientOcclusion)
				{
					GameSettings._E001((int)num, (Action<float>)delegate
					{
						ambientOcclusion.enabled = false;
					}, (Action<float>)delegate
					{
						ambientOcclusion.enabled = true;
						ambientOcclusion.settings.sampleCount = AmbientOcclusion.SampleCount.Low;
						ambientOcclusion.settings.downsampling = true;
					}, (Action<float>)delegate
					{
						ambientOcclusion.enabled = true;
						ambientOcclusion.settings.sampleCount = AmbientOcclusion.SampleCount.Medium;
					}, (Action<float>)delegate
					{
						ambientOcclusion.enabled = true;
						ambientOcclusion.settings.sampleCount = AmbientOcclusion.SampleCount.High;
					}, (Action<float>)null);
				});
			}, _E000, ECamerBasedValue.ContactSSAO);
			ContactSSAO = _E000;
		}

		public void _E00C(int _E000)
		{
			ShadowsQuality = _E000;
		}

		public void _E00D(int _E000)
		{
			QualitySettings.vSyncCount = _E000;
			VSync = _E000;
		}

		public void _E00E(int _E000)
		{
			_E002<ChromaticAberration>(delegate(float num)
			{
				GameSettings._E004(_E6C3.Camera.gameObject, (Action<ChromaticAberration>)delegate(ChromaticAberration chromaticAberration)
				{
					chromaticAberration.enabled = num > 0f;
				});
			}, _E000, ECamerBasedValue.ChromaticAberration);
			ChromaticAberrations = _E000;
		}

		public void _E00F(int _E000)
		{
			_E002<PrismEffects>(delegate(float num)
			{
				GameSettings._E004(_E6C3.Camera.gameObject, (Action<PrismEffects>)delegate(PrismEffects prismEffects)
				{
					prismEffects.useNoise = num > 0f;
				});
			}, _E000, ECamerBasedValue.Noise);
			Noise = _E000;
		}

		public void _E010(int _E000)
		{
			GameSettings._E001(_E000, (Action<float>)delegate
			{
				QualitySettings.anisotropicFiltering = UnityEngine.AnisotropicFiltering.Disable;
			}, (Action<float>)delegate
			{
				QualitySettings.anisotropicFiltering = UnityEngine.AnisotropicFiltering.Enable;
			}, (Action<float>)delegate
			{
				QualitySettings.anisotropicFiltering = UnityEngine.AnisotropicFiltering.ForceEnable;
			}, (Action<float>)delegate
			{
				QualitySettings.anisotropicFiltering = UnityEngine.AnisotropicFiltering.ForceEnable;
			}, (Action<float>)null);
			AnisotropicFiltering = _E000;
		}

		public void _E011(int _E000)
		{
			_E002<CandelaSSRR>(delegate(float num)
			{
				GameSettings._E004(_E6C3.Camera.gameObject, (Action<CandelaSSRR>)delegate(CandelaSSRR candelaSSRR)
				{
					GameSettings._E001((int)num, (Action<float>)delegate
					{
						candelaSSRR.enabled = false;
					}, (Action<float>)delegate
					{
						candelaSSRR.enabled = true;
						candelaSSRR.qualityIndex = 1;
					}, (Action<float>)delegate
					{
						candelaSSRR.enabled = true;
						candelaSSRR.qualityIndex = 1;
					}, (Action<float>)delegate
					{
						candelaSSRR.enabled = true;
						candelaSSRR.qualityIndex = 2;
					}, (Action<float>)delegate
					{
						candelaSSRR.enabled = true;
						candelaSSRR.qualityIndex = 3;
					});
				});
			}, _E000, ECamerBasedValue.SSRR);
			SSR = _E000;
		}

		public void _E012(int _E000)
		{
			_E002<Camera>(delegate(float num)
			{
				_E6C3.Camera.farClipPlane = int.Parse(_E001(OverallVisibilityNotches, (int)num));
			}, _E000, ECamerBasedValue.OverallVisibility);
			OverallVisibility = _E000;
		}

		public void _E013(int _E000)
		{
			int num = int.Parse(_E001(ShadowsVisibilityNotches, _E000));
			StatedShadowDistance = num;
			QualitySettings.shadowDistance = num;
			ShadowVisibility = _E000;
			this._E000(LocationId);
		}

		public void _E014(int _E000)
		{
			_E002<PrismEffects>(delegate(float num)
			{
				GameSettings._E004(_E6C3.Camera.gameObject, (Action<PrismEffects>)delegate(PrismEffects prismEffects)
				{
					GameSettings._E001((int)num, (Action<float>)delegate
					{
						prismEffects.useAmbientObscurance = false;
					}, (Action<float>)delegate
					{
						prismEffects.useAmbientObscurance = true;
						prismEffects.aoSampleCount = SampleCount.Low;
						prismEffects.aoDownsample = true;
						prismEffects.aoBlurType = AOBlurType.Fast;
					}, (Action<float>)delegate
					{
						prismEffects.useAmbientObscurance = true;
						prismEffects.aoSampleCount = SampleCount.Medium;
						prismEffects.aoDownsample = true;
						prismEffects.aoBlurType = AOBlurType.Fast;
					}, (Action<float>)delegate
					{
						prismEffects.useAmbientObscurance = true;
						prismEffects.aoSampleCount = SampleCount.High;
						prismEffects.aoBlurType = AOBlurType.Fast;
					}, (Action<float>)null);
				});
			}, _E000, ECamerBasedValue.SSAO);
			Ssao = _E000;
		}

		public void _E015(int _E000)
		{
			_E002<Antialiasing>(delegate(float num)
			{
				GameSettings._E004(_E6C3.Camera.gameObject, (Action<Antialiasing>)delegate(Antialiasing antialiasing)
				{
					antialiasing.enabled = num > 0f;
				});
			}, _E000, ECamerBasedValue.SSAA);
			Ssaa = _E000;
		}

		public void _E016(int _E000)
		{
			_E002<DepthOfField>(delegate(float num)
			{
				GameSettings._E004(_E6C3.Camera.gameObject, (Action<DepthOfField>)delegate(DepthOfField depthOfField)
				{
					depthOfField.enabled = num > 0f;
				});
			}, _E000, ECamerBasedValue.ZBlur);
			ZBlur = _E000;
		}

		public void _E017(int _E000)
		{
			_E002<MotionBlur>(delegate
			{
			}, _E000, ECamerBasedValue.MotionBlur);
			MotionBlur = _E000;
		}

		public void _E018(int _E000)
		{
			_E002<UltimateBloom>(delegate(float num)
			{
				GameSettings._E004(_E6C3.Camera.gameObject, (Action<UltimateBloom>)delegate(UltimateBloom ultimateBloom)
				{
					ultimateBloom.enabled = num > 0f;
				});
			}, _E000, ECamerBasedValue.UltimateBloom);
			_E002<BloomAndLensFlares>(delegate(float num)
			{
				GameSettings._E004(_E6C3.Camera.gameObject, (Action<BloomAndLensFlares>)delegate(BloomAndLensFlares bloomAndLensFlares)
				{
					bloomAndLensFlares.enabled = num > 0f;
				});
			}, _E000, ECamerBasedValue.BloomAndLensFlares);
			Bloom = _E000;
		}

		public void _E019(int _E000)
		{
			_E002<Camera>(delegate(float num)
			{
				_E6C3.Camera.hdr = num > 0f;
			}, _E000, ECamerBasedValue.HDR);
			Hdr = _E000;
		}

		public void _E01A(int _E000)
		{
			QualitySettings.lodBias = float.Parse(_E001(LodBiasNotches, _E000));
			ObjectLodQuality = _E000;
		}

		public void _E01B(int _E000)
		{
			GameSettings._E001(_E000, (Action<float>)delegate
			{
				QualitySettings.antiAliasing = 0;
			}, (Action<float>)delegate
			{
				QualitySettings.antiAliasing = 2;
			}, (Action<float>)delegate
			{
				QualitySettings.antiAliasing = 4;
			}, (Action<float>)delegate
			{
				QualitySettings.antiAliasing = 8;
			}, (Action<float>)null);
			AntiAliasing = _E000;
		}

		public void _E01C(bool _E000)
		{
			Debug.Log(_E914._E000(60898) + Resolution.Width + _E914._E000(60895) + Resolution.Height);
			Screen.SetResolution(Resolution.Width, Resolution.Height, _E000);
		}

		public _E561 _E01D()
		{
			_E561 obj = new _E561();
			obj.Resolution = Resolution._E000();
			obj.ResolutionIndex = ResolutionIndex;
			obj.AspectRatio = AspectRatio;
			obj.GraphicsQuality = GraphicsQuality;
			obj.CustomGraphicsQuality = CustomGraphicsQuality;
			obj.MultimonitorSupport = MultimonitorSupport;
			obj.VSync = VSync;
			obj.IsFullscreen = IsFullscreen;
			obj.TextureQuality = TextureQuality;
			obj.ShadowsQuality = ShadowsQuality;
			obj.LightingQuality = LightingQuality;
			obj.ObjectLodQuality = ObjectLodQuality;
			obj.ContactSSAO = ContactSSAO;
			obj.AnisotropicFiltering = AnisotropicFiltering;
			obj.OverallVisibility = OverallVisibility;
			obj.ShadowVisibility = ShadowVisibility;
			obj.Ssao = Ssao;
			obj.MotionBlur = MotionBlur;
			obj.SSR = SSR;
			obj.AntiAliasing = AntiAliasing;
			obj.Bloom = Bloom;
			obj.ChromaticAberrations = ChromaticAberrations;
			obj.Noise = Noise;
			obj.Hdr = Hdr;
			obj.ZBlur = ZBlur;
			obj.Ssaa = Ssaa;
			obj.LimitFramerate = LimitFramerate;
			return obj;
		}

		[CompilerGenerated]
		private static bool _E01E(Resolution _E000)
		{
			return _E000.width > 800 && _E000.height > 600;
		}

		[CompilerGenerated]
		private void _E01F(float _E000)
		{
			_E003(LowSettings);
		}

		[CompilerGenerated]
		private void _E020(float _E000)
		{
			_E003(MediumSettings);
		}

		[CompilerGenerated]
		private void _E021(float _E000)
		{
			_E003(HighSettings);
		}

		[CompilerGenerated]
		private void _E022(float _E000)
		{
			_E003(UltraSettings);
		}

		[CompilerGenerated]
		private static void _E023(float _E000)
		{
			_E6C3.Camera.aspect = _E561.m__E000[(int)_E000];
		}

		[CompilerGenerated]
		private static void _E024(float _E000)
		{
			QualitySettings.masterTextureLimit = 2;
		}

		[CompilerGenerated]
		private static void _E025(float _E000)
		{
			QualitySettings.masterTextureLimit = 1;
		}

		[CompilerGenerated]
		private static void _E026(float _E000)
		{
			QualitySettings.masterTextureLimit = 0;
		}

		[CompilerGenerated]
		private static void _E027(float _E000)
		{
			QualitySettings.masterTextureLimit = 0;
		}

		[CompilerGenerated]
		private static void _E028(float _E000)
		{
			GameSettings._E004(_E6C3.Camera.gameObject, (Action<AmbientOcclusion>)delegate(AmbientOcclusion ambientOcclusion)
			{
				GameSettings._E001((int)_E000, (Action<float>)delegate
				{
					ambientOcclusion.enabled = false;
				}, (Action<float>)delegate
				{
					ambientOcclusion.enabled = true;
					ambientOcclusion.settings.sampleCount = AmbientOcclusion.SampleCount.Low;
					ambientOcclusion.settings.downsampling = true;
				}, (Action<float>)delegate
				{
					ambientOcclusion.enabled = true;
					ambientOcclusion.settings.sampleCount = AmbientOcclusion.SampleCount.Medium;
				}, (Action<float>)delegate
				{
					ambientOcclusion.enabled = true;
					ambientOcclusion.settings.sampleCount = AmbientOcclusion.SampleCount.High;
				}, (Action<float>)null);
			});
		}

		[CompilerGenerated]
		private static void _E029(float _E000)
		{
			GameSettings._E004(_E6C3.Camera.gameObject, (Action<ChromaticAberration>)delegate(ChromaticAberration chromaticAberration)
			{
				chromaticAberration.enabled = _E000 > 0f;
			});
		}

		[CompilerGenerated]
		private static void _E02A(float _E000)
		{
			GameSettings._E004(_E6C3.Camera.gameObject, (Action<PrismEffects>)delegate(PrismEffects prismEffects)
			{
				prismEffects.useNoise = _E000 > 0f;
			});
		}

		[CompilerGenerated]
		private static void _E02B(float _E000)
		{
			QualitySettings.anisotropicFiltering = UnityEngine.AnisotropicFiltering.Disable;
		}

		[CompilerGenerated]
		private static void _E02C(float _E000)
		{
			QualitySettings.anisotropicFiltering = UnityEngine.AnisotropicFiltering.Enable;
		}

		[CompilerGenerated]
		private static void _E02D(float _E000)
		{
			QualitySettings.anisotropicFiltering = UnityEngine.AnisotropicFiltering.ForceEnable;
		}

		[CompilerGenerated]
		private static void _E02E(float _E000)
		{
			QualitySettings.anisotropicFiltering = UnityEngine.AnisotropicFiltering.ForceEnable;
		}

		[CompilerGenerated]
		private static void _E02F(float _E000)
		{
			GameSettings._E004(_E6C3.Camera.gameObject, (Action<CandelaSSRR>)delegate(CandelaSSRR candelaSSRR)
			{
				GameSettings._E001((int)_E000, (Action<float>)delegate
				{
					candelaSSRR.enabled = false;
				}, (Action<float>)delegate
				{
					candelaSSRR.enabled = true;
					candelaSSRR.qualityIndex = 1;
				}, (Action<float>)delegate
				{
					candelaSSRR.enabled = true;
					candelaSSRR.qualityIndex = 1;
				}, (Action<float>)delegate
				{
					candelaSSRR.enabled = true;
					candelaSSRR.qualityIndex = 2;
				}, (Action<float>)delegate
				{
					candelaSSRR.enabled = true;
					candelaSSRR.qualityIndex = 3;
				});
			});
		}

		[CompilerGenerated]
		private void _E030(float _E000)
		{
			_E6C3.Camera.farClipPlane = int.Parse(_E001(OverallVisibilityNotches, (int)_E000));
		}

		[CompilerGenerated]
		private static void _E031(float _E000)
		{
			GameSettings._E004(_E6C3.Camera.gameObject, (Action<PrismEffects>)delegate(PrismEffects prismEffects)
			{
				GameSettings._E001((int)_E000, (Action<float>)delegate
				{
					prismEffects.useAmbientObscurance = false;
				}, (Action<float>)delegate
				{
					prismEffects.useAmbientObscurance = true;
					prismEffects.aoSampleCount = SampleCount.Low;
					prismEffects.aoDownsample = true;
					prismEffects.aoBlurType = AOBlurType.Fast;
				}, (Action<float>)delegate
				{
					prismEffects.useAmbientObscurance = true;
					prismEffects.aoSampleCount = SampleCount.Medium;
					prismEffects.aoDownsample = true;
					prismEffects.aoBlurType = AOBlurType.Fast;
				}, (Action<float>)delegate
				{
					prismEffects.useAmbientObscurance = true;
					prismEffects.aoSampleCount = SampleCount.High;
					prismEffects.aoBlurType = AOBlurType.Fast;
				}, (Action<float>)null);
			});
		}

		[CompilerGenerated]
		private static void _E032(float _E000)
		{
			GameSettings._E004(_E6C3.Camera.gameObject, (Action<Antialiasing>)delegate(Antialiasing antialiasing)
			{
				antialiasing.enabled = _E000 > 0f;
			});
		}

		[CompilerGenerated]
		private static void _E033(float _E000)
		{
			GameSettings._E004(_E6C3.Camera.gameObject, (Action<DepthOfField>)delegate(DepthOfField depthOfField)
			{
				depthOfField.enabled = _E000 > 0f;
			});
		}

		[CompilerGenerated]
		private static void _E034(float _E000)
		{
		}

		[CompilerGenerated]
		private static void _E035(float _E000)
		{
			GameSettings._E004(_E6C3.Camera.gameObject, (Action<UltimateBloom>)delegate(UltimateBloom ultimateBloom)
			{
				ultimateBloom.enabled = _E000 > 0f;
			});
		}

		[CompilerGenerated]
		private static void _E036(float _E000)
		{
			GameSettings._E004(_E6C3.Camera.gameObject, (Action<BloomAndLensFlares>)delegate(BloomAndLensFlares bloomAndLensFlares)
			{
				bloomAndLensFlares.enabled = _E000 > 0f;
			});
		}

		[CompilerGenerated]
		private static void _E037(float _E000)
		{
			_E6C3.Camera.hdr = _E000 > 0f;
		}

		[CompilerGenerated]
		private static void _E038(float _E000)
		{
			QualitySettings.antiAliasing = 0;
		}

		[CompilerGenerated]
		private static void _E039(float _E000)
		{
			QualitySettings.antiAliasing = 2;
		}

		[CompilerGenerated]
		private static void _E03A(float _E000)
		{
			QualitySettings.antiAliasing = 4;
		}

		[CompilerGenerated]
		private static void _E03B(float _E000)
		{
			QualitySettings.antiAliasing = 8;
		}
	}

	public class _E56E
	{
		[CompilerGenerated]
		private sealed class _E56F
		{
			internal int _E000;

			internal void _E000(float _E000)
			{
				_E6C3._E002(this._E000);
			}
		}

		public List<KeyGroup> keyBindings;

		public List<AxisGroup> axisBindings;

		public bool StatedInvertedXAxisValue;

		public bool StatedInvertedYAxisValue;

		public bool StatedHoldToWalk;

		public bool StatedHoldToSprint;

		public bool StatedHoldToLean;

		public bool StatedHoldToAim;

		public bool StatedHoldToCrouch;

		[_E064]
		public float StatedMouseSensitivityValue;

		[_E064]
		public float StatedMouseSensitivityAimingValue;

		public bool InvertedXAxis;

		public bool InvertedYAxis;

		public bool HoldToWalk;

		public bool HoldToSprint;

		public bool HoldToLean;

		public bool HoldToAim;

		public bool HoldToCrouch;

		public float MouseSensitivity;

		public float MouseAimingSensitivity;

		[_E064]
		public List<Action<float>> ControlQualitiesUpdateActions;

		public float StatedFieldOfView;

		public float StatedHeadbobbing;

		public ELocale Culture;

		public bool Subtitles;

		public bool TutorialHints;

		public bool AlwaysShowInterfaceElements;

		public bool DontAllowToAddMe;

		public int AimingDeadzone;

		public int Fov;

		public int Headbobbing;

		public bool Blood;

		public bool BadLanguage;

		private List<string> m__E000;

		[_E064]
		public string[] HeadbobbingNotches = new string[9]
		{
			_E914._E000(60866),
			_E914._E000(60870),
			_E914._E000(60874),
			_E914._E000(60878),
			_E914._E000(60850),
			_E914._E000(60854),
			_E914._E000(60858),
			_E914._E000(60862),
			_E914._E000(60834)
		};

		[_E064]
		public List<Action<int>> GameQualitiesUpdateActions;

		public string CharacterVoiceLanguage;

		public int OverallVolume;

		public int EffectsVolume;

		public int InterfaceVolume;

		public int MusicVolume;

		public int VoiceVolume;

		public int MicrophoneSensitivity;

		public bool MuteOtherPlayers;

		[_E064]
		public string[] SoundSettingsNotches = new string[11]
		{
			_E914._E000(26719),
			_E914._E000(60838),
			_E914._E000(60843),
			_E914._E000(60840),
			_E914._E000(60765),
			_E914._E000(60743),
			_E914._E000(60745),
			_E914._E000(60723),
			_E914._E000(60725),
			_E914._E000(60735),
			_E914._E000(60705)
		};

		private static readonly int[] m__E001;

		private static AudioMixer m__E002;

		[_E064]
		public List<Action<int>> SoundValuesUpdateActions;

		[CompilerGenerated]
		private static Func<KeyGroup, bool> m__E003;

		[CompilerGenerated]
		private static Func<KeyGroup, KeyGroup> m__E004;

		[CompilerGenerated]
		private static Func<AxisGroup, AxisGroup> m__E005;

		public Dictionary<EBoundItem, string> GetBoundItemNames
		{
			get
			{
				Dictionary<EBoundItem, string> dictionary = new Dictionary<EBoundItem, string>();
				dictionary.Add(EBoundItem.ItemV, this._E000);
				dictionary.Add(EBoundItem.Item1, _E914._E000(26713));
				dictionary.Add(EBoundItem.Item2, _E914._E000(60681));
				dictionary.Add(EBoundItem.Item3, _E914._E000(60915));
				dictionary.Add(EBoundItem.Item4, _E914._E000(60917));
				dictionary.Add(EBoundItem.Item5, _E914._E000(4631));
				dictionary.Add(EBoundItem.Item6, _E914._E000(60845));
				dictionary.Add(EBoundItem.Item7, _E914._E000(60819));
				dictionary.Add(EBoundItem.Item8, _E914._E000(60817));
				dictionary.Add(EBoundItem.Item9, _E914._E000(60823));
				dictionary.Add(EBoundItem.Item10, _E914._E000(26719));
				return dictionary;
			}
		}

		private string _E000
		{
			get
			{
				using (IEnumerator<KeyGroup> enumerator = keyBindings.Where((KeyGroup _E000) => _E000.keyName == EGameKey.Knife).GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						KeyGroup current = enumerator.Current;
						return current.variants[0].keyCode.ToString();
					}
				}
				return _E914._E000(60821);
			}
		}

		public int XInvert => (!StatedInvertedXAxisValue) ? 1 : (-1);

		public int YInvert => (!StatedInvertedYAxisValue) ? 1 : (-1);

		[_E064]
		public string[] FieldOfViewNotches
		{
			get
			{
				if (this.m__E000 == null)
				{
					this.m__E000 = new List<string>();
					for (int i = 50; i < 76; i++)
					{
						this.m__E000.Add(i.ToString());
					}
				}
				return this.m__E000.ToArray();
			}
		}

		public static AudioMixer MasterMixer => _E56E.m__E002 ?? (_E56E.m__E002 = Resources.Load<AudioMixer>(_E914._E000(60827)));

		public _E56E()
		{
			GameQualitiesUpdateActions = new List<Action<int>> { _E00C, _E00D, _E00E, _E00F, _E010, _E011, _E012, _E013, _E014, _E015 };
			ControlQualitiesUpdateActions = new List<Action<float>> { _E001, _E002, _E003, _E004, _E005, _E006, _E007, _E008, _E009 };
			SoundValuesUpdateActions = new List<Action<int>> { _E018, _E019, _E01D, _E01A, _E01B, _E01C };
		}

		static _E56E()
		{
			_E56E.m__E001 = new int[11]
			{
				-80, -40, -30, -25, -20, -17, -11, -8, -5, -2,
				0
			};
		}

		public void _E000()
		{
			for (int i = 0; i < ControlQualitiesUpdateActions.Count; i++)
			{
				ControlQualitiesUpdateActions[i](_E00A(i));
			}
			InputManager._E003(keyBindings, axisBindings);
		}

		public void _E001(float _E000)
		{
			InvertedXAxis = _E000 > 0f;
			StatedInvertedXAxisValue = InvertedXAxis;
		}

		public void _E002(float _E000)
		{
			StatedInvertedYAxisValue = _E000 > 0f;
			InvertedYAxis = _E000 > 0f;
		}

		public void _E003(float _E000)
		{
			StatedHoldToWalk = _E000 > 0f;
			HoldToWalk = _E000 > 0f;
		}

		public void _E004(float _E000)
		{
			StatedHoldToSprint = _E000 > 0f;
			HoldToSprint = _E000 > 0f;
		}

		public void _E005(float _E000)
		{
			StatedHoldToLean = _E000 > 0f;
			HoldToLean = _E000 > 0f;
		}

		public void _E006(float _E000)
		{
			StatedHoldToAim = _E000 > 0f;
			HoldToAim = _E000 > 0f;
		}

		public void _E007(float _E000)
		{
			StatedHoldToCrouch = _E000 > 0f;
			HoldToCrouch = _E000 > 0f;
		}

		public void _E008(float _E000)
		{
			StatedMouseSensitivityValue = _E000;
			MouseSensitivity = _E000;
		}

		public void _E009(float _E000)
		{
			StatedMouseSensitivityAimingValue = _E000;
			MouseAimingSensitivity = _E000;
		}

		public float _E00A(int _E000)
		{
			return _E000 switch
			{
				0 => InvertedXAxis ? 1 : 0, 
				1 => InvertedYAxis ? 1 : 0, 
				2 => HoldToWalk ? 1 : 0, 
				3 => HoldToSprint ? 1 : 0, 
				4 => 1f, 
				5 => HoldToAim ? 1 : 0, 
				6 => 0f, 
				7 => MouseSensitivity, 
				8 => MouseAimingSensitivity, 
				_ => 0f, 
			};
		}

		public void _E00B()
		{
			for (int i = 0; i < GameQualitiesUpdateActions.Count; i++)
			{
				GameQualitiesUpdateActions[i](_E016(i));
			}
		}

		public void _E00C(int _E000)
		{
			Subtitles = GameSettings._E005((float)_E000, (float?)null, (float?)null) > 0f;
		}

		public void _E00D(int _E000)
		{
			TutorialHints = GameSettings._E005((float)_E000, (float?)null, (float?)null) > 0f;
		}

		public void _E00E(int _E000)
		{
			AlwaysShowInterfaceElements = GameSettings._E005((float)_E000, (float?)null, (float?)null) > 0f;
		}

		public void _E00F(int _E000)
		{
			DontAllowToAddMe = GameSettings._E005((float)_E000, (float?)null, (float?)null) > 0f;
		}

		public void _E010(int _E000)
		{
			Blood = GameSettings._E005((float)_E000, (float?)null, (float?)null) > 0f;
		}

		public void _E011(int _E000)
		{
			BadLanguage = GameSettings._E005((float)_E000, (float?)null, (float?)null) > 0f;
		}

		public void _E012(int _E000)
		{
			switch (_E000)
			{
			case 0:
				Culture = ELocale.En;
				break;
			case 1:
				Culture = ELocale.Ru;
				break;
			}
			_E794._E001._E000 = Culture;
		}

		public void _E013(int _E000)
		{
			AimingDeadzone = (int)GameSettings._E005((float)_E000, (float?)null, (float?)null);
		}

		public void _E014(int _E000)
		{
			int num = int.Parse(FieldOfViewNotches[_E000]);
			StatedFieldOfView = num;
			Fov = _E000;
			_E002<Camera>(delegate
			{
				_E6C3._E002(num);
			}, num, ECamerBasedValue.FoV);
		}

		public void _E015(int _E000)
		{
			Mathf.Clamp(_E000, 0, HeadbobbingNotches.Length);
			StatedHeadbobbing = float.Parse(HeadbobbingNotches[_E000]);
			Headbobbing = _E000;
		}

		public int _E016(int _E000)
		{
			return _E000 switch
			{
				0 => Subtitles ? 1 : 0, 
				1 => TutorialHints ? 1 : 0, 
				2 => AlwaysShowInterfaceElements ? 1 : 0, 
				3 => DontAllowToAddMe ? 1 : 0, 
				4 => Blood ? 1 : 0, 
				5 => BadLanguage ? 1 : 0, 
				6 => (int)Culture, 
				7 => AimingDeadzone, 
				8 => Fov, 
				9 => Headbobbing, 
				_ => 0, 
			};
		}

		public void _E017()
		{
			for (int i = 0; i < SoundValuesUpdateActions.Count; i++)
			{
				SoundValuesUpdateActions[i](_E01F(i));
			}
		}

		public void _E018(int _E000)
		{
			_E01E(_E914._E000(60809), out OverallVolume, _E000);
		}

		public void _E019(int _E000)
		{
			_E01E(_E914._E000(57972), out EffectsVolume, _E000);
		}

		public void _E01A(int _E000)
		{
			_E01E(_E914._E000(57958), out MusicVolume, _E000);
		}

		public void _E01B(int _E000)
		{
			_E01E(_E914._E000(57938), out VoiceVolume, _E000);
		}

		public void _E01C(int _E000)
		{
			MicrophoneSensitivity = _E000;
		}

		public void _E01D(int _E000)
		{
			_E01E(_E914._E000(57950), out InterfaceVolume, _E000);
		}

		private static void _E01E(string _E000, out int _E001, int _E002)
		{
			if (!string.IsNullOrEmpty(_E000))
			{
				int num = _E56E.m__E001[_E002];
				MasterMixer.SetFloat(_E000, num);
			}
			_E001 = _E002;
		}

		public int _E01F(int _E000)
		{
			return _E000 switch
			{
				0 => OverallVolume, 
				1 => EffectsVolume, 
				2 => InterfaceVolume, 
				3 => MusicVolume, 
				4 => VoiceVolume, 
				5 => MicrophoneSensitivity, 
				_ => 0, 
			};
		}

		public _E56E _E020()
		{
			_E56E obj = new _E56E();
			obj.keyBindings = keyBindings.Select((KeyGroup _E000) => _E000._E000()).ToList();
			obj.axisBindings = axisBindings.Select((AxisGroup _E000) => _E000._E000()).ToList();
			obj.InvertedXAxis = InvertedXAxis;
			obj.InvertedYAxis = InvertedYAxis;
			obj.HoldToWalk = HoldToWalk;
			obj.HoldToSprint = HoldToSprint;
			obj.HoldToLean = HoldToLean;
			obj.HoldToAim = HoldToAim;
			obj.HoldToCrouch = HoldToCrouch;
			obj.MouseSensitivity = MouseSensitivity;
			obj.MouseAimingSensitivity = MouseAimingSensitivity;
			obj.Culture = Culture;
			obj.Subtitles = Subtitles;
			obj.TutorialHints = TutorialHints;
			obj.AlwaysShowInterfaceElements = AlwaysShowInterfaceElements;
			obj.DontAllowToAddMe = DontAllowToAddMe;
			obj.AimingDeadzone = AimingDeadzone;
			obj.Fov = Fov;
			obj.Headbobbing = Headbobbing;
			obj.Blood = Blood;
			obj.BadLanguage = BadLanguage;
			obj.CharacterVoiceLanguage = CharacterVoiceLanguage;
			obj.OverallVolume = OverallVolume;
			obj.EffectsVolume = EffectsVolume;
			obj.InterfaceVolume = InterfaceVolume;
			obj.MusicVolume = MusicVolume;
			obj.VoiceVolume = VoiceVolume;
			obj.MicrophoneSensitivity = MicrophoneSensitivity;
			obj.MuteOtherPlayers = MuteOtherPlayers;
			return obj;
		}

		[CompilerGenerated]
		private static bool _E021(KeyGroup _E000)
		{
			return _E000.keyName == EGameKey.Knife;
		}

		[CompilerGenerated]
		private static KeyGroup _E022(KeyGroup _E000)
		{
			return _E000._E000();
		}

		[CompilerGenerated]
		private static AxisGroup _E023(AxisGroup _E000)
		{
			return _E000._E000();
		}
	}

	[Serializable]
	public class InputSource
	{
		private static readonly KeyCode[] ValidKeyCodes = (KeyCode[])Enum.GetValues(typeof(KeyCode));

		private static readonly string[] ValidAxes = new string[21]
		{
			_E914._E000(57925),
			_E914._E000(57909),
			_E914._E000(57893),
			_E914._E000(57877),
			_E914._E000(57861),
			_E914._E000(58101),
			_E914._E000(58085),
			_E914._E000(58069),
			_E914._E000(58053),
			_E914._E000(58037),
			_E914._E000(58020),
			_E914._E000(58011),
			_E914._E000(57994),
			_E914._E000(58233),
			_E914._E000(58216),
			_E914._E000(58207),
			_E914._E000(58190),
			_E914._E000(58173),
			_E914._E000(58156),
			_E914._E000(58115),
			_E914._E000(58354)
		};

		public bool isAxis;

		public KeyCode keyCode;

		public string axisName;

		public bool positiveAxis;

		public float deadZone;

		public float sensitivity = 1f;

		public override string ToString()
		{
			if (isAxis)
			{
				return axisName + ((!positiveAxis) ? _E914._E000(21704) : _E914._E000(11168));
			}
			return keyCode.ToString();
		}

		public InputSource _E000()
		{
			InputSource inputSource = new InputSource();
			inputSource.isAxis = isAxis;
			inputSource.keyCode = keyCode;
			inputSource.axisName = axisName;
			inputSource.positiveAxis = positiveAxis;
			inputSource.deadZone = deadZone;
			inputSource.sensitivity = sensitivity;
			return inputSource;
		}

		public static InputSource _E001()
		{
			KeyCode[] validKeyCodes = ValidKeyCodes;
			foreach (KeyCode key in validKeyCodes)
			{
				if (Input.GetKeyDown(key))
				{
					InputSource inputSource = new InputSource();
					inputSource.isAxis = false;
					inputSource.keyCode = key;
					return inputSource;
				}
			}
			string[] validAxes = ValidAxes;
			foreach (string text in validAxes)
			{
				float axisRaw = Input.GetAxisRaw(text);
				if (axisRaw == 1f || axisRaw == -1f)
				{
					InputSource inputSource = new InputSource();
					inputSource.isAxis = true;
					inputSource.axisName = text;
					inputSource.positiveAxis = axisRaw == 1f;
					return inputSource;
				}
			}
			return null;
		}
	}

	[Serializable]
	public class AxisPair
	{
		public InputSource positive;

		public InputSource negative;
	}

	[Serializable]
	public class AxisGroup
	{
		public EGameAxis axisName;

		public List<AxisPair> pairs;

		public bool isInverted;

		public float gravity;

		public bool snapToZero;

		public AxisGroup _E000()
		{
			AxisGroup axisGroup = new AxisGroup();
			axisGroup.axisName = axisName;
			axisGroup.pairs = pairs.ConvertAll((AxisPair _E000) => new AxisPair
			{
				positive = _E000.positive._E000(),
				negative = _E000.negative._E000()
			});
			axisGroup.isInverted = isInverted;
			axisGroup.gravity = gravity;
			axisGroup.snapToZero = snapToZero;
			return axisGroup;
		}

		[CompilerGenerated]
		private static AxisPair _E001(AxisPair _E000)
		{
			return new AxisPair
			{
				positive = _E000.positive._E000(),
				negative = _E000.negative._E000()
			};
		}
	}

	[Serializable]
	public class KeyGroup
	{
		public EGameKey keyName;

		public List<InputSource> variants;

		public KeyGroup _E000()
		{
			KeyGroup keyGroup = new KeyGroup();
			keyGroup.keyName = keyName;
			keyGroup.variants = variants.ConvertAll((InputSource _E000) => _E000._E000());
			return keyGroup;
		}

		[CompilerGenerated]
		private static InputSource _E001(InputSource _E000)
		{
			return _E000._E000();
		}
	}

	public enum ECamerBasedValue
	{
		AspectRatio,
		ContactSSAO,
		ChromaticAberration,
		Noise,
		SSRR,
		OverallVisibility,
		SSAO,
		SSAA,
		ZBlur,
		MotionBlur,
		UltimateBloom,
		BloomAndLensFlares,
		HDR,
		FoV
	}

	public class _E570
	{
		public int Width;

		public int Height;

		public int RefreshRate;

		public _E570 _E000()
		{
			_E570 obj = new _E570();
			obj.Width = Width;
			obj.Height = Height;
			obj.RefreshRate = RefreshRate;
			return obj;
		}
	}

	[CompilerGenerated]
	private sealed class _E571<_E000>
	{
		internal Action<float> _E000;

		internal float _E001;

		internal void _E000()
		{
			this._E000(_E001);
		}
	}

	public _E56E Shared;

	public _E561 Local;

	private static GameSettings _instance;

	private static readonly Dictionary<ECamerBasedValue, Action> _postponedActions = new Dictionary<ECamerBasedValue, Action>();

	public static GameSettings Instance => _instance ?? (_instance = new GameSettings());

	public void _E000(bool _E000 = true)
	{
		Local._E002(_E000);
		Shared._E00B();
		Shared._E017();
		Shared._E000();
	}

	private static void _E001(int _E000, Action<float> _E001, Action<float> _E002 = null, Action<float> _E003 = null, Action<float> _E004 = null, Action<float> _E005 = null)
	{
		switch (_E000)
		{
		case 0:
			_E001(_E000);
			break;
		case 1:
			_E002?.Invoke(_E000);
			break;
		case 2:
			_E003?.Invoke(_E000);
			break;
		case 3:
			_E004?.Invoke(_E000);
			break;
		case 4:
			_E005?.Invoke(_E000);
			break;
		default:
			Debug.LogError(_E914._E000(60644) + _E000);
			break;
		}
	}

	public static void _E002<_E000>(Action<float> _E000, float _E001, ECamerBasedValue _E002)
	{
		if (_E6C3.Camera == null || _E6C3.Camera.GetComponent<_E000>() == null)
		{
			_postponedActions[_E002] = delegate
			{
				_E000(_E001);
			};
		}
		else
		{
			_E000(_E001);
		}
	}

	public static void _E003()
	{
		Instance._E000(_E000: false);
		foreach (KeyValuePair<ECamerBasedValue, Action> postponedAction in _postponedActions)
		{
			postponedAction.Value();
		}
	}

	private static void _E004<_E000>(GameObject _E000, Action<_E000> _E001)
	{
		if (_E000 != null)
		{
			if (_E000.GetComponent<_E000>() != null)
			{
				_E001(_E000.GetComponent<_E000>());
				return;
			}
			Debug.LogError(string.Concat(_E914._E000(60583), typeof(_E000), _E914._E000(60568), _E000.name, _E914._E000(60555)));
		}
		else
		{
			Debug.LogError(_E914._E000(60553));
		}
	}

	private static float _E005(float _E000, float? _E001 = null, float? _E002 = null)
	{
		float min = ((!_E001.HasValue) ? 0f : _E001.Value);
		float max = ((!_E002.HasValue) ? float.PositiveInfinity : _E002.Value);
		return Mathf.Clamp(_E000, min, max);
	}
}
