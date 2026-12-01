using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

public class ExitTrigger : MonoBehaviour
{
	public Action<Player> OnExitTriggerEntered;

	public Action<Player> OnExitTriggerExit;

	private Collider _E000;

	private HashSet<Player> _E001 = new HashSet<Player>();

	private void Awake()
	{
		_E000 = GetComponent<Collider>();
	}

	private void OnTriggerEnter(Collider other)
	{
		Player component = other.GetComponent<Player>();
		if (component != null && OnExitTriggerEntered != null && !_E001.Contains(component) && _E000.bounds.Intersects(other.bounds))
		{
			OnExitTriggerEntered(component);
			_E001.Add(component);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		Player component = other.GetComponent<Player>();
		if (component != null && OnExitTriggerExit != null && _E001.Contains(component))
		{
			OnExitTriggerExit(component);
			_E001.Remove(component);
		}
	}
}
