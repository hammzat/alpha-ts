using UnityEngine;

public class TracerController : MonoBehaviour
{
	private TracerSystem m__E000;

	private void Start()
	{
		this.m__E000 = Object.FindObjectOfType<TracerSystem>();
	}

	public void _E000(_E4DD _E000)
	{
		if (_E000.PositionHistory.Count != 0)
		{
			for (int i = 1; i < _E000.PositionHistory.Count; i++)
			{
				Vector3 start = _E000.PositionHistory[i - 1];
				Vector3 end = _E000.PositionHistory[i];
				this.m__E000.Add(start, end, Color.red, 0.01f, 0.01f);
			}
		}
	}
}
