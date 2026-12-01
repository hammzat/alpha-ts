using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class GUILabelDebuger : MonoBehaviour
{
	[Serializable]
	public class Debuglabel
	{
		private readonly string _labelName;

		private string _debugText;

		private StringBuilder _stringBuilder;

		[SerializeField]
		public Color Color = Color.white;

		public string Text
		{
			get
			{
				return _debugText;
			}
			set
			{
				_debugText = value;
			}
		}

		public Debuglabel(string _E000, string _E001)
		{
			_labelName = _E000;
			_debugText = _E001;
		}

		public Debuglabel(string _E000, string _E001, Color _E002)
			: this(_E000, _E001)
		{
			Color = _E002;
		}

		public void _E000()
		{
			GUI.color = Color;
			GUILayout.BeginHorizontal();
			GUILayout.Label(_labelName + _E914._E000(24357) + _debugText);
			GUILayout.EndHorizontal();
		}
	}

	private static GUILabelDebuger m__E000;

	private readonly Dictionary<string, Debuglabel> m__E001 = new Dictionary<string, Debuglabel>();

	private readonly List<Debuglabel> _E002 = new List<Debuglabel>(30);

	private static GUILabelDebuger _E000
	{
		get
		{
			if (GUILabelDebuger.m__E000 == null)
			{
				GUILabelDebuger.m__E000 = UnityEngine.Object.FindObjectOfType<GUILabelDebuger>();
				if (GUILabelDebuger.m__E000 == null)
				{
					GUILabelDebuger.m__E000 = new GameObject(typeof(GUILabelDebuger).ToString()).AddComponent<GUILabelDebuger>();
					UnityEngine.Object.DontDestroyOnLoad(GUILabelDebuger.m__E000);
				}
			}
			return GUILabelDebuger.m__E000;
		}
	}

	public static void _E000(string _E000, object _E001)
	{
	}

	public static void _E001(string _E000, object _E001, Color _E002)
	{
	}

	private void Start()
	{
		if (GUILabelDebuger.m__E000 == null)
		{
			GUILabelDebuger.m__E000 = this;
			UnityEngine.Object.DontDestroyOnLoad(this);
		}
		else if (this != GUILabelDebuger.m__E000)
		{
			UnityEngine.Object.DestroyImmediate(this);
		}
	}

	private void OnGUI()
	{
		for (int i = 0; i < _E002.Count; i++)
		{
			_E002[i]._E000();
		}
	}
}
