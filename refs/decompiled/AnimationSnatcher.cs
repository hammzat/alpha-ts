using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

public class AnimationSnatcher : MonoBehaviour
{
	[Serializable]
	public class SnatcherPair
	{
		public enum ECopyMode
		{
			Local,
			World
		}

		public Transform Source;

		public Transform Destination;

		public ECopyMode CopyMode;

		public EPointOfView PointOfView = EPointOfView.ThirdPerson;

		public bool RespectPointOfView = true;

		public float PositionXZWeight = 1f;

		public float PositionYWeight = 1f;

		public float RotationWeight = 1f;

		public virtual bool IsDuplicating { get; set; }

		public SnatcherPair(Transform _E000, Transform _E001)
		{
			Source = _E000;
			Destination = _E001;
		}

		public virtual void _E002(float _E000, float _E001, float _E002)
		{
		}

		public virtual void _E003(EPointOfView _E000)
		{
			if (IsDuplicating && (!RespectPointOfView || PointOfView == _E000) && PositionXZWeight + PositionYWeight + RotationWeight > float.Epsilon)
			{
				this._E000(Source, Destination);
			}
		}

		private void _E000(Transform _E000, Transform _E001)
		{
			if (CopyMode == ECopyMode.Local)
			{
				_E001.localPosition = this._E001(_E001.localPosition, _E000.localPosition, PositionXZWeight, PositionYWeight);
				_E001.localRotation = Quaternion.Lerp(_E001.localRotation, _E000.localRotation, RotationWeight);
			}
			else if (CopyMode == ECopyMode.World)
			{
				_E001.position = this._E001(_E001.position, _E000.position, PositionXZWeight, PositionYWeight);
				_E001.rotation = Quaternion.Lerp(_E001.rotation, _E000.rotation, RotationWeight);
			}
		}

		public Vector3 _E001(Vector3 _E000, Vector3 _E001, float _E002, float _E003)
		{
			float x = Mathf.Lerp(_E000.x, _E001.x, _E002);
			float y = Mathf.Lerp(_E000.y, _E001.y, _E003);
			float z = Mathf.Lerp(_E000.z, _E001.z, _E002);
			return new Vector3(x, y, z);
		}
	}

	[Serializable]
	public class HierarchySnatcherPair : SnatcherPair
	{
		public string Name;

		public bool ProcessOnlyChildren;

		public bool foldOut = true;

		public bool _isCopyHierarchy;

		public string SearchPrefix = string.Empty;

		private bool _isDuplicating;

		public List<SnatcherPair> ChildrenPairs;

		public bool IsCopyHierarchy
		{
			get
			{
				return _isCopyHierarchy;
			}
			set
			{
				if (value != _isCopyHierarchy)
				{
					_isCopyHierarchy = value;
					_E000(_isCopyHierarchy);
				}
			}
		}

		public override bool IsDuplicating
		{
			get
			{
				return _isDuplicating;
			}
			set
			{
				if (_isDuplicating == value)
				{
					return;
				}
				_isDuplicating = value;
				foreach (SnatcherPair childrenPair in ChildrenPairs)
				{
					childrenPair.IsDuplicating = _isDuplicating;
				}
			}
		}

		public HierarchySnatcherPair(Transform _E000, Transform _E001)
			: base(_E000, _E001)
		{
			ChildrenPairs = new List<SnatcherPair>();
		}

		public override void _E002(float _E000, float _E001, float _E002)
		{
			PositionXZWeight = _E000;
			PositionYWeight = _E001;
			RotationWeight = _E002;
			for (int i = 0; i < ChildrenPairs.Count; i++)
			{
				SnatcherPair snatcherPair = ChildrenPairs[i];
				snatcherPair.PositionXZWeight = _E000;
				snatcherPair.PositionYWeight = _E001;
				snatcherPair.RotationWeight = _E002;
			}
		}

