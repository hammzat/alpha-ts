using UnityEngine;

public class GripPose : MonoBehaviour
{
	public enum EGripType
	{
		Common,
		Alternative
	}

	[_E5AD(typeof(WorldInteractiveObject.EDoorState))]
	public WorldInteractiveObject.EDoorState DoorState = WorldInteractiveObject.EDoorState.Locked | WorldInteractiveObject.EDoorState.Shut | WorldInteractiveObject.EDoorState.Open;

	public EGripType GripType;

	public bool DebugDisplay;

	private static bool m__E000;

	static GripPose()
	{
		GripPose.m__E000 = true;
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnDrawGizmos()
	{
		if (GripPose.m__E000 && DebugDisplay)
		{
			Gizmos.color = Color.cyan;
			Transform[] componentsInChildren = base.gameObject.GetComponentsInChildren<Transform>();
			foreach (Transform transform in componentsInChildren)
			{
				Gizmos.DrawCube(transform.position, new Vector3(0.01f, 0.01f, 0.01f));
			}
			_E000(base.transform);
		}
	}

	public void _E000(Transform _E000)
	{
		if (GripPose.m__E000)
		{
			for (int i = 0; i < _E000.childCount; i++)
			{
				Transform child = _E000.GetChild(i);
				this._E000(child);
				Debug.DrawLine(_E000.position, child.position, Color.red, Time.deltaTime);
			}
		}
	}
}
