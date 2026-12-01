using System.Collections;
using System.Collections.Generic;
using EFT.Ballistics;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.UI;

public class BulletSimulator : MonoBehaviour
{
	private BallisticCalculator m__E000;

	private _E4DD m__E001;

	private Text m__E002;

	[Header("Ammo data")]
	public AmmoTemplate AmmoTemplate;

	public _E260 Ammo;

	[Header("Aiming data")]
	public float MaxDistance = 2000f;

	public float CurrentDistance = 10f;

	public float DistanceStep = 5f;

	[Header("Simulation data")]
	public float SimulationStep = 1E-05f;

	public float SimulationTime = 4f;

	public float MarkerScaleStep = 0.003f;

	private GameObject m__E003;

	private IEnumerator Start()
	{
		Ammo = new _E260(string.Empty, AmmoTemplate);
		yield return _E001();
		_E002();
		_E003();
		_E004();
		_E000();
		_E006();
	}

	private void _E000()
	{
		this.m__E003 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
		this.m__E003.transform.position = base.transform.position;
		this.m__E003.GetComponentInChildren<MeshRenderer>().material.color = Color.red;
	}

	private IEnumerator _E001()
	{
		_E041<_E16C> obj = _E14B._E000(base.StartCoroutine);
		yield return obj;
		if (!obj.Failed)
		{
			_E14A.Manager = obj.Result;
		}
	}

	private void _E002()
	{
		Canvas canvas = new GameObject(_E914._E000(63841)).AddComponent<Canvas>();
		canvas.renderMode = RenderMode.ScreenSpaceCamera;
		Text text = new GameObject(_E914._E000(63834)).AddComponent<Text>();
		text.transform.SetParent(canvas.transform);
		text.font = Resources.GetBuiltinResource<Font>(_E914._E000(63821));
		text.color = Color.green;
		text.horizontalOverflow = HorizontalWrapMode.Overflow;
		text.verticalOverflow = VerticalWrapMode.Overflow;
		text.rectTransform.anchorMin = new Vector2(0.7f, 0f);
		text.rectTransform.anchorMax = new Vector2(1f, 0.5f);
		text.rectTransform.offsetMax = Vector2.zero;
		text.rectTransform.offsetMin = Vector2.zero;
		this.m__E002 = text;
	}

	private void _E003()
	{
		this.m__E000 = BallisticCalculator._E000(base.gameObject, 0, _E005, null, null);
	}

	public void _E004()
	{
		Debug.Log(_E914._E000(63803));
		this.m__E001 = this.m__E000._E001(Ammo, base.transform.position, base.transform.forward);
		this.m__E000._E007(this.m__E001, SimulationTime, SimulationStep);
	}

	public void _E005(_E4DD _E000)
	{
		Debug.Log(_E914._E000(63782));
	}

	public void Update()
	{
		if (this.m__E001 != null)
		{
			_E007();
			_E009();
		}
	}

	private void _E006()
	{
		if (this.m__E001 == null)
		{
			this.m__E003.SetActive(value: false);
			return;
		}
		this.m__E003.SetActive(value: true);
		this.m__E003.transform.position = base.transform.position + base.transform.forward * CurrentDistance;
		List<Vector3> positionHistory = this.m__E001.PositionHistory;
		int i;
		for (i = 0; i < positionHistory.Count; i++)
		{
			Vector3 lhs = positionHistory[i];
			float num = Vector3.Dot(lhs, base.transform.forward);
			if (num > CurrentDistance)
			{
				break;
			}
		}
		if (i == 0)
		{
			this.m__E003.transform.position = positionHistory[i];
		}
		else if (i == positionHistory.Count)
		{
			this.m__E003.transform.position = positionHistory[positionHistory.Count - 1];
		}
		else
		{
			Vector3 lhs2 = positionHistory[i - 1];
			Vector3 lhs3 = positionHistory[i];
			float num2 = Vector3.Dot(lhs3, base.transform.forward) - Vector3.Dot(lhs2, base.transform.forward);
			float num3 = CurrentDistance - Vector3.Dot(lhs2, base.transform.forward);
			float num4 = num3 / num2;
			float num5 = num4 * (Vector3.Dot(lhs3, base.transform.up) - Vector3.Dot(lhs2, base.transform.up));
			this.m__E003.transform.position = new Vector3(base.transform.position.x, lhs2.y + num5, CurrentDistance);
		}
		float num6 = Vector3.Distance(this.m__E003.transform.position, base.transform.position) * MarkerScaleStep;
		this.m__E003.transform.localScale = num6 * Vector3.one;
	}

	private void _E007()
	{
		if (Input.GetKey(KeyCode.UpArrow))
		{
			_E008(Mathf.Min(CurrentDistance + DistanceStep, MaxDistance));
		}
		else if (Input.GetKey(KeyCode.DownArrow))
		{
			_E008(Mathf.Max(0f, CurrentDistance - DistanceStep));
		}
		else if (Input.GetKeyDown(KeyCode.Space))
		{
			_E004();
			_E006();
		}
	}

	private void _E008(float _E000)
	{
		CurrentDistance = _E000;
		_E006();
	}

	private void _E009()
	{
		this.m__E002.text = _E914._E000(63761) + (Vector3.Dot(this.m__E003.transform.position, base.transform.forward) - base.transform.position.z) + _E914._E000(63774) + (Vector3.Dot(this.m__E003.transform.position, base.transform.up) - base.transform.position.y) + _E914._E000(63754) + this.m__E003.transform.localScale.x;
	}

	public void OnDrawGizmos()
	{
		if (_E5BD.DisabledForNow)
		{
			return;
		}
		Gizmos.color = Color.magenta;
		if (this.m__E001 != null)
		{
			List<Vector3> positionHistory = this.m__E001.PositionHistory;
			for (int i = 1; i < positionHistory.Count; i++)
			{
				Gizmos.DrawLine(positionHistory[i - 1], positionHistory[i]);
			}
		}
	}
}
