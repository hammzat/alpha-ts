using UnityEngine;

public class CubeMapper : MonoBehaviour
{
	[SerializeField]
	protected string _weaponShaderNameToReplace = _E914._E000(44959);

	protected ShaderDataReplacer _sdr;

	public void _E000()
	{
	}

	protected virtual void Update()
	{
		if (Input.GetKeyDown(KeyCode.Keypad4))
		{
			_E001();
		}
	}

	private void _E001()
	{
		_sdr = Object.FindObjectOfType<ShaderDataReplacer>();
		if (_sdr == null)
		{
			return;
		}
		Renderer[] componentsInChildren = base.transform.parent.GetComponentsInChildren<Renderer>(includeInactive: true);
		foreach (Renderer renderer in componentsInChildren)
		{
			if (!(renderer.name != _E914._E000(91731)))
			{
				continue;
			}
			Material[] materials = renderer.materials;
			foreach (Material material in materials)
			{
				if (material.shader.name == _sdr._shaderNameToReplaceData || material.shader.name == _E914._E000(96424))
				{
					material.SetTexture(_E914._E000(96394), _sdr._cubemap);
					material.SetColor(_E914._E000(96396), _sdr._reflectColor);
					material.SetFloat(_E914._E000(96638), _sdr._specularness);
					material.SetFloat(_E914._E000(96616), _sdr._glossness);
				}
			}
		}
	}
}
