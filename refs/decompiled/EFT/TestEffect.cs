using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace EFT;

public class TestEffect : MonoBehaviour
{
	public static EHealthWorkingState State;

	public _E494 PlayerHealth;

	public Transform AreasParent;

	public Transform ButtonParent;

	public Transform ShootArea;

	public Transform BloodlossArea;

	public Transform BreackPartArea;

	public Transform ContusionArea;

	public Transform ShootOnArmorArea;

	public Transform SandInEyeArea;

	public Transform DisorientArea;

	public Transform StunArea;

	public Transform FlashArea;

	public Transform HydraTionArea;

	public Transform EnergyArea;

	public Transform HydrationSettings;

	public Transform EnergySettings;

	public Transform ToxicationArea;

	public Transform RadiationArea;

	public Transform HealingArea;

	public Transform CureBreackPartArea;

	public GameObject _currentEffectsText;

	public GameObject _destroyebleEffectsText;

	public GameObject _innerEffectsText;

	public GameObject Hydration;

	public GameObject Energy;

	public GameObject Head;

	public GameObject Breast;

	public GameObject Stomatch;

	public GameObject RightHand;

	public GameObject LeftHand;

	public GameObject RightLeg;

	public GameObject LeftLeg;

	public GameObject UseSpeed;

	public GameObject LootSpeed;

	public GameObject Precision;

	public GameObject WeaponGetSpeed;

	public GameObject ReloadSpeed;

	public GameObject Sense;

	public GameObject WalkSpeed;

	public GameObject WorkingState;

	public Slider _bloodlossHeadSlider;

	public Slider _dehydrationSlider;

	public Slider _exhaustionSlider;

	public Slider _breackPartSlider;

	[HideInInspector]
	public Dictionary<_E476, float> _bloodlossEffectsDict = new Dictionary<_E476, float>();

	[HideInInspector]
	public Dictionary<EBodyPart, Slider> _bodyPartSlidersDict = new Dictionary<EBodyPart, Slider>();

	private Dictionary<EBodyPart, List<_E476>> m__E000;

	[CompilerGenerated]
	private static Dictionary<string, int> m__E001;

	[CompilerGenerated]
	private static Dictionary<string, int> m__E002;

	[CompilerGenerated]
	private static Dictionary<string, int> m__E003;

	public float _E000()
	{
		return _bloodlossHeadSlider.normalizedValue;
	}

	public float _E001()
	{
		return _dehydrationSlider.normalizedValue;
	}

	public float _E002()
	{
		return _exhaustionSlider.normalizedValue;
	}

	public float _E003()
	{
		return _breackPartSlider.normalizedValue;
	}

	private void Start()
	{
		Player player = null;
		ClientPlayer[] source = UnityEngine.Object.FindObjectsOfType<ClientPlayer>();
		player = source.FirstOrDefault();
		if (player != null)
		{
			PlayerHealth = player.HealthController;
		}
		else
		{
			PlayerHealth = _E493._E002(null, new _E48D(), new _E51A(EPlayerSide.Savage)) as _E45F;
		}
		_bodyPartSlidersDict.Add(EBodyPart.Head, _bloodlossHeadSlider);
	}

	private void OnEnable()
	{
		Player player = null;
		Player[] array = UnityEngine.Object.FindObjectsOfType<Player>();
		Player[] array2 = array;
		foreach (Player player2 in array2)
		{
			if (player2.GetComponent<BotOwner>() == null)
			{
				player = player2;
			}
		}
		if (player != null)
		{
			PlayerHealth = player.HealthController as _E45F;
		}
	}

	public void _E004(Transform _E000)
	{
		Transform[] array = new Transform[AreasParent.childCount];
		for (int i = 0; i < AreasParent.childCount; i++)
		{
			array[i] = AreasParent.GetChild(i);
		}
		Transform[] array2 = array;
		foreach (Transform transform in array2)
		{
			if (transform != _E000 && transform != ButtonParent)
			{
				transform.gameObject.SetActive(value: false);
			}
		}
	}

