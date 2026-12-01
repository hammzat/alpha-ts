using UnityEngine;

public class MecanimEventSetupHelper : MonoBehaviour
{
	public MecanimEventData dataSource;

	public MecanimEventData[] dataSources;

	private void Awake()
	{
		if (dataSource == null && (dataSources == null || dataSources.Length == 0))
		{
			Debug.Log(_E914._E000(52807));
		}
		else if (dataSource != null)
		{
			_E439._E000(dataSource);
		}
		else
		{
			_E439._E001(dataSources);
		}
	}
}
