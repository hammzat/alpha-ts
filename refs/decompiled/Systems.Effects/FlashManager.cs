using System.Collections.Generic;
using UnityEngine;

namespace Systems.Effects;

public class FlashManager : MonoBehaviour
{
	private class _E877
	{
		private Vector3 m__E000;

		private float _E001;

		private float _E002;

		private float _E003;

		public _E877(Vector3 _E000, float _E001, float _E002)
		{
			this.m__E000 = _E000;
			this._E001 = _E001;
			_E003 = 1f;
			this._E002 = 1f / _E002;
		}

		public bool _E000(float _E000)
		{
			Vector3 vector = FlashManager._E001.WorldToScreenPoint(this.m__E000);
			_E003 -= _E002 * _E000;
			if (_E003 < 0f)
			{
				return true;
			}
			if (vector.z < 0f)
			{
				return false;
			}
			if (Physics.Linecast(this.m__E000, FlashManager._E002, FlashManager._E000.CollisionLayer))
			{
				return false;
			}
			Vector3 vector2 = this.m__E000 - FlashManager._E002;
			int num = (int)(_E001 / vector2.magnitude);
			int num2 = num >> 1;
			Rect screenRect = new Rect(vector.x - (float)num2, (float)Screen.height - vector.y - (float)num2, num, num);
			Graphics.DrawTexture(screenRect, FlashManager._E000.Tex, new Rect(0f, 0f, 1f, 1f), 0, 0, 0, 0, new Color(_E003, _E003, _E003, 1f), FlashManager._E000.Mat);
			return false;
		}
	}

	private static FlashManager _E000;

	private static Camera _E001;

	private static Vector3 _E002;

	private static LinkedList<_E877> _E003 = new LinkedList<_E877>();

	public Texture Tex;

	public Material Mat;

	public LayerMask CollisionLayer;

	private void Awake()
	{
		base.useGUILayout = false;
		_E000 = this;
	}

	public static void Add(Vector3 pos, float size, float time)
	{
		_E003.AddLast(new _E877(pos, size, time));
	}

	private void OnGUI()
	{
		if (_E003.Count == 0 || !Event.current.type.Equals(EventType.Repaint))
		{
			return;
		}
		_E001 = _E6C3.Camera;
		if (_E001 == null)
		{
			return;
		}
		_E002 = _E001.transform.position;
		float deltaTime = Time.deltaTime;
		LinkedListNode<_E877> linkedListNode = _E003.First;
		while (linkedListNode != null)
		{
			_E877 value = linkedListNode.Value;
			if (value._E000(deltaTime))
			{
				LinkedListNode<_E877> node = linkedListNode;
				linkedListNode = linkedListNode.Next;
				_E003.Remove(node);
			}
			else
			{
				linkedListNode = linkedListNode.Next;
			}
		}
	}
}
