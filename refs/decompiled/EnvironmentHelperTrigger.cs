using EFT;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class EnvironmentHelperTrigger : MonoBehaviour
{
	private Collider m__E000;

	public bool ChangeHarmonics = true;

	public float DefaultMaxDaylight = 1f;

	public float DefaultFadeTime = 1f;

	public Color DefaultIndorColor = new Color(0.013f, 0.013f, 0.013f, 0f);

	[Space(15f)]
	public float DefaultSSAOIntensity = 1.5f;

	private void Awake()
	{
		this.m__E000 = GetComponent<Collider>();
		this.m__E000.isTrigger = true;
		EnvironmentManager._E000 += _E000;
	}

	private void _E000()
	{
		base.gameObject.SetActive(value: false);
		EnvironmentManager._E000 -= _E000;
	}

	private void OnTriggerEnter(Collider other)
	{
		ClientPlayer component = other.GetComponent<ClientPlayer>();
		if (component == null)
		{
			PlayerOwner component2 = other.GetComponent<PlayerOwner>();
			if (component2 == null)
			{
				return;
			}
		}
		EnvironmentManager._E000(_E000: true, DefaultMaxDaylight, DefaultIndorColor, DefaultFadeTime, DefaultSSAOIntensity, ChangeHarmonics);
	}

	public void OnDrawGizmosSelected()
	{
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.color = new Color(0f, 0.2f, 0.4f, 0.5f);
		Gizmos.DrawCube(Vector3.zero, Vector3.one);
	}

	public void OnDrawGizmos()
	{
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.color = new Color(0f, 0.2f, 0.4f, 0.2f);
		Gizmos.DrawCube(Vector3.zero, Vector3.one);
	}

	public void OnDestroy()
	{
		if (base.gameObject.activeSelf)
		{
			EnvironmentManager._E000 -= _E000;
		}
	}
}
