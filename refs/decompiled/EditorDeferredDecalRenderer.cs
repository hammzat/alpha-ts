using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

[ExecuteInEditMode]
public class EditorDeferredDecalRenderer : MonoBehaviour
{
	private class _E863
	{
		public CommandBuffer Buffer;

		public CullingGroup CullingGroup;

		public bool Hdr;
	}

	private const int m__E000 = 2000;

	[SerializeField]
	private bool _disableCulling;

	[SerializeField]
	private bool _turnCullingByDistanceOn;

	private List<EditorDeferredDecal> m__E001 = new List<EditorDeferredDecal>();

	private Dictionary<Camera, _E863> m__E002 = new Dictionary<Camera, _E863>();

	private int m__E003;

	private int m__E004;

	private readonly BoundingSphere[] m__E005 = new BoundingSphere[2000];

	private readonly Queue<int> m__E006 = new Queue<int>(2000);

	private float m__E007;

	[CompilerGenerated]
	private static Comparison<EditorDeferredDecal> m__E008;

	[CompilerGenerated]
	private static Comparison<EditorDeferredDecal> _E009;

	private void Awake()
	{
		this.m__E003 = Shader.PropertyToID(_E914._E000(47319));
		EditorDeferredDecal._E000 += delegate(EditorDeferredDecal _E000)
		{
			int num = -1;
			if (!this.m__E001.Contains(_E000))
			{
				this.m__E001.Add(_E000);
				this.m__E001.Sort((EditorDeferredDecal editorDeferredDecal, EditorDeferredDecal _E001) => editorDeferredDecal.DecalQueue.CompareTo(_E001.DecalQueue));
				if (this.m__E006.Count > 0)
				{
					num = this.m__E006.Dequeue();
				}
				else
				{
					num = this.m__E004;
					this.m__E004++;
					foreach (KeyValuePair<Camera, _E863> item in this.m__E002)
					{
						if (item.Value.CullingGroup != null)
						{
							item.Value.CullingGroup.SetBoundingSphereCount(this.m__E004);
						}
					}
				}
			}
			else
			{
				num = this.m__E001[this.m__E001.IndexOf(_E000)].Index;
			}
			_E000._E004(_E001, _E002, num);
			_E001(_E000);
		};
		EditorDeferredDecal._E001 += delegate(EditorDeferredDecal _E000)
		{
			if (this.m__E001.Contains(_E000))
			{
				this.m__E006.Enqueue(_E000.Index);
				this.m__E001.Remove(_E000);
			}
		};
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(_E000));
	}

	private void _E000(Camera _E000)
	{
		if (this.m__E001.Count == 0 || _E000 == null || _E000.name.Contains(_E914._E000(47298)) || !EFTHardSettings.Instance.EDITOR_DEFERRED_DECALS_ENABLED || (!_E000.isActiveAndEnabled && !_E000.name.Contains(_E914._E000(47282))))
		{
			return;
		}
		bool flag = _E000.name.Contains(_E914._E000(47294));
		if ((_E000.renderingPath == RenderingPath.DeferredShading || _E000.renderingPath == RenderingPath.UsePlayerSettings || flag) && ((_E6C3.Camera != null && _E6C3.Camera == _E000) || flag))
		{
			if (this.m__E002.ContainsKey(_E000) && this.m__E002[_E000].Hdr != (bool)_E000)
			{
				this.m__E002[_E000].Hdr = _E000.hdr;
			}
			if (!this.m__E002.ContainsKey(_E000))
			{
				CommandBuffer commandBuffer = new CommandBuffer();
				commandBuffer.name = _E914._E000(93229);
				_E000.AddCommandBuffer(CameraEvent.BeforeReflections, commandBuffer);
				CullingGroup cullingGroup = new CullingGroup();
				cullingGroup.SetBoundingSpheres(this.m__E005);
				cullingGroup.SetBoundingSphereCount(this.m__E004);
				cullingGroup.targetCamera = _E000;
				this.m__E002.Add(_E000, new _E863
				{
					Buffer = commandBuffer,
					Hdr = _E000.hdr,
					CullingGroup = cullingGroup
				});
			}
			_E003(_E000, this.m__E002[_E000], flag);
		}
	}

	private void _E001(EditorDeferredDecal _E000)
	{
		this.m__E005[_E000.Index].position = _E000.transform.position;
		this.m__E005[_E000.Index].radius = _E000.SphereRadii;
	}

	private void _E002()
	{
		this.m__E001.Sort((EditorDeferredDecal _E000, EditorDeferredDecal _E001) => _E000.DecalQueue.CompareTo(_E001.DecalQueue));
	}

	private void _E003(Camera _E000, _E863 _E001, bool _E002)
	{
		_E001.Buffer.Clear();
		_E001.Buffer.GetTemporaryRT(this.m__E003, -1, -1);
		_E001.Buffer.Blit(BuiltinRenderTextureType.GBuffer2, this.m__E003);
		RenderTargetIdentifier[] colors = new RenderTargetIdentifier[4]
		{
			BuiltinRenderTextureType.GBuffer0,
			BuiltinRenderTextureType.GBuffer1,
			BuiltinRenderTextureType.GBuffer2,
			(!_E001.Hdr) ? BuiltinRenderTextureType.GBuffer3 : BuiltinRenderTextureType.CameraTarget
		};
		_E001.Buffer.SetRenderTarget(colors, BuiltinRenderTextureType.CameraTarget);
		foreach (EditorDeferredDecal item in this.m__E001)
		{
			if (item != null && (_disableCulling || item.Index >= this.m__E004 || _E001.CullingGroup.IsVisible(item.Index)) && (!_turnCullingByDistanceOn || _E002 || Vector3.SqrMagnitude(_E000.transform.position - item.DecalPosition) < item.CullDistanceSqr))
			{
				_E001.Buffer.DrawMesh(item.DecalMesh, item.ModelMatrix, item.DecalMaterial);
			}
		}
		_E001.Buffer.ReleaseTemporaryRT(this.m__E003);
	}

	private void _E004()
	{
		foreach (KeyValuePair<Camera, _E863> item in this.m__E002)
		{
			if (item.Key != null)
			{
				item.Key.RemoveCommandBuffer(CameraEvent.BeforeReflections, item.Value.Buffer);
			}
			item.Value.CullingGroup.Dispose();
			item.Value.CullingGroup = null;
		}
		this.m__E002.Clear();
	}

	private void OnDisable()
	{
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(_E000));
		_E004();
		this.m__E001.Clear();
	}

	[CompilerGenerated]
	private void _E005(EditorDeferredDecal _E000)
	{
		int num = -1;
		if (!this.m__E001.Contains(_E000))
		{
			this.m__E001.Add(_E000);
			this.m__E001.Sort((EditorDeferredDecal editorDeferredDecal, EditorDeferredDecal _E001) => editorDeferredDecal.DecalQueue.CompareTo(_E001.DecalQueue));
			if (this.m__E006.Count > 0)
			{
				num = this.m__E006.Dequeue();
			}
			else
			{
				num = this.m__E004;
				this.m__E004++;
				foreach (KeyValuePair<Camera, _E863> item in this.m__E002)
				{
					if (item.Value.CullingGroup != null)
					{
						item.Value.CullingGroup.SetBoundingSphereCount(this.m__E004);
					}
				}
			}
		}
		else
		{
			num = this.m__E001[this.m__E001.IndexOf(_E000)].Index;
		}
		_E000._E004(_E001, _E002, num);
		_E001(_E000);
	}

	[CompilerGenerated]
	private void _E006(EditorDeferredDecal _E000)
	{
		if (this.m__E001.Contains(_E000))
		{
			this.m__E006.Enqueue(_E000.Index);
			this.m__E001.Remove(_E000);
		}
	}

	[CompilerGenerated]
	private static int _E007(EditorDeferredDecal _E000, EditorDeferredDecal _E001)
	{
		return _E000.DecalQueue.CompareTo(_E001.DecalQueue);
	}

	[CompilerGenerated]
	private static int _E008(EditorDeferredDecal _E000, EditorDeferredDecal _E001)
	{
		return _E000.DecalQueue.CompareTo(_E001.DecalQueue);
	}
}