	public void _E005()
	{
		Text[] componentsInChildren = ShootArea.GetComponentsInChildren<Text>();
		List<string> list = new List<string>();
		EBodyPart eBodyPart = EBodyPart.Head;
		Text[] array = componentsInChildren;
		foreach (Text text in array)
		{
			if (text.transform.parent.GetComponent<Toggle>() != null && text.transform.parent.GetComponent<Toggle>().isOn)
			{
				list.Add(text.text);
			}
		}
		foreach (string item in list)
		{
			string text2 = item;
			if (text2 != null)
			{
				if (TestEffect.m__E001 == null)
				{
					Dictionary<string, int> dictionary = new Dictionary<string, int>(7);
					dictionary.Add(_E914._E000(57413), 0);
					dictionary.Add(_E914._E000(57416), 1);
					dictionary.Add(_E914._E000(57393), 2);
					dictionary.Add(_E914._E000(57400), 3);
					dictionary.Add(_E914._E000(57382), 4);
					dictionary.Add(_E914._E000(57363), 5);
					dictionary.Add(_E914._E000(57370), 6);
					TestEffect.m__E001 = dictionary;
				}
				if (TestEffect.m__E001.TryGetValue(text2, out var value))
				{
					switch (value)
					{
					case 0:
						eBodyPart = EBodyPart.Head;
						break;
					case 1:
						eBodyPart = EBodyPart.Chest;
						break;
					case 2:
						eBodyPart = EBodyPart.Stomach;
						break;
					case 3:
						eBodyPart = EBodyPart.LeftArm;
						break;
					case 4:
						eBodyPart = EBodyPart.RightArm;
						break;
					case 5:
						eBodyPart = EBodyPart.LeftLeg;
						break;
					case 6:
						eBodyPart = EBodyPart.RightLeg;
						break;
					}
				}
			}
			int num = 0;
			try
			{
				num = int.Parse(ShootArea.GetComponentInChildren<InputField>().text);
			}
			catch (Exception)
			{
				Debug.Log(_E914._E000(57344));
			}
			PlayerHealth._E1B6(eBodyPart, num);
		}
	}

	public void _E006()
	{
		Text[] componentsInChildren = BloodlossArea.GetComponentsInChildren<Text>();
		List<string> list = new List<string>();
		Text[] array = componentsInChildren;
		foreach (Text text in array)
		{
			if (text.transform.parent.GetComponent<Toggle>() != null && text.transform.parent.GetComponent<Toggle>().isOn)
			{
				list.Add(text.text);
			}
		}
	}

