using System.Collections.Generic;
using UnityEngine;

public class PathLabelsDrawer : MonoBehaviour
{
	private static List<Corner> m__E000;

	static PathLabelsDrawer()
	{
		PathLabelsDrawer.m__E000 = new List<Corner>();
	}

	public static void _E000(List<Corner> _E000)
	{
		PathLabelsDrawer.m__E000 = _E000;
	}
}
