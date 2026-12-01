using System;
using UnityEngine;

namespace EFT;

[Serializable]
public class CoverPoint : MonoBehaviour
{
	public bool Visible;

	public bool ShowGizmo;

	public Vector3 WallPoint = Vector3.zero;

	public bool SidePoint;

	public Vector3 Investigation;

	private Color _color = Color.green;

	[SerializeField]
	private Texture2D _texture;

	public Texture2D Texture
	{
		get
		{
			return _texture;
		}
		set
		{
			_texture = value;
		}
	}

	public CoverpointHolder Saver => new CoverpointHolder(base.transform, base.transform.GetChild(0).position);

	public void _E000(Color? _E000 = null)
	{
		_color = ((!_E000.HasValue) ? Color.red : Color.Lerp(_E000.Value, _color, 0.5f));
	}

	public void _E001()
	{
		_color = Color.green;
	}

	public bool _E002()
	{
		return _color == Color.red;
	}

	private void OnDrawGizmos()
	{
		if (ShowGizmo)
		{
			Gizmos.color = new Color(_color.r - 0.1f, _color.g - 0.1f, _color.b - 0.1f);
			Gizmos.DrawWireSphere(base.transform.position, 0.1f);
		}
	}
}