		public override void _E003(EPointOfView _E000)
		{
			if (!RespectPointOfView || _E000 == PointOfView)
			{
				if (!ProcessOnlyChildren)
				{
					base._E003(_E000);
				}
				for (int i = 0; i < ChildrenPairs.Count; i++)
				{
					ChildrenPairs[i]._E003(_E000);
				}
			}
		}

		private void _E000(bool _E000)
		{
			if (_E000)
			{
				ChildrenPairs = new List<SnatcherPair>();
				List<Transform> list = _E001(Source);
				{
					foreach (Transform item in list)
					{
						Transform transform = _E5BB._E011(Destination, item.name + SearchPrefix);
						if (null == transform)
						{
							transform = _E5BB._E011(Destination, item.name + SearchPrefix + _E914._E000(20653));
						}
						if (null == transform)
						{
							Debug.LogWarning(_E914._E000(20626) + item.name + SearchPrefix);
							continue;
						}
						SnatcherPair snatcherPair = new SnatcherPair(item, transform);
						snatcherPair.IsDuplicating = IsDuplicating;
						snatcherPair.CopyMode = CopyMode;
						snatcherPair.PointOfView = PointOfView;
						ChildrenPairs.Add(snatcherPair);
					}
					return;
				}
			}
			ChildrenPairs.Clear();
		}

		private List<Transform> _E001(Transform _E000)
		{
			Queue<Transform> queue = new Queue<Transform>();
			List<Transform> list = new List<Transform>();
			foreach (Transform item3 in _E000)
			{
				queue.Enqueue(item3);
			}
			while (queue.Count > 0)
			{
				Transform transform = queue.Dequeue();
				list.Add(transform);
				foreach (Transform item4 in transform)
				{
					queue.Enqueue(item4);
				}
			}
			return list;
		}
	}

	public const string PALM_LEFT_TRANSFORM = "Base HumanLPalm";

	public const string PALM_RIGHT_TRANSFORM = "Base HumanRPalm";

	public const string WEAPON_ROOT_TRANSFORM = "Weapon_root";

	public const string RIBCAGE_TRANSFORM_NAME = "Base HumanRibcage";

	public const string LEFT_ARM = "Base HumanLCollarbone";

	public const string RIGHT_ARM = "Base HumanRCollarbone";

	public List<HierarchySnatcherPair> MainPairs = new List<HierarchySnatcherPair>(1);

	public List<HierarchySnatcherPair> LeftHandPost = new List<HierarchySnatcherPair>(1);

	public List<HierarchySnatcherPair> RightHandPost = new List<HierarchySnatcherPair>(1);

	public Transform First;

	public Transform Third;

	public List<string> Ignore = new List<string>();

	private EPointOfView m__E000;

	private void Start()
	{
		Ignore.Add(_E914._E000(20553));
	}

	public void Reset(Transform from, Transform to, EPointOfView pointOfView)
	{
		_E001(from, to);
		_E003(pointOfView);
	}

