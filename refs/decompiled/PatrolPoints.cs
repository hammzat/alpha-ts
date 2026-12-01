using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PatrolPoints : MonoBehaviour
{
	public bool ShowGizmo;

	private List<Transform> m__E000 = new List<Transform>();

	private void OnDrawGizmos()
	{
		if (!ShowGizmo)
		{
			return;
		}
		if (base.transform.childCount != this.m__E000.Count)
		{
			this.m__E000.Clear();
			this.m__E000.AddRange(from _E000 in base.transform.GetComponentsInChildren<Transform>()
				where _E000.transform != base.transform
				select _E000);
			return;
		}
		Gizmos.color = Color.cyan;
		for (int num = 0; num < this.m__E000.Count; num++)
		{
			Gizmos.DrawWireCube(this.m__E000[num].position, Vector3.one * 0.2f);
		}
	}

	[CompilerGenerated]
	private bool _E000(Transform _E000)
	{
		return _E000.transform != base.transform;
	}
}
