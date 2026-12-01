using System;
using UnityEngine;

public class ParticlePoolItem : MonoBehaviour
{
	private Action<ParticlePoolItem> m__E000;

	private ParticleSystem m__E001;

	private Transform m__E002;

	private float _E003;

	private float _E004;

	private bool _E005;

	public void Awake()
	{
		this.m__E001 = GetComponent<ParticleSystem>();
		if (this.m__E001 == null)
		{
			base.enabled = false;
		}
		this.m__E002 = GetComponent<Transform>();
		ParticleSystem[] componentsInChildren = GetComponentsInChildren<ParticleSystem>();
		ParticleSystem[] array = componentsInChildren;
		foreach (ParticleSystem particleSystem in array)
		{
			_E003 = Mathf.Max(_E003, particleSystem.startLifetime + particleSystem.startDelay);
		}
	}

	public void _E000(Action<ParticlePoolItem> _E000)
	{
		this.m__E000 = _E000;
	}

	public void _E001(Vector3 _E000, Vector3 _E001)
	{
		_E004 = 0f;
		_E005 = true;
		this.m__E002.position = _E000;
		this.m__E001.Play(withChildren: true);
	}

	public void _E002()
	{
		_E005 = false;
		this.m__E001.Stop(withChildren: true);
	}

	private void Update()
	{
		if (_E005)
		{
			_E004 += Time.deltaTime;
			if (!(_E004 < _E003))
			{
				_E005 = false;
				this.m__E001.Stop(withChildren: true);
				this.m__E000(this);
			}
		}
	}
}
