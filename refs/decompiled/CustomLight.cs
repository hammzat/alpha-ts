using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(Renderer))]
[ExecuteInEditMode]
public class CustomLight : MonoBehaviour, _E86D
{
	private Renderer m__E000;

	private void Awake()
	{
		this.m__E000 = GetComponent<Renderer>();
		this.m__E000.enabled = false;
		LightManager.Add(this);
	}

	private Renderer _E000()
	{
		if (this.m__E000 != null)
		{
			return this.m__E000;
		}
		this.m__E000 = GetComponent<Renderer>();
		return this.m__E000;
	}

	private void OnEnable()
	{
		LightManager.Add(this);
	}

	private void OnDisable()
	{
		LightManager._E000(this);
	}

	private void OnDestroy()
	{
		OnDisable();
	}

	private void OnDrawGizmos()
	{
		Gizmos.DrawIcon(base.transform.position, (!_E5BD.True) ? _E914._E000(90257) : _E914._E000(90273), allowScaling: true);
	}

	public void _E2D7(CommandBuffer _E000, Plane[] _E001, Camera _E002)
	{
		if (GeometryUtility.TestPlanesAABB(_E001, this.m__E000.bounds))
		{
			_E000.DrawRenderer(this.m__E000, this.m__E000.sharedMaterial);
		}
	}
}
