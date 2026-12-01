using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class MovieSettingsScreen : MonoBehaviour
{
	public class _E613
	{
		public string Name;

		public Vector3 Point;
	}

	public class _E614
	{
		public bool Recording;

		public bool Walking;

		public string[] ReplayFiles;

		public string MainReplay;

		public string ProfileFile;

		public Vector3 SpawnPoint;

		public string WorkingDirectory;
	}

	private class _E615
	{
		public string Profile;

		public Vector3 SpawnPoint;
	}

	[CompilerGenerated]
	private sealed class _E616
	{
		private sealed class _E617
		{
			internal _E615 _E000;

			internal _E616 _E001;

			internal bool _E000(string _E000)
			{
				return Path.GetFileName(_E000) == this._E000.Profile;
			}
		}

		private sealed class _E618
		{
			internal _E615 _E000;

			internal _E616 _E001;

			internal bool _E000(string _E000)
			{
				return Path.GetFileName(_E000) == this._E000.Profile;
			}
		}

		internal ReplayToggle _E000;

		internal string _E001;

		internal int _E002;

		internal MovieSettingsScreen _E003;

		internal void _E000(bool _E000)
		{
			this._E003._E006();
			if (_E000)
			{
				this._E003._toggleGroup.RegisterToggle(this._E000.PlayToggle);
				this._E003._toggleGroup.RegisterToggle(this._E000.RecordToggle);
				this._E003._toggleGroup.RegisterToggle(this._E000.WalkToggle);
				this._E000.PlayToggle.gameObject.SetActive(value: true);
				this._E000.RecordToggle.gameObject.SetActive(value: true);
				this._E000.WalkToggle.gameObject.SetActive(value: true);
				this._E003.m__E001.Add(this._E001);
			}
			else
			{
				this._E003._toggleGroup.UnregisterToggle(this._E000.PlayToggle);
				this._E003._toggleGroup.UnregisterToggle(this._E000.RecordToggle);
				this._E003._toggleGroup.UnregisterToggle(this._E000.WalkToggle);
				this._E000.PlayToggle.gameObject.SetActive(value: false);
				this._E000.PlayToggle.isOn = false;
				this._E000.RecordToggle.gameObject.SetActive(value: false);
				this._E000.RecordToggle.isOn = false;
				this._E000.WalkToggle.gameObject.SetActive(value: false);
				this._E000.WalkToggle.isOn = false;
				this._E003.m__E001.Remove(this._E001);
			}
		}

		internal void _E001(bool _E000)
		{
			if (_E000)
			{
				this._E003.m__E000 = this._E001;
			}
			this._E003._E006();
		}

		internal void _E002(bool _E000)
		{
			if (_E000)
			{
				this._E003.m__E000 = this._E001;
				_E615 obj = this._E003.m__E00A[this._E002];
				int num = Array.FindIndex(this._E003.m__E003, (string path) => Path.GetFileName(path) == obj.Profile);
				if (num != -1)
				{
					this._E003.m__E002 = this._E003.m__E003[num];
					this._E003._profileDropdown._E2D1(num);
				}
			}
			this._E003._E006();
		}

		internal void _E003(bool _E000)
		{
			if (_E000)
			{
				this._E003.m__E000 = this._E001;
				_E615 obj = this._E003.m__E00A[this._E002];
				int num = Array.FindIndex(this._E003.m__E003, (string path) => Path.GetFileName(path) == obj.Profile);
				if (num != -1)
				{
					this._E003.m__E002 = this._E003.m__E003[num];
					this._E003._profileDropdown._E2D1(num);
				}
			}
			this._E003._E006();
		}
	}

	[SerializeField]
	private ReplayToggle _templateToggle;

	[SerializeField]
	private List<ReplayToggle> _toggles;

	[SerializeField]
	private Transform _buttonsContainer;

	[SerializeField]
	private InputField _pathInputField;

	[SerializeField]
	private Button _rescanFolderButton;

	[SerializeField]
	private ToggleGroup _toggleGroup;

	[SerializeField]
	private Button _startButton;

	[SerializeField]
	private DropDownBox _profileDropdown;

	[SerializeField]
	private DropDownBox _spawnPointDropdown;

	private string m__E000;

	private List<string> m__E001;

	private string m__E002;

	private string[] m__E003;

	private _E613[] m__E004;

	private _E613 m__E005;

	private bool m__E006;

	private bool m__E007;

	private Action<_E614> m__E008;

	private bool m__E009;

	private _E615[] m__E00A;

	[CompilerGenerated]
	private static Func<string, _E613> m__E00B;

	[CompilerGenerated]
	private static Func<_E613, string> m__E00C;

	[CompilerGenerated]
	private static Func<ReplayToggle, Toggle> m__E00D;

	[CompilerGenerated]
	private static Func<ReplayToggle, Toggle> m__E00E;

	private static Vector3 _E000(IList<float> _E000)
	{
		return new Vector3(_E000[0], _E000[1], _E000[2]);
	}

	private void Awake()
	{
		if (this.m__E009)
		{
			return;
		}
		_pathInputField.text = PlayerPrefs.GetString(_E914._E000(33051));
		_rescanFolderButton.onClick.AddListener(delegate
		{
			_E004(_pathInputField.text);
		});
		_startButton.onClick.AddListener(delegate
		{
			this.m__E008(new _E614
			{
				Recording = this.m__E006,
				Walking = this.m__E007,
				ReplayFiles = ((!this.m__E006 && !this.m__E007) ? this.m__E001.ToArray() : this.m__E001.Where((string _E000) => _E000 != this.m__E000).ToArray()),
				MainReplay = this.m__E000,
				SpawnPoint = ((!this.m__E006 && !this.m__E007) ? Vector3.zero : this.m__E005.Point),
				ProfileFile = this.m__E002,
				WorkingDirectory = _pathInputField.text
			});
		});
		this.m__E009 = true;
	}

	public void _E001(Action<_E614> _E000)
	{
		Awake();
		base.gameObject.SetActive(value: true);
		this.m__E008 = _E000;
		_E004(_pathInputField.text);
	}

	public void _E002()
	{
		_E005();
		base.gameObject.SetActive(value: false);
	}

	private static _E615 _E003(string _E000)
	{
		StreamReader streamReader = new StreamReader(_E000);
		_E615 obj = new _E615();
		try
		{
			obj.Profile = streamReader.ReadLine();
			obj.SpawnPoint = MovieSettingsScreen._E000(streamReader.ReadLine().Split(' ').Select(float.Parse)
				.ToArray());
		}
		catch
		{
		}
		return obj;
	}

	private void _E004(string _E000)
	{
		if (!Directory.Exists(_E000))
		{
			Debug.LogError(_E914._E000(33033) + _E000 + _E914._E000(53682));
			return;
		}
		PlayerPrefs.SetString(_E914._E000(33051), _E000);
		PlayerPrefs.Save();
		Debug.Log(_E914._E000(33270) + PlayerPrefs.GetString(_E914._E000(33051)));
		_E005();
		this.m__E001 = Directory.GetFiles(_E000, _E914._E000(33248)).ToList();
		this.m__E003 = Directory.GetFiles(_E000, _E914._E000(33235));
		this.m__E004 = (from path in Directory.GetFiles(_E000, _E914._E000(33244))
			select new _E613
			{
				Name = Path.GetFileNameWithoutExtension(path),
				Point = MovieSettingsScreen._E000(File.ReadAllText(path).Split(' ').Select(float.Parse)
					.ToArray())
			}).ToArray();
		this.m__E00A = this.m__E001.Select(_E003).ToArray();
		this.m__E002 = this.m__E003[0];
		if (this.m__E004.Length > 0)
		{
			this.m__E005 = this.m__E004[0];
		}
		for (int num = 0; num < this.m__E001.Count; num++)
		{
			int num2 = num;
			string text = this.m__E001[num];
			ReplayToggle replayToggle = UnityEngine.Object.Instantiate(_templateToggle);
			replayToggle.Label.text = Path.GetFileNameWithoutExtension(text);
			replayToggle.MainToggle.onValueChanged.AddListener(delegate(bool flag)
			{
				_E006();
				if (flag)
				{
					_toggleGroup.RegisterToggle(replayToggle.PlayToggle);
					_toggleGroup.RegisterToggle(replayToggle.RecordToggle);
					_toggleGroup.RegisterToggle(replayToggle.WalkToggle);
					replayToggle.PlayToggle.gameObject.SetActive(value: true);
					replayToggle.RecordToggle.gameObject.SetActive(value: true);
					replayToggle.WalkToggle.gameObject.SetActive(value: true);
					this.m__E001.Add(text);
				}
				else
				{
					_toggleGroup.UnregisterToggle(replayToggle.PlayToggle);
					_toggleGroup.UnregisterToggle(replayToggle.RecordToggle);
					_toggleGroup.UnregisterToggle(replayToggle.WalkToggle);
					replayToggle.PlayToggle.gameObject.SetActive(value: false);
					replayToggle.PlayToggle.isOn = false;
					replayToggle.RecordToggle.gameObject.SetActive(value: false);
					replayToggle.RecordToggle.isOn = false;
					replayToggle.WalkToggle.gameObject.SetActive(value: false);
					replayToggle.WalkToggle.isOn = false;
					this.m__E001.Remove(text);
				}
			});
			replayToggle.PlayToggle.onValueChanged.AddListener(delegate(bool flag)
			{
				if (flag)
				{
					this.m__E000 = text;
				}
				_E006();
			});
			replayToggle.RecordToggle.onValueChanged.AddListener(delegate(bool flag)
			{
				if (flag)
				{
					this.m__E000 = text;
					_E615 obj = this.m__E00A[num2];
					int num3 = Array.FindIndex(this.m__E003, (string path) => Path.GetFileName(path) == obj.Profile);
					if (num3 != -1)
					{
						this.m__E002 = this.m__E003[num3];
						_profileDropdown._E2D1(num3);
					}
				}
				_E006();
			});
			replayToggle.WalkToggle.onValueChanged.AddListener(delegate(bool flag)
			{
				if (flag)
				{
					this.m__E000 = text;
					_E615 obj = this.m__E00A[num2];
					int num3 = Array.FindIndex(this.m__E003, (string path) => Path.GetFileName(path) == obj.Profile);
					if (num3 != -1)
					{
						this.m__E002 = this.m__E003[num3];
						_profileDropdown._E2D1(num3);
					}
				}
				_E006();
			});
			replayToggle.transform.SetParent(_buttonsContainer, worldPositionStays: false);
			replayToggle.gameObject.SetActive(value: true);
			_toggles.Add(replayToggle);
		}
		_profileDropdown._E002(this.m__E003.Select(Path.GetFileNameWithoutExtension).ToArray());
		_profileDropdown._E2D1(0f);
		_profileDropdown._E2D2(delegate(float num3)
		{
			this.m__E002 = this.m__E003[(int)num3];
		});
		_spawnPointDropdown._E002(this.m__E004.Select((_E613 obj) => obj.Name + _E914._E000(24357) + obj.Point).ToArray());
		_spawnPointDropdown._E2D1(0f);
		_spawnPointDropdown._E2D2(delegate(float num3)
		{
			this.m__E005 = this.m__E004[(int)num3];
		});
		_toggleGroup.SetAllTogglesOff();
	}

	private void _E005()
	{
		foreach (ReplayToggle toggle in _toggles)
		{
			UnityEngine.Object.DestroyImmediate(toggle.gameObject);
		}
		_toggles.Clear();
	}

	private void _E006()
	{
		this.m__E006 = _E007();
		this.m__E007 = _E008();
		_profileDropdown.transform.parent.gameObject.SetActive(this.m__E006 || this.m__E007);
		_spawnPointDropdown.transform.parent.gameObject.SetActive(this.m__E006 || this.m__E007);
		_startButton.gameObject.SetActive(_toggleGroup.AnyTogglesOn());
	}

	private bool _E007()
	{
		return _toggleGroup.ActiveToggles().Any((Toggle _E000) => _toggles.Select((ReplayToggle replayToggle) => replayToggle.RecordToggle).Contains(_E000));
	}

	private bool _E008()
	{
		return _toggleGroup.ActiveToggles().Any((Toggle _E000) => _toggles.Select((ReplayToggle replayToggle) => replayToggle.WalkToggle).Contains(_E000));
	}

	[CompilerGenerated]
	private void _E009()
	{
		_E004(_pathInputField.text);
	}

	[CompilerGenerated]
	private void _E00A()
	{
		this.m__E008(new _E614
		{
			Recording = this.m__E006,
			Walking = this.m__E007,
			ReplayFiles = ((!this.m__E006 && !this.m__E007) ? this.m__E001.ToArray() : this.m__E001.Where((string _E000) => _E000 != this.m__E000).ToArray()),
			MainReplay = this.m__E000,
			SpawnPoint = ((!this.m__E006 && !this.m__E007) ? Vector3.zero : this.m__E005.Point),
			ProfileFile = this.m__E002,
			WorkingDirectory = _pathInputField.text
		});
	}

	[CompilerGenerated]
	private static _E613 _E00B(string _E000)
	{
		return new _E613
		{
			Name = Path.GetFileNameWithoutExtension(_E000),
			Point = MovieSettingsScreen._E000(File.ReadAllText(_E000).Split(' ').Select(float.Parse)
				.ToArray())
		};
	}

	[CompilerGenerated]
	private void _E00C(float _E000)
	{
		this.m__E002 = this.m__E003[(int)_E000];
	}

	[CompilerGenerated]
	private static string _E00D(_E613 _E000)
	{
		return _E000.Name + _E914._E000(24357) + _E000.Point;
	}

	[CompilerGenerated]
	private void _E00E(float _E000)
	{
		this.m__E005 = this.m__E004[(int)_E000];
	}

	[CompilerGenerated]
	private bool _E00F(Toggle _E000)
	{
		return _toggles.Select((ReplayToggle replayToggle) => replayToggle.RecordToggle).Contains(_E000);
	}

	[CompilerGenerated]
	private bool _E010(Toggle _E000)
	{
		return _toggles.Select((ReplayToggle replayToggle) => replayToggle.WalkToggle).Contains(_E000);
	}

	[CompilerGenerated]
	private bool _E011(string _E000)
	{
		return _E000 != this.m__E000;
	}

	[CompilerGenerated]
	private static Toggle _E012(ReplayToggle _E000)
	{
		return _E000.RecordToggle;
	}

	[CompilerGenerated]
	private static Toggle _E013(ReplayToggle _E000)
	{
		return _E000.WalkToggle;
	}
}
