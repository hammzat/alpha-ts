using UnityEngine;

[RequireComponent(typeof(Collider))]
public class EnvironmentSwitcherTrigger : MonoBehaviour
{
	[Header("Синяя стрелка (ось Z) должна указывать наружу помещения")]
	[SerializeField]
	public float MaxDaylight = 1f;

	public bool ChangeHarmonics = true;

	public float FadeTime = 1f;

	public Color IndorColor = new Color(0.013f, 0.013f, 0.013f, 0f);

	[Space(15f)]
	public float SSAOIntensity = 1.5f;

	[HideInInspector]
	public float PreviousSsaoIntensity;

	[HideInInspector]
	public Camera PreviousCamera;

	private void Awake()
	{
		GetComponent<Collider>().isTrigger = true;
	}

	private void OnTriggerStay(Collider other)
	{
		if (!(other != EnvironmentManager.PlayerCollider))
		{
			Vector3 lhs = other.transform.position - base.transform.position;
			if (Vector3.Dot(lhs, base.transform.forward) > 0f)
			{
				EnvironmentManager._E000(_E000: false, 0f, IndorColor, FadeTime, SSAOIntensity, ChangeHarmonics);
			}
			else
			{
				EnvironmentManager._E000(_E000: true, MaxDaylight, IndorColor, FadeTime, SSAOIntensity, ChangeHarmonics);
			}
		}
	}

	public void OnDrawGizmosSelected()
	{
		Gizmos.matrix = base.transform.localToWorldMatrix;
		float num = 0.3f;
		Gizmos.color = Color.red;
		Gizmos.DrawLine(Vector3.zero, Vector3.zero + Vector3.forward * 2f * num);
		Gizmos.DrawLine(Vector3.zero + Vector3.forward * 2f * num, Vector3.zero + (Vector3.forward * 1.5f * num + Vector3.left * 0.5f * num));
		Gizmos.DrawLine(Vector3.zero + Vector3.forward * 2f * num, Vector3.zero + (Vector3.forward * 1.5f * num + Vector3.right * 0.5f * num));
		Gizmos.color = new Color(0f, 0.2f, 0.8f, 0.5f);
		Gizmos.DrawCube(Vector3.zero, Vector3.one);
	}

	public void OnDrawGizmos()
	{
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.color = new Color(0f, 0.2f, 0.8f, 0.2f);
		Gizmos.DrawCube(Vector3.zero, Vector3.one);
	}

	public void _E000()
	{
		if (!(WeatherController.Instance != null))
		{
			return;
		}
		WeatherController.Instance.TimeOfDayController.IndorAmbientColor = IndorColor;
		WeatherController.Instance.TimeOfDayController.MinOutdorAmbientValue = MaxDaylight;
		Debug.Log(_E914._E000(39013) + IndorColor);
		PreviousCamera = WeatherController.Instance.PlayerCamera;
		if (PreviousCamera != null)
		{
			SESSAO component = PreviousCamera.GetComponent<SESSAO>();
			if (component != null)
			{
				PreviousSsaoIntensity = component.occlusionIntensity;
				component.occlusionIntensity = SSAOIntensity;
				Debug.Log(_E914._E000(38977) + PreviousSsaoIntensity + _E914._E000(38991) + SSAOIntensity);
			}
		}
	}

	public void _E001()
	{
		if (!(WeatherController.Instance != null))
		{
			return;
		}
		WeatherController.Instance.TimeOfDayController.MinOutdorAmbientValue = 0f;
		if (PreviousCamera != null)
		{
			SESSAO component = PreviousCamera.GetComponent<SESSAO>();
			if (component != null)
			{
				component.occlusionIntensity = PreviousSsaoIntensity;
				Debug.Log(_E914._E000(38970) + PreviousSsaoIntensity);
			}
		}
	}
}
