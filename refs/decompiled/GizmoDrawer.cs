using System;
using System.Collections.Generic;
using UnityEngine;

public class GizmoDrawer : MonoBehaviour
{
	private static Action m__E000;

	private static List<Bounds> m__E001;

	public static void _E000(Action _E000)
	{
		GizmoDrawer.m__E000 = (Action)Delegate.Combine(GizmoDrawer.m__E000, _E000);
	}

	public static void _E001()
	{
		GizmoDrawer.m__E000 = null;
	}

	private void OnDrawGizmos()
	{
		if (GizmoDrawer.m__E000 != null)
		{
			GizmoDrawer.m__E000();
		}
		if (GizmoDrawer.m__E001 == null)
		{
			return;
		}
		foreach (Bounds item in GizmoDrawer.m__E001)
		{
			Gizmos.DrawWireCube(item.center, item.size);
		}
	}

	public static void _E002(List<Bounds> _E000)
	{
		GizmoDrawer.m__E001 = _E000;
	}
}
