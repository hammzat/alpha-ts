using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Assets.Scripts.UGUI.Utilities;
using UnityEngine;

namespace EFT.UGUI.Settings;

public class GraphicsSettingsTab : UIElement
{
	[CompilerGenerated]
	private sealed class _E7F7
	{
		internal Action _E000;

		internal Action _E001;

		internal GraphicsSettingsTab _E002;

		internal void _E000()
		{
			this._E000();
			_E002._messageWindow._E003();
		}

		internal void _E001()
		{
			this._E001();
			_E002._messageWindow._E003();
		}
	}

	[CompilerGenerated]
	private sealed class _E7F8
	{
		internal float _E000;

		internal GraphicsSettingsTab _E001;

		internal void _E000()
		{
			this._E001.m__E001.Local._E00D((int)this._E000);
			this._E001.m__E001.Local._E009(0);
			this._E001._limitFramerate._E2D1(0f);
		}

		internal void _E001()
		{
			this._E001._vSync._E2D1(0f);
		}
	}

	[CompilerGenerated]
	private sealed class _E7F9
	{
		internal int _E000;

		internal GraphicsSettingsTab _E001;

		internal void _E000()
		{
			_E001.m__E001.Local._E006(this._E000);
			_E001._resolutionBox._E2D1(this._E000, _E001: false);
			MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen.Close();
		}
	}

	[SerializeField]
	private DropDownBox _resolutionBox;

	[SerializeField]
	private UpdatableToggle _multimonitorSupport;

	[SerializeField]
	private DropDownBox _aspectRatio;

	[SerializeField]
	private UpdatableToggle _vSync;

	[SerializeField]
	private UpdatableToggle _fullscreen;

	[SerializeField]
	private UpdatableToggle _limitFramerate;

	[SerializeField]
	private SelectSlider _graphicsQuality;

	[SerializeField]
	private DropDownBox _textureQuality;

	[SerializeField]
	private DropDownBox _shadowsQuality;

	[SerializeField]
	private DropDownBox _contactSsao;

	[SerializeField]
	private SelectSlider _objectLodQuality;

	[SerializeField]
	private SelectSlider _overallVisibility;

	[SerializeField]
	private SelectSlider _shadowVisibility;

	[SerializeField]
	private DropDownBox _ssao;

	[SerializeField]
	private DropDownBox _motionBlur;

	[SerializeField]
	private DropDownBox _screenSpaceReflections;

	[SerializeField]
	private DropDownBox _anisotropicFiltering;

	[SerializeField]
	private DropDownBox _antiAliasing;

	[SerializeField]
	private UpdatableToggle _bloom;

	[SerializeField]
	private UpdatableToggle _ssaa;

	[SerializeField]
	private UpdatableToggle _zBlur;

	[SerializeField]
	private UpdatableToggle _hdr;

	[SerializeField]
	private UpdatableToggle _chromaticAberrations;

	[SerializeField]
	private UpdatableToggle _noise;

	[SerializeField]
	private MessageWindow _messageWindow;

	private new List<_E827> m__E000;

	private new GameSettings m__E001;

	[CompilerGenerated]
	private static Func<Resolution, string> m__E002;

	[CompilerGenerated]
	private static Action m__E003;

