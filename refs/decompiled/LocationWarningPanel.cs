using System;
using UnityEngine;
using UnityEngine.UI;

public class LocationWarningPanel : MonoBehaviour
{
	[SerializeField]
	private Text _description;

	public void _E000(_E18C._E18D.LocationRules _E000)
	{
		base.gameObject.SetActive(!_E5BD.DisabledForNow);
		switch (_E000)
		{
		case _E18C._E18D.LocationRules.Normal:
		case _E18C._E18D.LocationRules.AvoidOwnPmc:
			_description.text = _E914._E000(85706)._E000();
			break;
		case _E18C._E18D.LocationRules.AvoidAllPmc:
			_description.text = _E914._E000(85677)._E000();
			break;
		default:
			throw new ArgumentOutOfRangeException(_E914._E000(85644), _E000, null);
		}
	}
}
