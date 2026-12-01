using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[ExecuteInEditMode]
public class CullingObject : MonoBehaviour
{
	[SerializeField]
	protected float CullDistance = 80f;

	[SerializeField]
	protected float _radius = 1f;

	[SerializeField]
	private bool _drawSphere = true;

	[SerializeField]
	private Component[] _componentsToTurnOff;

	[SerializeField]
	private GameObject[] _gameObjectsToTurnOff;

	private Action<CullingObject> m__E000;

	private static Action<CullingObject> m__E001;

	private static Action<CullingObject> _E002;

	[CompilerGenerated]
	private int _E003;

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return _E003;
		}
		[CompilerGenerated]
		protected set
		{
			_E003 = value;
		}
	}

	public float CullDistanceSqr => CullDistance * CullDistance;

	public float Radius
	{
		get
		{
			return _radius;
		}
		protected set
		{
			_radius = value;
		}
	}

	public static event Action<CullingObject> _E000
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			CullingObject.m__E001 = (Action<CullingObject>)Delegate.Combine(CullingObject.m__E001, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			CullingObject.m__E001 = (Action<CullingObject>)Delegate.Remove(CullingObject.m__E001, value);
		}
	}

	public static event Action<CullingObject> _E001
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			_E002 = (Action<CullingObject>)Delegate.Combine(_E002, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			_E002 = (Action<CullingObject>)Delegate.Remove(_E002, value);
		}
	}

	protected virtual void Start()
	{
		if (CullingObject.m__E001 != null)
		{
			CullingObject.m__E001(this);
		}
	}

	public void _E000(Action<CullingObject> _E000, int _E001)
	{
		Index = _E001;
		this.m__E000 = _E000;
		if (this.m__E000 != null)
		{
			this.m__E000(this);
		}
	}

	public virtual void _E2DE()
	{
		if (_componentsToTurnOff != null)
		{
			Component[] componentsToTurnOff = _componentsToTurnOff;
			foreach (Component component in componentsToTurnOff)
			{
				if (component is Behaviour)
				{
					((Behaviour)component).enabled = true;
				}
				else if (component is MeshRenderer)
				{
					((MeshRenderer)component).enabled = true;
				}
				else if (component is Collider)
				{
					((Collider)component).enabled = true;
				}
				else if (component is ParticleSystem)
				{
					((ParticleSystem)component).Stop(withChildren: true);
				}
			}
		}
		if (_gameObjectsToTurnOff != null)
		{
			GameObject[] gameObjectsToTurnOff = _gameObjectsToTurnOff;
			foreach (GameObject gameObject in gameObjectsToTurnOff)
			{
				gameObject.SetActive(value: true);
			}
		}
	}

	public virtual void _E2DF()
	{
		if (_componentsToTurnOff != null)
		{
			Component[] componentsToTurnOff = _componentsToTurnOff;
			foreach (Component component in componentsToTurnOff)
			{
				if (component is Behaviour)
				{
					((Behaviour)component).enabled = false;
				}
				else if (component is MeshRenderer)
				{
					((MeshRenderer)component).enabled = false;
				}
				else if (component is Collider)
				{
					((Collider)component).enabled = false;
				}
				else if (component is ParticleSystem)
				{
					((ParticleSystem)component).Pause(withChildren: true);
				}
			}
		}
		if (_gameObjectsToTurnOff != null)
		{
			GameObject[] gameObjectsToTurnOff = _gameObjectsToTurnOff;
			foreach (GameObject gameObject in gameObjectsToTurnOff)
			{
				gameObject.SetActive(value: false);
			}
		}
	}

	protected virtual void Update()
	{
		if (this.m__E000 != null && base.transform.hasChanged)
		{
			this.m__E000(this);
			base.transform.hasChanged = false;
		}
	}

	protected virtual void OnDestroy()
	{
		if (_E002 != null)
		{
			_E002(this);
		}
	}

	private void OnDrawGizmosSelected()
	{
		if (_drawSphere)
		{
			Gizmos.color = Color.yellow;
			Gizmos.DrawWireSphere(base.transform.position, _radius);
		}
	}
}
