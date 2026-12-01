using System;
using System.IO;
using UnityEngine;

[ExecuteInEditMode]
public class EditorScreenshoter : MonoBehaviour
{
	public const string ScreenshotsDirectory = "/EFT_Screenshots/";

	public Camera _camera;

	public Vector2 _textureDimensions = new Vector2(4096f, 4096f);

	public Texture2D _screenshot;

	private RenderTexture m__E000;

	private RenderTexture _E001;

	public void _E000()
	{
		string text = Application.dataPath.Substring(0, Application.dataPath.Length - 7);
		if (!Directory.Exists(text + _E914._E000(95534)))
		{
			Directory.CreateDirectory(text + _E914._E000(95534));
		}
		_screenshot = new Texture2D((int)_textureDimensions.x, (int)_textureDimensions.y);
		_E001 = _camera.targetTexture;
		this.m__E000 = RenderTexture.GetTemporary((int)_textureDimensions.x, (int)_textureDimensions.y, 24, RenderTextureFormat.ARGB32);
		_camera.targetTexture = this.m__E000;
		_camera.Render();
		RenderTexture temporary = RenderTexture.GetTemporary((int)_textureDimensions.x, (int)_textureDimensions.y, 24, RenderTextureFormat.ARGB32);
		_E868._E005(this.m__E000, new Color(0f, 0f, 0f, 1f), new Color(1f, 1f, 1f, 0f), temporary);
		RenderTexture.active = temporary;
		_screenshot.ReadPixels(new Rect(0f, 0f, (int)_textureDimensions.x, (int)_textureDimensions.y), 0, 0);
		_screenshot.Apply();
		_camera.targetTexture = _E001;
		RenderTexture.active = null;
		byte[] bytes = _screenshot.EncodeToPNG();
		string text2 = text + _E914._E000(95516) + DateTime.Now.ToString(_E914._E000(95740)) + _E914._E000(47354);
		File.WriteAllBytes(text2, bytes);
		Debug.Log(_E914._E000(95703) + text2);
		RenderTexture.ReleaseTemporary(this.m__E000);
		RenderTexture.ReleaseTemporary(temporary);
	}
}