	private void Awake()
	{
		_vSync._E2D2(delegate(float _E000)
		{
			if (_limitFramerate._E2D3() <= 0f)
			{
				this.m__E001.Local._E00D((int)_E000);
			}
			else if (_E000 > 0f)
			{
				_E003(_E914._E000(47062)._E000(), string.Format(_E914._E000(88689)._E000(), _E914._E000(88652)._E000(), _E914._E000(88630)._E000()), 0f, delegate
				{
					this.m__E001.Local._E00D((int)_E000);
					this.m__E001.Local._E009(0);
					_limitFramerate._E2D1(0f);
				}, delegate
				{
					_vSync._E2D1(0f);
				});
			}
		});
		_limitFramerate._E2D2(delegate(float _E000)
		{
			if (_vSync._E2D3() <= 0f)
			{
				this.m__E001.Local._E009((int)_E000);
			}
			else if (_E000 > 0f)
			{
				_E003(_E914._E000(47062)._E000(), string.Format(_E914._E000(88689)._E000(), _E914._E000(88630)._E000(), _E914._E000(88652)._E000()), 0f, delegate
				{
					this.m__E001.Local._E009(1);
					this.m__E001.Local._E00D(0);
					_vSync._E2D1(0f);
				}, delegate
				{
					_limitFramerate._E2D1(0f);
				});
			}
		});
		_fullscreen._E2D2(delegate(float _E000)
		{
			this.m__E001.Local._E008(_E000 > 0f);
		});
		_multimonitorSupport._E2D2(delegate(float _E000)
		{
			this.m__E001.Local.MultimonitorSupport = _E000 > 0f;
		});
		_resolutionBox._E2D2(delegate(float _E000)
		{
			int resolutionIndex = this.m__E001.Local.ResolutionIndex;
			this.m__E001.Local._E006((int)_E000);
			_E003(_E914._E000(88609)._E000(), _E914._E000(88598)._E000() + _E914._E000(7270) + this.m__E001.Local.Resolution.Width + _E914._E000(14487) + this.m__E001.Local.Resolution.Height + _E914._E000(7275), 15f, delegate
			{
			}, delegate
			{
				this.m__E001.Local._E006(resolutionIndex);
				_resolutionBox._E2D1(resolutionIndex, _E001: false);
				MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen.Close();
			});
		});
	}

