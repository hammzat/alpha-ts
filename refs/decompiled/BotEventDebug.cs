using UnityEngine;

public class BotEventDebug : MonoBehaviour
{
	public float Power = 10f;

	public void _E000()
	{
		_E049<_E209>.Instance?._E000(null, base.transform.position, Power, SoundType.danger);
	}

	public void OnDrawGizmosSelected()
	{
		Gizmos.DrawWireSphere(base.transform.position, Power);
	}
}
