using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

public class PlayerSpawnPoint : MonoBehaviour
{
	public Color Color = new Color(0f, 1f, 0f, 1f);

	public float DelayToCanSpawnSec = 4f;

	public float DistToCanSpawn;

	private float m__E000;

	public bool PlayerSpawn;

	public EPlayerSide Side;

	[CompilerGenerated]
	private DateTime m__E001;

	public DateTime NextBornTime
	{
		[CompilerGenerated]
		get
		{
			return this.m__E001;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E001 = value;
		}
	}

	private void Awake()
	{
		this.m__E000 = DistToCanSpawn * DistToCanSpawn;
		NextBornTime = DateTime.Now;
	}

	public bool _E000(DateTime _E000, Vector3 _E001)
	{
		return NextBornTime <= _E000 && (_E001 - base.transform.position).sqrMagnitude > this.m__E000;
	}

	public void _E001(DateTime _E000)
	{
		NextBornTime = _E000 + TimeSpan.FromSeconds(DelayToCanSpawnSec);
	}

	public void OnDrawGizmosSelected()
	{
		Gizmos.DrawWireSphere(base.transform.position, DistToCanSpawn);
		Gizmos.matrix = base.transform.localToWorldMatrix;
		float num = 0.3f;
		Gizmos.DrawLine(Vector3.zero, Vector3.zero + Vector3.forward * 2f * num);
		Gizmos.DrawLine(Vector3.zero + Vector3.forward * 2f * num, Vector3.zero + (Vector3.forward * 1.5f * num + Vector3.left * 0.5f * num));
		Gizmos.DrawLine(Vector3.zero + Vector3.forward * 2f * num, Vector3.zero + (Vector3.forward * 1.5f * num + Vector3.right * 0.5f * num));
		Gizmos.color = Color;
		float num2 = 0.5f;
		Gizmos.DrawCube(Vector3.zero + Vector3.up * 2f, (Vector3.forward + Vector3.right) * num2);
		Gizmos.DrawCube(Vector3.zero, (Vector3.forward + Vector3.right) * num2);
		Vector3 vector = (Vector3.forward + Vector3.right) * num2 * 0.5f;
		Vector3 vector2 = (Vector3.forward + Vector3.left) * num2 * 0.5f;
		Vector3 vector3 = (Vector3.back + Vector3.right) * num2 * 0.5f;
		Vector3 vector4 = (Vector3.back + Vector3.left) * num2 * 0.5f;
		Vector3 vector5 = Vector3.up * 2f;
		Vector3 vector6 = Vector3.down * 0f;
		Gizmos.DrawLine(vector + vector5, vector + vector6);
		Gizmos.DrawLine(vector2 + vector5, vector2 + vector6);
		Gizmos.DrawLine(vector3 + vector5, vector3 + vector6);
		Gizmos.DrawLine(vector4 + vector5, vector4 + vector6);
	}
}
