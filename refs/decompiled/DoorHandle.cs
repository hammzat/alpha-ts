using System.Collections;
using UnityEngine;

[ExecuteInEditMode]
public class DoorHandle : MonoBehaviour
{
	public Quaternion OpenRotation;

	public Quaternion DefaultRotation;

	public AnimationCurve OpenAnimation;

	public AnimationCurve LockedAnimation;

	public bool pos;

	public Vector3 OpenPosition;

	public Vector3 DefaultPosition;

	public AudioClip[] DownSound;

	public AudioClip[] UpSound;

	private float m__E000;

	[ContextMenu("Open Position")]
	public void _E000()
	{
		base.transform.localRotation = Quaternion.Slerp(DefaultRotation, OpenRotation, 1f);
		if (pos)
		{
			base.transform.localPosition = Vector3.Lerp(DefaultPosition, OpenPosition, 1f);
		}
	}

	[ContextMenu("Default Position")]
	public void _E001()
	{
		base.transform.localRotation = Quaternion.Slerp(OpenRotation, DefaultRotation, 1f);
		if (pos)
		{
			base.transform.localPosition = Vector3.Lerp(OpenPosition, DefaultPosition, 1f);
		}
	}

	public void Awake()
	{
		if (pos)
		{
			base.transform.localPosition = DefaultPosition;
			base.transform.localRotation = DefaultRotation;
		}
	}

	public void _E002()
	{
		StartCoroutine(_E003());
	}

	public IEnumerator _E003()
	{
		if (DownSound != null && DownSound.Length > 0)
		{
			MonoBehaviourSingleton<BetterAudio>.Instance._E00B(base.transform.position, DownSound[Random.Range(0, DownSound.Length)], _E6C3._E00A(base.transform.position), BetterAudio.AudioSourceGroupType.Environment, 25, 0.8f);
		}
		bool flag = false;
		float num = 0f;
		do
		{
			num += Time.deltaTime;
			float t = OpenAnimation.Evaluate(num);
			base.transform.localRotation = Quaternion.Slerp(DefaultRotation, OpenRotation, t);
			if (pos)
			{
				base.transform.localPosition = Vector3.Lerp(DefaultPosition, OpenPosition, t);
			}
			if (UpSound.Length > 0 && !flag && num > OpenAnimation[OpenAnimation.length - 1].time / 2f)
			{
				MonoBehaviourSingleton<BetterAudio>.Instance._E00B(base.transform.position, UpSound[Random.Range(0, UpSound.Length)], _E6C3._E00A(base.transform.position), BetterAudio.AudioSourceGroupType.Environment, 25, 0.8f);
				flag = true;
			}
			yield return null;
		}
		while (num < OpenAnimation[OpenAnimation.length - 1].time);
	}
}
