using System;
using System.Reflection;
using UnityEngine;

namespace RuntimeInspector;

public class Debugger : MonoBehaviour
{
	public Color BackGroundColor;

	public Color TextColor;

	public Color TypeTextColor;

	public Color SelectedTextColor;

	public Color SelectedBackGroundColor;

	public Texture2D ClassTex;

	public Texture2D FieldTex;

	public Texture2D MethodTex;

	private Rect m__E000;

	private Rect m__E001;

	private Rect m__E002;

	private static Vector2 m__E003;

	public static Texture2D classTex;

	public static Texture2D fieldTex;

	public static Texture2D methodTex;

	public static GUIStyle normal;

	public static GUIStyle selected;

	public static GUIStyle ClassTypeStyle;

	public static GUIStyle ClassTypeStyle2;

	public static GUIStyle ClassTypeStyleSelected;

	public static GUIStyle ColorField;

	private static GUIStyle m__E004;

	private static bool m__E005;

	public static _E8C6 Info;

	public static _E8BC Explorer;

	private static bool m__E006;

	private static Component[] _E007;

	private void Awake()
	{
		Debugger.m__E005 = false;
		_E002();
		Info = new _E8C6();
		this.m__E000 = new Rect(Screen.width - 600, 0f, 600f, Screen.height);
		float num = this.m__E000.width - 300f;
		this.m__E002 = new Rect(num, 24f, 300f, this.m__E000.height);
		this.m__E001 = new Rect(0f, 17f, num, this.m__E000.height);
	}

	private object _E000(string _E000)
	{
		_E000 = _E000.Trim();
		if (_E000 == string.Empty)
		{
			return null;
		}
		string[] array = _E000.Split('.');
		if (array.Length <= 0)
		{
			return null;
		}
		Debug.Log(_E000);
		Type[] types = typeof(WeatherController).Assembly.GetTypes();
		for (int i = 0; i < types.Length; i++)
		{
			Type type = types[i];
			if (!type.IsClass || type.Name != array[0])
			{
				continue;
			}
			object obj = null;
			for (int j = 1; j < array.Length; j++)
			{
				if (obj is Component && array[j].Substring(0, _E914._E000(95670).Length) == _E914._E000(95670))
				{
					string type2 = array[j].Substring(_E914._E000(95649).Length, array[j].Length - _E914._E000(95635).Length);
					obj = ((Component)obj).GetComponent(type2);
					if (obj != null)
					{
						type = obj.GetType();
						continue;
					}
					Debug.Log(array[j] + _E914._E000(95618));
				}
				FieldInfo field = type.GetField(array[j]);
				if (field != null)
				{
					type = field.FieldType;
					obj = field.GetValue(obj);
					continue;
				}
				PropertyInfo property = type.GetProperty(array[j]);
				if (property != null)
				{
					type = property.PropertyType;
					obj = property.GetValue(obj, null);
					continue;
				}
				return null;
			}
			return obj;
		}
		return null;
	}

	private void _E001()
	{
		Debugger.m__E006 = true;
	}

	private void _E002()
	{
		classTex = ClassTex;
		fieldTex = FieldTex;
		methodTex = MethodTex;
		normal = new GUIStyle();
		normal.stretchWidth = false;
		normal.normal.textColor = TextColor;
		ClassTypeStyle = new GUIStyle();
		ClassTypeStyle.normal.textColor = TypeTextColor;
		ClassTypeStyle2 = new GUIStyle(ClassTypeStyle);
		ClassTypeStyle2.stretchWidth = false;
		selected = new GUIStyle(normal);
		selected.normal.textColor = SelectedTextColor;
		selected.normal.background = _E006(SelectedBackGroundColor, 4, 4);
		ClassTypeStyleSelected = new GUIStyle(selected);
		ClassTypeStyleSelected.stretchWidth = true;
		Debugger.m__E004 = new GUIStyle();
		Debugger.m__E004.normal.background = _E006(BackGroundColor, 4, 4);
		ColorField = new GUIStyle();
		ColorField.normal.background = _E006(Color.white, 4, 4);
	}

	private void OnValidate()
	{
		_E002();
	}

	public static bool _E003()
	{
		if (!Debugger.m__E005)
		{
			return false;
		}
		return GUILayoutUtility.GetLastRect().Contains(Event.current.mousePosition);
	}

	private void Update()
	{
		if (!Debugger.m__E006)
		{
			return;
		}
		Camera camera = _E6C3.Camera;
		if (!(camera == null) && Input.GetKey(KeyCode.F5))
		{
			Ray ray = camera.ScreenPointToRay(Input.mousePosition);
			if (Physics.Raycast(ray, out var hitInfo))
			{
				_E007 = hitInfo.collider.gameObject.GetComponents<Component>();
			}
		}
	}

	private void OnGUI()
	{
		if (_E6C3.Camera != null && _E007 != null && _E007.Length > 0)
		{
			Camera camera = _E6C3.Camera;
			Vector2 vector = camera.WorldToScreenPoint(_E007[0].transform.position);
			vector.x = Mathf.Clamp(vector.x, 0f, Screen.width - 200);
			vector.y = Mathf.Clamp(vector.y, 0f, Screen.height - 200);
			GUILayout.BeginArea(new Rect(vector.x, vector.y, 800f, 2000f));
			GUILayout.Label(_E007[0].gameObject.name);
			Component[] array = _E007;
			foreach (Component component in array)
			{
				if (!(component == null) && GUILayout.Button(component.GetType().Name))
				{
					_E004(component);
					_E007 = null;
					Debugger.m__E006 = false;
				}
			}
			GUILayout.EndArea();
		}
		if (Explorer == null)
		{
			return;
		}
		GUI.Box(this.m__E000, string.Empty, Debugger.m__E004);
		GUILayout.BeginArea(this.m__E000);
		Debugger.m__E005 = Event.current.type == EventType.MouseDown;
		Debugger.m__E003 = GUILayout.BeginScrollView(Debugger.m__E003, GUILayout.ExpandWidth(expand: false));
		if (Explorer != null)
		{
			GUILayout.BeginHorizontal();
			Explorer._E002();
			GUILayout.FlexibleSpace();
			if (GUILayout.Button(_E914._E000(95628), GUILayout.ExpandWidth(expand: false), GUILayout.Width(24f), GUILayout.Height(16f)))
			{
				_E005();
			}
			GUILayout.EndHorizontal();
			GUI.BeginClip(this.m__E001);
			GUILayout.BeginArea(this.m__E001);
			if (Explorer != null)
			{
				Explorer._E001();
			}
			GUILayout.EndArea();
			GUI.EndClip();
		}
		GUILayout.EndScrollView();
		GUILayout.BeginArea(this.m__E002);
		if (Info != null)
		{
			Info._E000();
		}
		GUILayout.EndArea();
		GUILayout.EndArea();
	}

	public static void _E004(object _E000)
	{
		if (_E000 == null)
		{
			Debug.Log(_E914._E000(68210));
		}
		else
		{
			Explorer = new _E8BC(_E000);
		}
	}

	public static void _E005()
	{
		Explorer = null;
		Debugger.m__E006 = false;
		_E007 = null;
	}

	private static Texture2D _E006(Color _E000, int _E001, int _E002)
	{
		Texture2D texture2D = new Texture2D(_E001, _E002);
		int num = _E001 * _E002;
		Color[] array = new Color[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = _E000;
		}
		texture2D.SetPixels(array);
		texture2D.Apply();
		return texture2D;
	}
}
