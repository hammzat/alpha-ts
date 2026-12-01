using EFT;
using UnityEngine;
using UnityEngine.UI;

public class BotInfo : MonoBehaviour
{
	public Text Name;

	public Text Status;

	public Text Dist;

	public Text MainAction;

	private Text m__E000;

	private BotOwner m__E001;

	private Player m__E002;

	public void _E000(BotOwner _E000, Player _E001)
	{
		this.m__E001 = _E000;
		this.m__E002 = _E001;
		this.m__E000 = this._E001();
	}

	private Text _E001()
	{
		Text component = Object.Instantiate(Name.gameObject).GetComponent<Text>();
		component.transform.SetParent(Name.transform.parent, worldPositionStays: false);
		return component;
	}

	public bool _E002(BotOwner _E000)
	{
		return _E000 == this.m__E001;
	}

	public void _E003(bool _E000)
	{
		Vector3 vector = this.m__E002.transform.rotation * Vector3.forward;
		Vector3 to = this.m__E001.transform.position - this.m__E002.Position;
		float f = Vector3.Angle(vector, to);
		bool flag = Mathf.Abs(f) < 90f;
		base.gameObject.SetActive(flag);
		if (!flag)
		{
			return;
		}
		bool isAlive = this.m__E001.GetPlayer.HealthController.IsAlive;
		Name.text = this.m__E001.name;
		Status.text = ((!isAlive) ? _E914._E000(47360) : this.m__E001.BotState.ToString());
		MainAction.gameObject.SetActive(isAlive);
		if (_E000)
		{
			MainAction.text = this.m__E001.name;
			Player.FirearmController firearmController = this.m__E001.GetPlayer.HandsController as Player.FirearmController;
			bool flag2 = firearmController != null;
			this.m__E000.gameObject.SetActive(flag2);
			if (flag2)
			{
				int chamberAmmoCount = firearmController.Item.ChamberAmmoCount;
				int num = firearmController.Item._E008();
				this.m__E000.text = _E914._E000(47371) + chamberAmmoCount + _E914._E000(47601) + num;
			}
		}
		else if (this.m__E001 != null && this.m__E001.Memory != null)
		{
			MainAction.text = this.m__E001.Memory._E006();
		}
		Dist.text = (this.m__E001.transform.position - this.m__E002.transform.position).magnitude.ToString(_E914._E000(47611));
		Dist.gameObject.SetActive(isAlive);
		Vector3 position = _E6C3.Camera.WorldToScreenPoint(this.m__E001.transform.position);
		base.transform.position = position;
	}
}
