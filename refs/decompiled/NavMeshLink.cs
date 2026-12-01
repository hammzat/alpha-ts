using EFT;
using UnityEngine;

public class NavMeshLink : MonoBehaviour
{
	public Door Door;

	public BotOwner Opening;

	public Vector3 Position;

	public void Start()
	{
		Position = base.transform.position;
	}
}
