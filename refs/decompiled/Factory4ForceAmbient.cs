using UnityEngine;

public class Factory4ForceAmbient : MonoBehaviour
{
	private void Start()
	{
		LevelSettings component = GetComponent<LevelSettings>();
		if (component != null)
		{
			component._E000();
		}
	}
}
