using EFT;
using UnityEngine;

public class LegsView : MonoBehaviour
{
	[SerializeField]
	private Transform _holster;

	public bool HasHolster => _holster != null;

	public void _E000(PlayerBody _E000)
	{
		_E000.PlayerBones._E001(_holster);
	}
}
