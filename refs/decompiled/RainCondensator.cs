using System.Collections.Generic;
using UnityEngine;

public class RainCondensator : MonoBehaviour
{
	[SerializeField]
	private Renderer _renderer;

	[SerializeField]
	private int _historyLength = 64;

	private _E5BA _E000;

	private List<Material> _E001 = new List<Material>();

	private void Start()
	{
		if (base.gameObject.name.Contains(_E914._E000(96597)) || base.gameObject.name.Contains(_E914._E000(96607)))
		{
			base.enabled = false;
			return;
		}
		if (_renderer == null)
		{
			_renderer = GetComponent<Renderer>();
			if (_renderer == null)
			{
				base.enabled = false;
				return;
			}
		}
		Material[] materials = _renderer.materials;
		foreach (Material material in materials)
		{
			if (material.shader.name.Contains(_E914._E000(96581)))
			{
				_E001.Add(material);
				material.EnableKeyword(_E914._E000(96584));
				material.SetFloat(_E914._E000(96560), RippleController.WeaponRippleTexScale);
			}
		}
		if (_E001.Count == 0)
		{
			base.enabled = false;
		}
		_E000 = new _E5BA(_historyLength);
	}

	private void Update()
	{
		if (RainController.Intensity > 0f)
		{
			Vector3 vector = _E5BD.Vector3Zero;
			if (RainController.IsCameraUnderRain)
			{
				vector = -base.transform.InverseTransformDirection(RainController.FallingVectorV3);
			}
			_E000._E001(vector);
			for (int i = 0; i < _E001.Count; i++)
			{
				Material material = _E001[i];
				material.SetVector(_E914._E000(96544), vector.normalized);
				material.SetVector(_E914._E000(96557), _E000.Average.normalized);
			}
		}
	}

	private void OnDestroy()
	{
		foreach (Material item in _E001)
		{
			item.DisableKeyword(_E914._E000(96584));
		}
		_E001.Clear();
	}
}