	public void _E000(GameSettings _E000)
	{
		this.m__E001 = _E000;
		_graphicsQuality._E001(new string[4]
		{
			_E914._E000(83421)._E000(),
			_E914._E000(83393)._E000(),
			_E914._E000(83402)._E000(),
			_E914._E000(83405)._E000()
		});
		_graphicsQuality._E2D1(this.m__E001.Local.GraphicsQuality);
		_graphicsQuality._E2D2(delegate(float num)
		{
			this.m__E001.Local._E005((int)num);
			_E002(_E000: false);
		});
		_vSync.isOn = this.m__E001.Local.VSync > 0;
		_multimonitorSupport.isOn = this.m__E001.Local.MultimonitorSupport;
		_fullscreen.isOn = this.m__E001.Local.IsFullscreen;
		_limitFramerate.isOn = this.m__E001.Local.LimitFramerate;
		_resolutionBox._E002(this.m__E001.Local.AvailableResolutions.Select((Resolution resolution) => string.Empty + resolution.width + _E914._E000(14487) + resolution.height + _E914._E000(7270) + _E004(resolution.width, resolution.height) + _E914._E000(7275)).ToArray());
		_resolutionBox._E2D1(this.m__E001.Local.ResolutionIndex, _E001: false);
		_aspectRatio._E002(new string[2]
		{
			_E914._E000(83383)._E000(),
			_E914._E000(83363)._E000()
		});
		_aspectRatio._E2D1(this.m__E001.Local.AspectRatio);
		_aspectRatio._E2D2(delegate(float num)
		{
			this.m__E001.Local._E007((int)num);
		});
		_textureQuality._E002(new string[3]
		{
			_E914._E000(83421)._E000(),
			_E914._E000(83393)._E000(),
			_E914._E000(83402)._E000()
		});
		_shadowsQuality._E002(new string[4]
		{
			_E914._E000(83421)._E000(),
			_E914._E000(83393)._E000(),
			_E914._E000(83402)._E000(),
			_E914._E000(83405)._E000()
		});
		_contactSsao._E002(new string[4]
		{
			_E914._E000(83372)._E000(),
			_E914._E000(83421)._E000(),
			_E914._E000(83393)._E000(),
			_E914._E000(83402)._E000()
		});
		_objectLodQuality._E001(this.m__E001.Local.LodBiasNotches);
		_overallVisibility._E001(this.m__E001.Local.OverallVisibilityNotches);
		_shadowVisibility._E001(this.m__E001.Local.ShadowsVisibilityNotches);
		_ssao._E002(new string[4]
		{
			_E914._E000(83372)._E000(),
			_E914._E000(83421)._E000(),
			_E914._E000(83393)._E000(),
			_E914._E000(83402)._E000()
		});
		_motionBlur._E002(new string[4]
		{
			_E914._E000(83372)._E000(),
			_E914._E000(83421)._E000(),
			_E914._E000(83393)._E000(),
			_E914._E000(83402)._E000()
		});
		_screenSpaceReflections._E002(new string[5]
		{
			_E914._E000(83372)._E000(),
			_E914._E000(83421)._E000(),
			_E914._E000(83393)._E000(),
			_E914._E000(83402)._E000(),
			_E914._E000(83405)._E000()
		});
		_anisotropicFiltering._E002(new string[3]
		{
			_E914._E000(83372)._E000(),
			_E914._E000(83344)._E000(),
			_E914._E000(83356)._E000()
		});
		_antiAliasing._E002(new string[4]
		{
			_E914._E000(83372)._E000(),
			_E914._E000(83329),
			_E914._E000(83334),
			_E914._E000(83339)
		});
		if (this.m__E000 == null)
		{
			this.m__E000 = new List<_E827>
			{
				_textureQuality, _shadowsQuality, _contactSsao, _objectLodQuality, _overallVisibility, _shadowVisibility, _ssao, _motionBlur, _screenSpaceReflections, _anisotropicFiltering,
				_antiAliasing, _bloom, _ssaa, _zBlur, _hdr, _chromaticAberrations, _noise
			};
		}
		foreach (_E827 item in this.m__E000)
		{
			item._E2D2(delegate
			{
				_E001();
			});
		}
		_textureQuality._E2D2(delegate(float num)
		{
			this.m__E001.Local.TextureQuality = (int)num;
		});
		_shadowsQuality._E2D2(delegate(float num)
		{
			this.m__E001.Local.ShadowsQuality = (int)num;
		});
		_contactSsao._E2D2(delegate(float num)
		{
			this.m__E001.Local.ContactSSAO = (int)num;
		});
		_objectLodQuality._E2D2(delegate(float num)
		{
			this.m__E001.Local.ObjectLodQuality = (int)num;
		});
		_overallVisibility._E2D2(delegate(float num)
		{
			this.m__E001.Local.OverallVisibility = (int)num;
		});
		_shadowVisibility._E2D2(delegate(float num)
		{
			this.m__E001.Local.ShadowVisibility = (int)num;
		});
		_ssao._E2D2(delegate(float num)
		{
			this.m__E001.Local.Ssao = (int)num;
		});
		_motionBlur._E2D2(delegate(float num)
		{
			this.m__E001.Local.MotionBlur = (int)num;
		});
		_screenSpaceReflections._E2D2(delegate(float num)
		{
			this.m__E001.Local.SSR = (int)num;
		});
		_anisotropicFiltering._E2D2(delegate(float num)
		{
			this.m__E001.Local.AnisotropicFiltering = (int)num;
		});
		_antiAliasing._E2D2(delegate(float num)
		{
			this.m__E001.Local.AntiAliasing = (int)num;
		});
		_bloom._E2D2(delegate(float num)
		{
			this.m__E001.Local.Bloom = (int)num;
		});
		_ssaa._E2D2(delegate(float num)
		{
			this.m__E001.Local.Ssaa = (int)num;
		});
		_zBlur._E2D2(delegate(float num)
		{
			this.m__E001.Local.ZBlur = (int)num;
		});
		_hdr._E2D2(delegate(float num)
		{
			this.m__E001.Local.Hdr = (int)num;
		});
		_chromaticAberrations._E2D2(delegate(float num)
		{
			this.m__E001.Local.ChromaticAberrations = (int)num;
		});
		_noise._E2D2(delegate(float num)
		{
			this.m__E001.Local.Noise = (int)num;
		});
		_E002(_E000: false);
		if (this.m__E001.Local.CustomGraphicsQuality)
		{
			_graphicsQuality._E002(_E914._E000(83336)._E000());
		}
	}