	public void _E000(Transform _E000, Transform _E001)
	{
		First = _E000;
		Third = _E001;
		LeftHandPost.Clear();
		RightHandPost.Clear();
		Transform transform = _E5BB._E011(First, _E914._E000(20539));
		Transform transform2 = _E5BB._E011(Third, _E914._E000(20539));
		RightHandPost.Add(new HierarchySnatcherPair(transform, transform2)
		{
			IsCopyHierarchy = true,
			ProcessOnlyChildren = true,
			IsDuplicating = true,
			Name = _E914._E000(20523)
		});
		RightHandPost.Add(new HierarchySnatcherPair(transform, transform2)
		{
			CopyMode = SnatcherPair.ECopyMode.World,
			PositionXZWeight = 0f,
			PositionYWeight = 0f,
			IsDuplicating = true,
			Name = _E914._E000(20501)
		});
		Transform transform3 = _E5BB._E011(First, _E914._E000(20489));
		Transform transform4 = _E5BB._E011(Third, _E914._E000(20489));
		LeftHandPost.Add(new HierarchySnatcherPair(transform3, transform4)
		{
			IsCopyHierarchy = true,
			ProcessOnlyChildren = true,
			IsDuplicating = true,
			Name = _E914._E000(20729)
		});
		Transform transform5 = _E5BB._E011(First, _E914._E000(20708));
		Transform transform6 = _E5BB._E011(Third, _E914._E000(20708));
		HierarchySnatcherPair hierarchySnatcherPair = new HierarchySnatcherPair(transform5, transform6);
		hierarchySnatcherPair.CopyMode = SnatcherPair.ECopyMode.World;
		hierarchySnatcherPair.PointOfView = EPointOfView.ThirdPerson;
		hierarchySnatcherPair.Name = _E914._E000(20696);
		hierarchySnatcherPair._isCopyHierarchy = true;
		hierarchySnatcherPair.ChildrenPairs = new List<SnatcherPair>();
		string[] array = new string[3]
		{
			_E914._E000(20677),
			_E914._E000(20665),
			_E914._E000(20489)
		};
		int num = 0;
		string[] array2 = array;
		foreach (string text in array2)
		{
			Transform transform7 = _E5BB._E011(First, text);
			Transform transform8 = _E5BB._E011(Third, text);
			HierarchySnatcherPair hierarchySnatcherPair2 = new HierarchySnatcherPair(transform7, transform8);
			hierarchySnatcherPair2.CopyMode = ((num >= 2) ? SnatcherPair.ECopyMode.World : SnatcherPair.ECopyMode.Local);
			hierarchySnatcherPair2.PointOfView = EPointOfView.ThirdPerson;
			hierarchySnatcherPair.ChildrenPairs.Add(hierarchySnatcherPair2);
			num++;
		}
		hierarchySnatcherPair.IsDuplicating = true;
		hierarchySnatcherPair.ProcessOnlyChildren = true;
		hierarchySnatcherPair._E002(0f, 0f, 1f);
		LeftHandPost.Add(hierarchySnatcherPair);
	}

	public void _E001(Transform _E000, Transform _E001)
	{
		First = _E000;
		Third = _E001;
		MainPairs.Clear();
		_E004(SnatcherPair.ECopyMode.World, _E001: false);
		_E005(1f, 1f, 0f);
	}

	public Transform[] _E002(Transform _E000)
	{
		List<Transform> list = new List<Transform>();
		foreach (Transform item in _E000)
		{
			if (!Ignore.Contains(item.gameObject.name))
			{
				list.Add(item);
				list.AddRange(_E002(item));
			}
		}
		return list.ToArray();
	}

	public void _E003(EPointOfView _E000)
	{
		this.m__E000 = _E000;
	}

	public void _E004(SnatcherPair.ECopyMode _E000, bool _E001)
	{
		if (MainPairs != null && MainPairs.Count > 0)
		{
			MainPairs[0].CopyMode = _E000;
			MainPairs[0].RespectPointOfView = _E001;
		}
	}

	public void _E005(float _E000, float _E001, float _E002)
	{
		if (MainPairs != null && MainPairs.Count > 0)
		{
			MainPairs[0].PositionXZWeight = _E000;
			MainPairs[0].PositionYWeight = _E001;
			MainPairs[0].RotationWeight = _E002;
		}
	}

	public void _E006(float _E000, float _E001)
	{
		if (LeftHandPost.Count > 1)
		{
			LeftHandPost[0]._E002(_E000, _E000, _E000);
			LeftHandPost[1]._E002(0f, 0f, _E000);
		}
		if (RightHandPost.Count > 1)
		{
			RightHandPost[0]._E002(_E001, _E001, _E001);
			RightHandPost[1]._E002(0f, 0f, _E001);
		}
	}

	internal void _E007()
	{
		if (base.enabled)
		{
			for (int i = 0; i < MainPairs.Count; i++)
			{
				MainPairs[i]._E003(this.m__E000);
			}
		}
	}

	internal void _E008()
	{
		for (int i = 0; i < LeftHandPost.Count; i++)
		{
			LeftHandPost[i]._E003(this.m__E000);
		}
		for (int j = 0; j < RightHandPost.Count; j++)
		{
			RightHandPost[j]._E003(this.m__E000);
		}
	}
}
