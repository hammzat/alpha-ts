using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;

public class ContainerCollectionView : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _E4CD
	{
		internal Func<IContainer, bool> _E000;

		internal bool _E000(KeyValuePair<IContainer, Transform> _E000)
		{
			return this._E000(_E000.Key);
		}
	}

	public readonly Dictionary<IContainer, Transform> ContainerBones = new Dictionary<IContainer, Transform>();

	[CompilerGenerated]
	private static Func<IContainer, string> m__E000;

	[CompilerGenerated]
	private static Func<KeyValuePair<IContainer, Transform>, Transform> m__E001;

	[CompilerGenerated]
	private static Func<IContainer, string> m__E002;

	public void _E000(IContainer _E000, Transform _E001)
	{
		this._E001(_E001);
		ContainerBones[_E000] = _E001;
	}

	public void _E001(Transform _E000)
	{
		ContainerCollectionView componentInChildren = _E000.GetComponentInChildren<ContainerCollectionView>();
		if (!(componentInChildren != null))
		{
			return;
		}
		foreach (KeyValuePair<IContainer, Transform> containerBone in componentInChildren.ContainerBones)
		{
			ContainerBones[containerBone.Key] = containerBone.Value;
		}
		componentInChildren.enabled = false;
		UnityEngine.Object.Destroy(componentInChildren);
	}

	public void _E002(IContainer _E000)
	{
		ContainerBones.Remove(_E000);
	}

	public void _E003(IEnumerable<IContainer> _E000)
	{
		foreach (IContainer item in _E000)
		{
			ContainerBones.Remove(item);
		}
	}

	public Transform _E004(IContainer _E000)
	{
		if (ContainerBones.TryGetValue(_E000, out var value))
		{
			return value;
		}
		Debug.LogError(_E914._E000(53433) + _E000.ID + _E914._E000(10702) + _E000.ParentItem.Id + _E914._E000(53411) + string.Join(_E914._E000(12001), ContainerBones.Keys.Select((IContainer container) => (container != null) ? (container.ID + _E914._E000(10702) + container.ParentItem.Id) : _E914._E000(26751)).ToArray()));
		return null;
	}

	public IEnumerable<Transform> _E005(Func<IContainer, bool> _E000)
	{
		return from keyValuePair in ContainerBones
			where _E000(keyValuePair.Key)
			select keyValuePair.Value;
	}

	public void _E006()
	{
		Debug.Log(string.Join(_E914._E000(12001), ContainerBones.Keys.Select((IContainer _E000) => (_E000 != null) ? (_E000.ID + _E914._E000(10702) + _E000.ParentItem.Id) : _E914._E000(26751)).ToArray()));
	}

	[CompilerGenerated]
	private static string _E007(IContainer _E000)
	{
		return (_E000 != null) ? (_E000.ID + _E914._E000(10702) + _E000.ParentItem.Id) : _E914._E000(26751);
	}

	[CompilerGenerated]
	private static Transform _E008(KeyValuePair<IContainer, Transform> _E000)
	{
		return _E000.Value;
	}

	[CompilerGenerated]
	private static string _E009(IContainer _E000)
	{
		return (_E000 != null) ? (_E000.ID + _E914._E000(10702) + _E000.ParentItem.Id) : _E914._E000(26751);
	}
}
