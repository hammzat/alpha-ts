using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class PlayerPanelInSessionList : MonoBehaviour
{
	public sealed class _E775
	{
		public bool Dead;

		public bool Leave;

		public bool GetOut;

		public float ObtainedXp;

		public int Level;

		public int PlaceInTop;

		public string Nickname;

		public string Time;

		public string MainCaption;

		public string PrefabId;

		public Profile Profile;
	}

	[SerializeField]
	private Image _placeInTopPanel;

	[SerializeField]
	private Image _deadPanel;

	[SerializeField]
	private GameObject _leavePanel;

	[SerializeField]
	private Image _timeIcon;

	[SerializeField]
	private Image _xpIcon;

	[SerializeField]
	private Text _placeInTop;

	[SerializeField]
	private Text _nickname;

	[SerializeField]
	private Text _xpValue;

	[SerializeField]
	private Text _time;

	[SerializeField]
	private Text _timeCaption;

	[SerializeField]
	private Text _mainCaption;

	public void _E000(_E775 _E000)
	{
		_placeInTopPanel.gameObject.SetActive(!_E000.Dead && !_E000.Leave);
		_placeInTop.text = _E000.PlaceInTop.ToString();
		_deadPanel.gameObject.SetActive(_E000.Dead);
		_leavePanel.gameObject.SetActive(_E000.Leave);
		_nickname.text = string.Format(_E914._E000(49138), _E000.Nickname, _E000.Level);
		_xpValue.text = _E000.ObtainedXp.ToString();
		_time.gameObject.SetActive(_E000.Dead || _E000.Leave);
		_timeIcon.gameObject.SetActive(_E000.Dead || _E000.Leave);
		_timeCaption.gameObject.SetActive(!_E000.GetOut);
		_time.text = _E000.Time;
		_mainCaption.gameObject.SetActive(_E000.Dead || _E000.Leave);
		_mainCaption.text = _E000.MainCaption;
		_xpValue.gameObject.SetActive(_E000.GetOut);
		_xpIcon.gameObject.SetActive(_E000.GetOut);
		_xpValue.text = _E000.ObtainedXp.ToString();
		base.gameObject.SetActive(value: true);
	}

	public void _E001()
	{
		base.gameObject.SetActive(value: false);
	}
}
