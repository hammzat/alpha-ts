using UnityEngine;

public class StaticLoot : MonoBehaviour, _E573
{
	[SerializeField]
	private string _id;

	public string PresetJson;

	public string Id => _id;
}
