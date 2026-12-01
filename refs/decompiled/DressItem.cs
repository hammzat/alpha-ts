using UnityEngine;

public class DressItem : MonoBehaviour
{
	public GameObject LootPrefab;

	public GameObject DressPrefab;

	public void _E000(bool _E000)
	{
		LootPrefab.SetActive(_E000);
		DressPrefab.SetActive(!_E000);
	}
}
