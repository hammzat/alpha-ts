using UnityEngine;

public class UBHelper : MonoBehaviour
{
	private class _E5E2
	{
		public GUIStyle header = _E914._E000(62473);

		public GUIStyle headerArrow = _E914._E000(62717);

		private RectOffset m__E000;

		private float m__E001;

		private Vector2 m__E002;

		private TextAnchor _E003;

		private FontStyle _E004;

		private int _E005;

		internal _E5E2()
		{
			header.font = new GUIStyle(_E914._E000(62703)).font;
		}

		public void _E000()
		{
			this.m__E000 = UBHelper.m__E000.header.border;
			this.m__E001 = UBHelper.m__E000.header.fixedHeight;
			this.m__E002 = UBHelper.m__E000.header.contentOffset;
			_E003 = UBHelper.m__E000.header.alignment;
			_E004 = UBHelper.m__E000.header.fontStyle;
			_E005 = UBHelper.m__E000.header.fontSize;
		}

		public void _E001()
		{
			UBHelper.m__E000.header.border = new RectOffset(7, 7, 4, 4);
			UBHelper.m__E000.header.fixedHeight = 22f;
			UBHelper.m__E000.header.contentOffset = new Vector2(20f, -2f);
			UBHelper.m__E000.header.alignment = TextAnchor.MiddleLeft;
			UBHelper.m__E000.header.fontStyle = FontStyle.Bold;
			UBHelper.m__E000.header.fontSize = 12;
		}

		public void _E002()
		{
			UBHelper.m__E000.header.border = this.m__E000;
			UBHelper.m__E000.header.fixedHeight = this.m__E001;
			UBHelper.m__E000.header.contentOffset = this.m__E002;
			UBHelper.m__E000.header.alignment = _E003;
			UBHelper.m__E000.header.fontStyle = _E004;
			UBHelper.m__E000.header.fontSize = _E005;
		}
	}

	private static _E5E2 m__E000;

	static UBHelper()
	{
		UBHelper.m__E000 = new _E5E2();
	}

	public static bool _E000(string _E000, bool _E001)
	{
		Rect rect = GUILayoutUtility.GetRect(16f, 22f, UBHelper.m__E000.header);
		UBHelper.m__E000._E000();
		UBHelper.m__E000._E001();
		if (Event.current.type == EventType.Repaint)
		{
			UBHelper.m__E000.header.Draw(rect, _E000, _E001, _E001, _E001, _E001);
		}
		Event current = Event.current;
		if (current.type == EventType.MouseDown && rect.Contains(current.mousePosition))
		{
			_E001 = !_E001;
			current.Use();
		}
		UBHelper.m__E000._E002();
		return _E001;
	}
}
