using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class PocketMapTile : MonoBehaviour
{
	[SerializeField]
	private RawImage _image;

	private string m__E000;

	private List<int> m__E001;

	private List<float> m__E002 = new List<float>();

	private int m__E003 = -1;

	private Rect m__E004;

	public void _E000(string _E000, List<int> _E001, Vector2 _E002)
	{
		this.m__E000 = _E000;
		this.m__E001 = _E001;
		foreach (int item in this.m__E001)
		{
			this.m__E002.Add(1f / (float)item);
		}
		this.m__E002.Add(0f);
		this.m__E002.Sort();
		(base.transform as RectTransform).sizeDelta = _E002;
		this.m__E004 = new Rect(0f, 0f, Screen.width, Screen.height);
	}

	private void _E001()
	{
		if (!(_image.texture != null))
		{
			string path = this.m__E000.Replace(_E914._E000(86635), this.m__E003.ToString());
			Texture texture = Resources.Load<Texture>(path);
			_image.texture = texture;
			(base.transform as RectTransform).sizeDelta = new Vector2(_image.texture.width * this.m__E003, _image.texture.height * this.m__E003);
		}
	}

	public void _E002()
	{
		if (!(_image.texture == null))
		{
			Texture texture = _image.texture;
			_image.texture = null;
			Resources.UnloadAsset(texture);
		}
	}

	private int _E003()
	{
		for (int i = 0; i < this.m__E001.Count; i++)
		{
			if (this.m__E002[i] < base.transform.lossyScale.x && base.transform.lossyScale.x <= this.m__E002[i + 1])
			{
				return this.m__E001[i];
			}
		}
		return this.m__E001[this.m__E001.Count - 1];
	}

	public void _E004()
	{
		int num = _E003();
		if (num != this.m__E003)
		{
			this.m__E003 = num;
			_E002();
		}
		Vector3[] array = new Vector3[4];
		(base.transform as RectTransform).GetWorldCorners(array);
		Vector3 vector = RectTransformUtility.WorldToScreenPoint(null, array[0]);
		Vector3 vector2 = RectTransformUtility.WorldToScreenPoint(null, array[2]);
		Rect other = new Rect(vector.x, vector.y, vector2.x - vector.x, vector2.y - vector.y);
		if (this.m__E004.Overlaps(other))
		{
			_E001();
		}
		else
		{
			_E002();
		}
	}

	public RawImage _E005()
	{
		return _image;
	}

	public int _E006()
	{
		return this.m__E003;
	}
}
