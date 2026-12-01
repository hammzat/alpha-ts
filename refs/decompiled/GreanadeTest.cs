using UnityEngine;

public class GreanadeTest : MonoBehaviour
{
	public Transform Bot;

	public Transform Enemy;

	public float InitSpeed;

	public bool Straight;

	public float AddedHeight;

	private void Update()
	{
		Vector3 vector = Enemy.position - Bot.position;
		_E21C._E21D obj = _E21C._E000(vector, InitSpeed);
	}
}
