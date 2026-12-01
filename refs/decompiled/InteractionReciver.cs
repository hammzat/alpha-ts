using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class InteractionReciver : MonoBehaviour
{
	private class _E8B9
	{
		private int m__E000;

		private HashSet<InteractionReciver> m__E001 = new HashSet<InteractionReciver>();

		public bool IsEmpty => this.m__E001.Count == 0;

		public _E8B9(int _E000)
		{
			this.m__E000 = _E000;
		}

		public void Add(InteractionReciver reciver)
		{
			this.m__E001.Add(reciver);
		}

		public void _E000(InteractionReciver _E000)
		{
			this.m__E001.Remove(_E000);
			if (this.m__E001.Count == 0)
			{
				InteractionReciver.m__E001.Remove(this.m__E000);
			}
		}

		public void _E001(LinkedList<InteractionReciver> _E000)
		{
			foreach (InteractionReciver item in this.m__E001)
			{
				_E000.AddLast(item);
			}
		}
	}

	public const float Size = 4f;

	private const float m__E000 = 0.25f;

	private static Dictionary<int, _E8B9> m__E001;

	[CompilerGenerated]
	private int m__E002;

	[CompilerGenerated]
	private Vector3 m__E003;

	public int Hash
	{
		[CompilerGenerated]
		get
		{
			return this.m__E002;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E002 = value;
		}
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		get
		{
			return this.m__E003;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E003 = value;
		}
	}

	static InteractionReciver()
	{
		InteractionReciver.m__E001 = new Dictionary<int, _E8B9>();
	}

	public static int _E000(Vector3 _E000)
	{
		int num = (int)(_E000.x * 0.25f);
		int num2 = (int)(_E000.y * 0.25f);
		num &= 0xFFFF;
		num2 &= 0xFFFF;
		return num | (num2 << 16);
	}

	public static int _E001(_E430 _E000)
	{
		int x = _E000.X;
		int y = _E000.Y;
		x &= 0xFFFF;
		y &= 0xFFFF;
		return x | (y << 16);
	}

	public static _E430 _E002(Vector3 _E000)
	{
		return new _E430((int)(_E000.x * 0.25f), (int)(_E000.y * 0.25f));
	}

	public static bool _E003(_E430 _E000)
	{
		int key = _E001(_E000);
		if (!InteractionReciver.m__E001.TryGetValue(key, out var value))
		{
			return true;
		}
		return value.IsEmpty;
	}

	public static void _E004(_E430 _E000, LinkedList<InteractionReciver> _E001)
	{
		int key = InteractionReciver._E001(_E000);
		if (InteractionReciver.m__E001.TryGetValue(key, out var value) && !value.IsEmpty)
		{
			value._E001(_E001);
		}
	}

	private static _E8B9 _E005(int _E000)
	{
		if (!InteractionReciver.m__E001.TryGetValue(_E000, out var value))
		{
			value = new _E8B9(_E000);
			InteractionReciver.m__E001.Add(_E000, value);
		}
		return value;
	}

	private void Start()
	{
		Position = base.transform.position;
		Hash = _E000(Position);
		_E005(Hash).Add(this);
	}

	private void _E006()
	{
		_E005(Hash)._E000(this);
	}
}
