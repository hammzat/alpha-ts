using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class RankPanel : MonoBehaviour
{
	[SerializeField]
	private Text _rank;

	[SerializeField]
	private GameObject _eliteRank;

	public void _E000(int _E000)
	{
		_rank.gameObject.SetActive(_E000 < 4);
		_eliteRank.SetActive(_E000 >= 4);
		_rank.text = _E78B._E004(_E000);
	}
}
