using UnityEngine;

public class PainScreen : MonoBehaviour
{
	[Range(0f, 1f)]
	[SerializeField]
	private float _value;

	[SerializeField]
	private Material _mat;

	private void Start()
	{
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		_mat.SetFloat(_E914._E000(94042), _value);
		Graphics.Blit(source, destination, _mat);
	}
}