	public void _E007()
	{
		Text[] componentsInChildren = BreackPartArea.GetComponentsInChildren<Text>();
		string text = string.Empty;
		EBodyPart eBodyPart = EBodyPart.LeftArm;
		Text[] array = componentsInChildren;
		foreach (Text text2 in array)
		{
			if (text2.transform.parent.GetComponent<Toggle>() != null && text2.transform.parent.GetComponent<Toggle>().isOn)
			{
				text = text2.text;
			}
		}
		string text3 = text;
		if (text3 == null)
		{
			return;
		}
		if (TestEffect.m__E002 == null)
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>(4);
			dictionary.Add(_E914._E000(57400), 0);
			dictionary.Add(_E914._E000(57382), 1);
			dictionary.Add(_E914._E000(57363), 2);
			dictionary.Add(_E914._E000(57370), 3);
			TestEffect.m__E002 = dictionary;
		}
		if (TestEffect.m__E002.TryGetValue(text3, out var value))
		{
			switch (value)
			{
			case 0:
				eBodyPart = EBodyPart.LeftArm;
				PlayerHealth._E1B8(eBodyPart, 0f);
				break;
			case 1:
				eBodyPart = EBodyPart.RightArm;
				PlayerHealth._E1B8(eBodyPart, 0f);
				break;
			case 2:
				eBodyPart = EBodyPart.LeftLeg;
				PlayerHealth._E1B8(eBodyPart, 0f);
				break;
			case 3:
				eBodyPart = EBodyPart.RightLeg;
				PlayerHealth._E1B8(eBodyPart, 0f);
				break;
			}
		}
	}

	public void _E008()
	{
		int num = 0;
		try
		{
			num = int.Parse(ContusionArea.GetComponentInChildren<InputField>().text);
		}
		catch (Exception)
		{
			Debug.Log(_E914._E000(57593));
		}
		Debug.Log(PlayerHealth.DamageCoeff);
		PlayerHealth._E1BB(0f, num);
	}

	public void _E009()
	{
	}

	public void _E00A()
	{
		int num = 0;
		try
		{
			num = int.Parse(ShootOnArmorArea.GetComponentInChildren<InputField>().text);
		}
		catch (Exception)
		{
			Debug.Log(_E914._E000(57344));
		}
		PlayerHealth._E1BE(num);
	}

	public void _E00B()
	{
		int num = 0;
		try
		{
			num = int.Parse(SandInEyeArea.GetComponentInChildren<InputField>().text);
		}
		catch (Exception)
		{
			Debug.Log(_E914._E000(57593));
		}
		PlayerHealth._E1B9(num);
	}

	public void _E00C()
	{
		int num = 0;
		try
		{
			num = int.Parse(DisorientArea.GetComponentInChildren<InputField>().text);
		}
		catch (Exception)
		{
			Debug.Log(_E914._E000(57593));
		}
		PlayerHealth._E1BA(num);
	}

	public void _E00D()
	{
		int num = 0;
		try
		{
			num = int.Parse(StunArea.GetComponentInChildren<InputField>().text);
		}
		catch (Exception)
		{
			Debug.Log(_E914._E000(57593));
		}
		PlayerHealth._E1BC(num);
	}

	public void _E00E()
	{
		int num = 0;
		try
		{
			num = int.Parse(FlashArea.GetComponentInChildren<InputField>().text);
		}
		catch (Exception)
		{
			Debug.Log(_E914._E000(57593));
		}
		PlayerHealth._E1BD(num);
	}

	public void _E00F()
	{
		if (ToxicationArea.GetComponentInChildren<Toggle>().isOn)
		{
			PlayerHealth._E1C0(0f);
		}
	}

	public void _E010()
	{
		if (RadiationArea.GetComponentInChildren<Toggle>().isOn)
		{
			PlayerHealth._E1C1(0f);
		}
	}

	public void _E011()
	{
		if (HydraTionArea.GetComponentInChildren<Toggle>().isOn)
		{
			PlayerHealth._E1C5(-100f);
		}
		else
		{
			PlayerHealth._E1C5(100f);
		}
	}

	public void _E012()
	{
	}

	public void _E013()
	{
	}

	public void _E014()
	{
		PlayerHealth.Serialize();
	}

	public void _E015()
	{
		_E016();
		StreamReader streamReader = new StreamReader(_E914._E000(57580));
		PlayerHealth = new _E067(new _E094())._E035<_E45F>(streamReader.ReadToEnd());
	}

	private EHealthWorkingState _E016()
	{
		string text = string.Empty;
		Text[] componentsInChildren = WorkingState.GetComponentsInChildren<Text>();
		Text[] array = componentsInChildren;
		foreach (Text text2 in array)
		{
			if (text2.transform.parent.GetComponent<Toggle>() != null && text2.transform.parent.GetComponent<Toggle>().isOn)
			{
				text = text2.text.ToString();
			}
		}
		string text3 = text;
		if (text3 != null)
		{
			if (TestEffect.m__E003 == null)
			{
				Dictionary<string, int> dictionary = new Dictionary<string, int>(2);
				dictionary.Add(_E914._E000(57536), 0);
				dictionary.Add(_E914._E000(57545), 1);
				TestEffect.m__E003 = dictionary;
			}
			if (TestEffect.m__E003.TryGetValue(text3, out var value))
			{
				switch (value)
				{
				case 0:
					State = EHealthWorkingState.Online;
					break;
				case 1:
					State = EHealthWorkingState.Offline;
					break;
				}
			}
		}
		return State;
	}

	private void Update()
	{
	}
}
