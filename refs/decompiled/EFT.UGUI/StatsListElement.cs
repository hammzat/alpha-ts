using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class StatsListElement : MonoBehaviour
{
	[SerializeField]
	private Text _caption;

	[SerializeField]
	private Text _statFieldId;

	[SerializeField]
	private Text _xp;

	[SerializeField]
	private Text _value;

	[SerializeField]
	private Image _xpIcon;

	public void _E000(Profile._E514._E515 _E000)
	{
		switch (_E000.Type)
		{
		case Profile._E514.StatType.DateTime:
			_E002(_E794._E001._E002(_E000.Caption), null, _E000.Value.ToString());
			break;
		case Profile._E514.StatType.Date:
			_E002(_E794._E001._E002(_E000.Caption), null, _E000.Value.ToString());
			break;
		case Profile._E514.StatType.Experience:
			_E002(_E794._E001._E002(_E000.Caption), _E000.Value.ToString(), null);
			break;
		default:
			_E002(_E794._E001._E002(_E000.Caption), null, _E000.Value.ToString());
			break;
		}
	}

	public void _E001(string _E000)
	{
		_caption.gameObject.SetActive(value: true);
		_caption.text = _E000;
		Image component = GetComponent<Image>();
		if (component != null)
		{
			component.color = Color.black;
		}
		base.gameObject.SetActive(value: true);
	}

	public void _E002(string _E000, string _E001, string _E002)
	{
		_statFieldId.gameObject.SetActive(value: true);
		_statFieldId.text = _E000;
		if (!string.IsNullOrEmpty(_E001))
		{
			_xp.gameObject.SetActive(value: true);
			_xp.text = _E001;
			_xpIcon.gameObject.SetActive(value: true);
		}
		if (!string.IsNullOrEmpty(_E002))
		{
			_value.gameObject.SetActive(value: true);
			_value.text = _E002;
		}
		Image component = GetComponent<Image>();
		if (component != null)
		{
			component.color = new Color(0.0627451f, 0.0627451f, 0.0627451f, 1f);
		}
		base.gameObject.SetActive(value: true);
	}
}
