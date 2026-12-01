using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class WeaponTestController : MonoBehaviour
{
	public Animator Animator;

	public bool Active;

	public float AmmoInChamber = 1f;

	public float AmmoInMag = 30f;

	public bool MagInWeapon = true;

	public bool Inventory;

	public float Idle = 1f;

	public bool Fire;

	public int FireModes = 2;

	private float FireMode;

	private int MagTypeOld;

	public int MagTypes = 3;

	private int MagTypeNew;

	private bool inv;

	public float IdleTime;

	public float IdleTimeMax = 30f;

	public float IdleRandomValue;

	public float IdleRandomMin;

	public float IdleRandomMax = 3f;

	public List<int> AltFireVars = new List<int>();

	public int CurrentAltFire;

	protected Dictionary<string, int> LayerIntDict = new Dictionary<string, int>();

	private void Start()
	{
		for (int i = 0; i < 10; i++)
		{
			try
			{
				string layerName = Animator.GetLayerName(i);
				if (string.IsNullOrEmpty(layerName))
				{
					break;
				}
				LayerIntDict.Add(layerName, i);
			}
			catch (Exception)
			{
			}
		}
	}

	private int _E000(string _E000)
	{
		int value = 0;
		LayerIntDict.TryGetValue(_E000, out value);
		return value;
	}

	private void OnEnable()
	{
		IdleTime = 0f;
	}

	public void _E001()
	{
		Debug.Log(_E914._E000(43159));
		StartCoroutine(_E012(_E914._E000(43143), 0.01f));
		Animator.SetFloat(_E914._E000(43378), Animator.GetFloat(_E914._E000(43378)) + 1f);
	}

	public void _E002()
	{
		Debug.Log(_E914._E000(43363));
		StartCoroutine(_E012(_E914._E000(43352), 0.01f));
		Animator.SetFloat(_E914._E000(43337), Animator.GetFloat(_E914._E000(43337)) - 1f);
	}

	public void _E003()
	{
		Debug.Log(_E914._E000(43323));
		StartCoroutine(_E012(_E914._E000(43300), 0.01f));
	}

	public void _E004()
	{
		Debug.Log(_E914._E000(43281));
		StartCoroutine(_E012(_E914._E000(43274), 0.01f));
		Animator.SetFloat(_E914._E000(43515), Animator.GetFloat(_E914._E000(43515)) - 1f);
	}

	public void _E005()
	{
		Debug.Log(_E914._E000(43489));
		StartCoroutine(_E012(_E914._E000(43482), 0.01f));
		Animator.SetFloat(_E914._E000(43337), Animator.GetFloat(_E914._E000(43337)) + 1f);
	}

	public void _E006()
	{
		Debug.Log(_E914._E000(43465));
		StartCoroutine(_E012(_E914._E000(43427), 0.1f));
		Animator.SetBool(_E914._E000(43439), value: true);
	}

	public void _E007()
	{
		Debug.Log(_E914._E000(43413));
		StartCoroutine(_E012(_E914._E000(43400), 0.1f));
		Animator.SetBool(_E914._E000(43439), value: false);
	}

	public void _E008()
	{
		Debug.Log(_E914._E000(44667));
		StartCoroutine(_E012(_E914._E000(44653), 0.01f));
		FireMode = ((int)FireMode + 1) % FireModes;
		Animator.SetFloat(_E914._E000(44632), FireMode);
	}

	public void _E009()
	{
		Debug.Log(_E914._E000(44615));
		StartCoroutine(_E012(_E914._E000(44597), 0.01f));
		Animator.SetFloat(_E914._E000(43515), 0f);
		Animator.SetBool(_E914._E000(44606), value: false);
	}

	public void _E00A()
	{
		Debug.Log(_E914._E000(44586));
		StartCoroutine(_E012(_E914._E000(44575), 0.01f));
		Animator.SetFloat(_E914._E000(43515), 10f);
		Animator.SetBool(_E914._E000(44606), value: true);
	}

	public void _E00B()
	{
		Debug.Log(_E914._E000(44545));
		StartCoroutine(_E012(_E914._E000(44787), 0.01f));
		Animator.SetBool(_E914._E000(44791), value: true);
	}

	public void _E00C()
	{
		Debug.Log(_E914._E000(44793));
		StartCoroutine(_E012(_E914._E000(44776), 0.01f));
		Animator.SetBool(_E914._E000(44791), value: false);
	}

	public void _E00D()
	{
		Debug.Log(_E914._E000(44753));
		StartCoroutine(_E012(_E914._E000(44745), 0.01f));
		Animator.SetBool(_E914._E000(44726), value: false);
	}

	public void _E00E()
	{
		Debug.Log(_E914._E000(44734));
		StartCoroutine(_E012(_E914._E000(44694), 0.01f));
		Animator.SetFloat(_E914._E000(43515), Animator.GetFloat(_E914._E000(43515)) + 1f);
	}

	public void _E00F()
	{
		Debug.Log(_E914._E000(44673));
		StartCoroutine(_E012(_E914._E000(44913), 0.01f));
		Animator.SetBool(_E914._E000(44926), value: false);
	}

	public void _E010()
	{
		Debug.Log(_E914._E000(44902));
		Animator.SetFloat(_E914._E000(43378), Animator.GetFloat(_E914._E000(43378)) - 1f);
	}

	public void _E011()
	{
		Debug.Log(_E914._E000(44887));
		Animator.SetFloat(_E914._E000(43378), 0f);
	}

	private IEnumerator _E012(string _E000, float _E001)
	{
		Animator.SetBool(_E000, value: true);
		yield return new WaitForSeconds(_E001);
		Animator.SetBool(_E000, value: false);
	}

	private void Update()
	{
		if (Animator.GetBool(_E914._E000(43439)))
		{
			Animator.SetLayerWeight(2, 1f);
		}
		else
		{
			Animator.SetLayerWeight(2, 0f);
		}
		if (!Animator.GetBool(_E914._E000(44791)))
		{
			Animator.SetLayerWeight(_E000(_E914._E000(44866)), 1f);
		}
		else
		{
			Animator.SetLayerWeight(_E000(_E914._E000(44866)), 0f);
		}
		bool flag = FireMode == 0f;
		bool flag2 = false;
		if ((!flag) ? Input.GetKeyDown(KeyCode.Mouse0) : Input.GetKey(KeyCode.Mouse0))
		{
			Animator.SetBool(_E914._E000(52571), value: true);
		}
		else
		{
			Animator.SetBool(_E914._E000(52571), value: false);
		}
		if (Input.GetKey(KeyCode.Keypad7))
		{
			Animator.SetBool(_E914._E000(44875), value: true);
		}
		else
		{
			Animator.SetBool(_E914._E000(44875), value: false);
		}
		if (Input.GetKey(KeyCode.Keypad8))
		{
			Animator.SetBool(_E914._E000(44854), value: true);
		}
		else
		{
			Animator.SetBool(_E914._E000(44854), value: false);
		}
		if (Input.GetKeyDown(KeyCode.P))
		{
			if (AmmoInChamber > 0f)
			{
				Animator.SetBool(_E914._E000(44726), value: true);
			}
		}
		else
		{
			Animator.SetBool(_E914._E000(44726), value: false);
		}
		if (Input.GetKeyDown(KeyCode.X))
		{
			_E008();
		}
		Animator.SetBool(_E914._E000(25833), Input.GetKeyDown(KeyCode.R));
		Animator.SetBool(_E914._E000(44832), Input.GetKeyDown(KeyCode.X));
		if (Input.GetKeyDown(KeyCode.Alpha2))
		{
			MagTypeNew = (MagTypeNew + 1) % MagTypes;
			Animator.SetInteger(_E914._E000(44817), MagTypeNew);
		}
		if (Input.GetKeyDown(KeyCode.Alpha1))
		{
			MagTypeOld = (MagTypeOld + 1) % MagTypes;
			Animator.SetInteger(_E914._E000(44830), MagTypeOld);
		}
		Animator.SetBool(_E914._E000(44811), Input.GetKeyDown(KeyCode.T));
		if (Input.GetKeyDown(KeyCode.Y))
		{
			Animator.SetBool(_E914._E000(45040), value: true);
		}
		else
		{
			Animator.SetBool(_E914._E000(45040), value: false);
		}
		Animator.SetBool(_E914._E000(45048), Input.GetKeyDown(KeyCode.L));
		Animator.SetBool(_E914._E000(45027), inv);
		if (Input.GetKeyDown(KeyCode.I))
		{
			inv = !inv;
		}
		Animator.SetBool(_E914._E000(45033), Input.GetKeyDown(KeyCode.B));
		Animator.SetBool(_E914._E000(45010), Input.GetKeyDown(KeyCode.V));
		if (Input.GetKey(KeyCode.Mouse1))
		{
			Debug.Log(_E914._E000(45016));
			CurrentAltFire++;
			if (CurrentAltFire < 0)
			{
				CurrentAltFire = 0;
			}
			if (CurrentAltFire >= AltFireVars.Count)
			{
				CurrentAltFire = 0;
			}
			if (AltFireVars.Count > 0)
			{
				Animator.SetBool(_E914._E000(52574), value: true);
				Animator.SetInteger(_E914._E000(52533), AltFireVars[CurrentAltFire]);
			}
		}
		else
		{
			Animator.SetBool(_E914._E000(52574), value: false);
		}
		AnimatorStateInfo currentAnimatorStateInfo = Animator.GetCurrentAnimatorStateInfo(1);
		IdleTime += Time.deltaTime;
		if (!currentAnimatorStateInfo.IsName(_E914._E000(44993)))
		{
			IdleTime = 0f;
		}
		if (IdleTime > IdleTimeMax)
		{
			IdleTime = 0f;
			IdleRandomValue = Mathf.RoundToInt(UnityEngine.Random.Range(IdleRandomMin, IdleRandomMax + 1f));
			Animator.SetFloat(_E914._E000(52550), IdleRandomValue);
			Animator.SetTrigger(_E914._E000(52558));
		}
		Animator.SetBool(_E914._E000(44996), (int)Animator.GetFloat(_E914._E000(43515)) >= Animator.GetInteger(_E914._E000(45004)));
		if (Math.Abs(Input.mouseScrollDelta.y) > float.Epsilon)
		{
			Animator.SetBool(_E914._E000(52522), !Animator.GetBool(_E914._E000(52522)));
		}
	}
}
