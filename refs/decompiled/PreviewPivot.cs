using System;
using UnityEngine;

public class PreviewPivot : MonoBehaviour
{
	[Serializable]
	public class IconSettings
	{
		public Vector3 position;

		public Quaternion rotation;

		public Vector3 scale = Vector3.one;

		public float perspective = 15f;

		public bool orthographic;

		public float orthographicSize = 10f;
	}

	public Vector3 pivotPosition = Vector3.zero;

	public Quaternion pivotRotation = Quaternion.identity;

	public Vector3 scale = Vector3.one;

	public IconSettings Icon;
}
