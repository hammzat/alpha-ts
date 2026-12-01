using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[ExecuteInEditMode]
public class LightManager : MonoBehaviour
{
	private static readonly HashSet<_E86D> m__E000;

	private readonly _E8C9 _E001 = new _E8C9(_E914._E000(90240), CameraEvent.AfterLighting);

	static LightManager()
	{
		LightManager.m__E000 = new HashSet<_E86D>();
	}

	public void OnRenderObject()
	{
		Camera current = Camera.current;
		if (!current)
		{
			return;
		}
		CommandBuffer commandBuffer = _E001.OnRenderObject();
		if (commandBuffer == null)
		{
			return;
		}
		commandBuffer.Clear();
		Plane[] array = GeometryUtility.CalculateFrustumPlanes(current);
		foreach (_E86D item in LightManager.m__E000)
		{
			item._E2D7(commandBuffer, array, current);
		}
	}

	public static void Add(_E86D renderer)
	{
		LightManager.m__E000.Add(renderer);
	}

	public static void _E000(_E86D _E000)
	{
		LightManager.m__E000.Remove(_E000);
	}
}