	private new void _E001()
	{
		this.m__E001.Local.CustomGraphicsQuality = true;
		_graphicsQuality._E002(_E914._E000(83336)._E000());
	}

	private void _E002(bool _E000)
	{
		if (this.m__E000 != null && this.m__E000.Count > 0 && this.m__E000.Count == this.m__E001.Local.GraphicQualitiesUpdateActions.Count)
		{
			for (int i = 0; i < this.m__E000.Count; i++)
			{
				this.m__E000[i]._E2D1(this.m__E001.Local._E004(i), _E000);
			}
		}
	}

	private void _E003(string _E000, string _E001, float _E002, Action _E003, Action _E004)
	{
		_messageWindow._E000(new Vector2((float)Screen.width * 0.5f, (float)Screen.height * 0.5f), _E000, _E001, delegate
		{
			_E003();
			_messageWindow._E003();
		}, delegate
		{
			_E004();
			_messageWindow._E003();
		}, _E002);
	}

	private static string _E004(int _E000, int _E001)
	{
		int num = _E005(_E000, _E001);
		return _E000 / num + _E914._E000(25475) + _E001 / num;
	}

	private static int _E005(int _E000, int _E001)
	{
		while (_E001 != 0)
		{
			int num = _E000;
			_E000 = _E001;
			_E001 = num % _E001;
		}
		return _E000;
	}

	public override void Close()
	{
		base.Close();
		if (_messageWindow != null && _messageWindow.isActiveAndEnabled)
		{
			_messageWindow._E003();
		}
	}

	[CompilerGenerated]
	private void _E006(float _E000)
	{
		if (_limitFramerate._E2D3() <= 0f)
		{
			this.m__E001.Local._E00D((int)_E000);
		}
		else if (_E000 > 0f)
		{
			_E003(_E914._E000(47062)._E000(), string.Format(_E914._E000(88689)._E000(), _E914._E000(88652)._E000(), _E914._E000(88630)._E000()), 0f, delegate
			{
				this.m__E001.Local._E00D((int)_E000);
				this.m__E001.Local._E009(0);
				_limitFramerate._E2D1(0f);
			}, delegate
			{
				_vSync._E2D1(0f);
			});
		}
	}

	[CompilerGenerated]
	private void _E007(float _E000)
	{
		if (_vSync._E2D3() <= 0f)
		{
			this.m__E001.Local._E009((int)_E000);
		}
		else if (_E000 > 0f)
		{
			_E003(_E914._E000(47062)._E000(), string.Format(_E914._E000(88689)._E000(), _E914._E000(88630)._E000(), _E914._E000(88652)._E000()), 0f, delegate
			{
				this.m__E001.Local._E009(1);
				this.m__E001.Local._E00D(0);
				_vSync._E2D1(0f);
			}, delegate
			{
				_limitFramerate._E2D1(0f);
			});
		}
	}

	[CompilerGenerated]
	private void _E008(float _E000)
	{
		this.m__E001.Local._E008(_E000 > 0f);
	}

	[CompilerGenerated]
	private void _E009(float _E000)
	{
		this.m__E001.Local.MultimonitorSupport = _E000 > 0f;
	}

