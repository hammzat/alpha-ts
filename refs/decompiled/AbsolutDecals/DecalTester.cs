using System.Collections.Generic;
using UnityEngine;

namespace AbsolutDecals;

public class DecalTester : MonoBehaviour
{
	public LayerMask Mask = -1;

	public Material Mat;

	private List<Transform> m__E000 = new List<Transform>();

	private List<Renderer> _E001 = new List<Renderer>();

	private int _E002;

	private int _E003;

	private void Start()
	{
		Profiler.maxNumberOfSamplesPerFrame = -1;
	}

	private void Update()
	{
		if (Input.GetMouseButtonDown(0))
		{
			Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
			if (!Physics.Raycast(ray, out var _, 1000f, Mask))
			{
			}
		}
		if (Input.GetKeyDown(KeyCode.P))
		{
			MonoBehaviourSingleton<DecalSystem>.Instance._E002();
		}
	}

	private bool _E000(Renderer _E000)
	{
		if (_E000 == null)
		{
			return false;
		}
		SkinnedMeshRenderer component = _E000.GetComponent<SkinnedMeshRenderer>();
		if (component == null)
		{
			MeshFilter component2 = _E000.GetComponent<MeshFilter>();
			if (component2 == null)
			{
				return false;
			}
			this.m__E000.Add(_E000.transform);
			_E001.Add(_E000.GetComponent<Renderer>());
			if (_E000.gameObject.isStatic)
			{
				if (!Application.isPlaying)
				{
					_E002++;
					_E003++;
				}
				else
				{
					_E002++;
					_E003++;
				}
			}
			else
			{
				_E002++;
				_E003++;
			}
		}
		else if (component.sharedMesh == null)
		{
			return false;
		}
		return true;
	}
}
