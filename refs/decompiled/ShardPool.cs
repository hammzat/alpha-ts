using UnityEngine;

public class ShardPool : MonoBehaviour
{
	private static ShardPool m__E000;

	[SerializeField]
	[HideInInspector]
	private Shard[] shards;

	[SerializeField]
	private int maxPoolSize;

	private int m__E001;

	public static int ShardsUsed
	{
		get
		{
			_E000();
			return ShardPool.m__E000.m__E001;
		}
	}

	public bool IsPopulated => shards != null;

	public static Shard NextShard
	{
		get
		{
			_E000();
			if (ShardPool._E000)
			{
				return ShardPool.m__E000.shards[ShardPool.m__E000.m__E001++];
			}
			return null;
		}
	}

	private static bool _E000 => ShardPool.m__E000.m__E001 + 1 < ShardPool.m__E000.shards.Length;

	private void Awake()
	{
		ShardPool.m__E000 = this;
		_E002();
	}

	public static void _E000()
	{
		if (ShardPool.m__E000 == null)
		{
			_E001();
		}
		ShardPool.m__E000._E002();
	}

	private static void _E001()
	{
		ShardPool.m__E000 = Object.FindObjectOfType(typeof(ShardPool)) as ShardPool;
		if (!(ShardPool.m__E000 != null))
		{
			ShardPool.m__E000 = new GameObject(_E914._E000(91573)).AddComponent<ShardPool>();
		}
	}

	public void _E002()
	{
		if (IsPopulated && shards.Length == maxPoolSize)
		{
			return;
		}
		if (shards != null)
		{
			Shard[] array = shards;
			foreach (Component component in array)
			{
				Object.DestroyImmediate(component.gameObject);
			}
		}
		shards = new Shard[maxPoolSize];
		for (int j = 0; j < maxPoolSize; j++)
		{
			shards[j] = new GameObject(_E914._E000(91553)).AddComponent<Shard>();
			shards[j].transform.parent = base.transform;
		}
	}
}