	[CompilerGenerated]
	private void _E00A(float _E000)
	{
		int resolutionIndex = this.m__E001.Local.ResolutionIndex;
		this.m__E001.Local._E006((int)_E000);
		_E003(_E914._E000(88609)._E000(), _E914._E000(88598)._E000() + _E914._E000(7270) + this.m__E001.Local.Resolution.Width + _E914._E000(14487) + this.m__E001.Local.Resolution.Height + _E914._E000(7275), 15f, delegate
		{
		}, delegate
		{
			this.m__E001.Local._E006(resolutionIndex);
			_resolutionBox._E2D1(resolutionIndex, _E001: false);
			MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen.Close();
		});
	}

	[CompilerGenerated]
	private void _E00B(float _E000)
	{
		this.m__E001.Local._E005((int)_E000);
		_E002(_E000: false);
	}

	[CompilerGenerated]
	private static string _E00C(Resolution _E000)
	{
		return string.Empty + _E000.width + _E914._E000(14487) + _E000.height + _E914._E000(7270) + _E004(_E000.width, _E000.height) + _E914._E000(7275);
	}

	[CompilerGenerated]
	private void _E00D(float _E000)
	{
		this.m__E001.Local._E007((int)_E000);
	}

	[CompilerGenerated]
	private void _E00E(float _E000)
	{
		_E001();
	}

	[CompilerGenerated]
	private void _E00F(float _E000)
	{
		this.m__E001.Local.TextureQuality = (int)_E000;
	}

	[CompilerGenerated]
	private void _E010(float _E000)
	{
		this.m__E001.Local.ShadowsQuality = (int)_E000;
	}

	[CompilerGenerated]
	private void _E011(float _E000)
	{
		this.m__E001.Local.ContactSSAO = (int)_E000;
	}

	[CompilerGenerated]
	private void _E012(float _E000)
	{
		this.m__E001.Local.ObjectLodQuality = (int)_E000;
	}

	[CompilerGenerated]
	private void _E013(float _E000)
	{
		this.m__E001.Local.OverallVisibility = (int)_E000;
	}

	[CompilerGenerated]
	private void _E014(float _E000)
	{
		this.m__E001.Local.ShadowVisibility = (int)_E000;
	}

	[CompilerGenerated]
	private void _E015(float _E000)
	{
		this.m__E001.Local.Ssao = (int)_E000;
	}

	[CompilerGenerated]
	private void _E016(float _E000)
	{
		this.m__E001.Local.MotionBlur = (int)_E000;
	}

	[CompilerGenerated]
	private void _E017(float _E000)
	{
		this.m__E001.Local.SSR = (int)_E000;
	}

	[CompilerGenerated]
	private void _E018(float _E000)
	{
		this.m__E001.Local.AnisotropicFiltering = (int)_E000;
	}

	[CompilerGenerated]
	private void _E019(float _E000)
	{
		this.m__E001.Local.AntiAliasing = (int)_E000;
	}

	[CompilerGenerated]
	private void _E01A(float _E000)
	{
		this.m__E001.Local.Bloom = (int)_E000;
	}

	[CompilerGenerated]
	private void _E01B(float _E000)
	{
		this.m__E001.Local.Ssaa = (int)_E000;
	}

	[CompilerGenerated]
	private void _E01C(float _E000)
	{
		this.m__E001.Local.ZBlur = (int)_E000;
	}

	[CompilerGenerated]
	private void _E01D(float _E000)
	{
		this.m__E001.Local.Hdr = (int)_E000;
	}

	[CompilerGenerated]
	private void _E01E(float _E000)
	{
		this.m__E001.Local.ChromaticAberrations = (int)_E000;
	}

	[CompilerGenerated]
	private void _E01F(float _E000)
	{
		this.m__E001.Local.Noise = (int)_E000;
	}

	[CompilerGenerated]
	private void _E020()
	{
		this.m__E001.Local._E009(1);
		this.m__E001.Local._E00D(0);
		_vSync._E2D1(0f);
	}

	[CompilerGenerated]
	private void _E021()
	{
		_limitFramerate._E2D1(0f);
	}

	[CompilerGenerated]
	private static void _E022()
	{
	}
}
