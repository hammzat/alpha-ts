using System.Collections.Generic;
using System.Linq;
using EFT;
using UnityEngine;
using UnityEngine.Rendering;

public abstract class Dress : MonoBehaviour
{
	public EDecalTextureType DecalTextureType;

	protected PlayerBody PlayerBody;

	public void _E000(PlayerBody _E000, Transform _E001, Transform _E002)
	{
		PlayerBody = _E000;
		OnSkin(_E001, _E002);
	}

	protected abstract void OnSkin(Transform playerTransform, Transform meshTransform);

	public abstract void _E1AE();

	public _E457 _E001()
	{
		return new _E457
		{
			DecalType = DecalTextureType,
			Renderers = _E1AF().ToArray()
		};
	}

	public abstract IEnumerable<Renderer> _E1AF();

	public virtual void _E1B0(EPointOfView _E000)
	{
		foreach (Renderer item in _E1AF())
		{
			item.shadowCastingMode = ((_E000 != EPointOfView.FirstPerson) ? ShadowCastingMode.On : ShadowCastingMode.ShadowsOnly);
		}
	}

	public virtual void _E1AD()
	{
	}
}
