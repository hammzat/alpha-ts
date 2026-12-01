using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

[ExecuteInEditMode]
public class RoadSplineRenderer : MonoBehaviour
{
	private List<SplitRoadSpline> m__E000 = new List<SplitRoadSpline>();

	private Dictionary<Camera, CommandBuffer> m__E001 = new Dictionary<Camera, CommandBuffer>();

	private int m__E002;

	[CompilerGenerated]
	private static Comparison<SplitRoadSpline> m__E003;

	private void Awake()
	{
		this.m__E002 = Shader.PropertyToID(_E914._E000(47319));
		SplitRoadSpline._E000 += _E000;
		SplitRoadSpline._E001 += _E001;
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(_E002));
	}

	private void _E000(SplitRoadSpline _E000)
	{
		if (!this.m__E000.Contains(_E000))
		{
			this.m__E000.Add(_E000);
			_E004();
		}
	}

	private void _E001(SplitRoadSpline _E000)
	{
		if (this.m__E000.Contains(_E000))
		{
			this.m__E000.Remove(_E000);
		}
	}

	private void _E002(Camera _E000)
	{
		if (this.m__E000.Count == 0 || _E000 == null || _E000.name.Contains(_E914._E000(47298)) || !EFTHardSettings.Instance.EDITOR_DEFERRED_DECALS_ENABLED || (!_E000.isActiveAndEnabled && !_E000.name.Contains(_E914._E000(47282))))
		{
			return;
		}
		bool flag = _E000.name.Contains(_E914._E000(47294));
		if ((_E000.renderingPath == RenderingPath.DeferredShading || _E000.renderingPath == RenderingPath.UsePlayerSettings || flag) && ((_E6C3.Camera != null && _E6C3.Camera == _E000) || flag))
		{
			if (!this.m__E001.ContainsKey(_E000))
			{
				CommandBuffer commandBuffer = new CommandBuffer();
				commandBuffer.name = _E914._E000(47264);
				_E000.AddCommandBuffer(CameraEvent.BeforeReflections, commandBuffer);
				this.m__E001.Add(_E000, commandBuffer);
			}
			_E003(this.m__E001[_E000]);
		}
	}

	private void _E003(CommandBuffer _E000)
	{
		_E000.Clear();
		_E000.GetTemporaryRT(this.m__E002, -1, -1);
		_E000.Blit(BuiltinRenderTextureType.GBuffer2, this.m__E002);
		_E000.SetRenderTarget(new RenderTargetIdentifier[4]
		{
			BuiltinRenderTextureType.GBuffer0,
			BuiltinRenderTextureType.GBuffer1,
			BuiltinRenderTextureType.GBuffer2,
			BuiltinRenderTextureType.GBuffer3
		}, BuiltinRenderTextureType.CameraTarget);
		foreach (SplitRoadSpline item in this.m__E000)
		{
			if (item != null && !item.IsCulled && item.RoadQueue >= 0)
			{
				_E000.DrawMesh(item.RoadMesh, item.ModelMatrix, item.RoadlMaterial);
			}
		}
		_E000.ReleaseTemporaryRT(this.m__E002);
	}

	private void _E004()
	{
		this.m__E000.Sort((SplitRoadSpline _E000, SplitRoadSpline _E001) => _E000.RoadQueue.CompareTo(_E001.RoadQueue));
	}

	private void _E005()
	{
		foreach (KeyValuePair<Camera, CommandBuffer> item in this.m__E001)
		{
			if (item.Key != null)
			{
				item.Key.RemoveCommandBuffer(CameraEvent.BeforeReflections, item.Value);
			}
		}
		this.m__E001.Clear();
	}

	private void OnDisable()
	{
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(_E002));
		_E005();
		this.m__E000.Clear();
	}

	[CompilerGenerated]
	private static int _E006(SplitRoadSpline _E000, SplitRoadSpline _E001)
	{
		return _E000.RoadQueue.CompareTo(_E001.RoadQueue);
	}
}
