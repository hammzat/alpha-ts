using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT;

public abstract class AbstractGame : MonoBehaviour, _E1F1
{
	[CompilerGenerated]
	private GameStatus _E000;

	[CompilerGenerated]
	private int _E001;

	[CompilerGenerated]
	private float _E002;

	[CompilerGenerated]
	private float _E003;

	public GameStatus Status
	{
		[CompilerGenerated]
		get
		{
			return _E000;
		}
		[CompilerGenerated]
		protected set
		{
			_E000 = value;
		}
	}

	public int SessionTime
	{
		[CompilerGenerated]
		get
		{
			return _E001;
		}
		[CompilerGenerated]
		protected set
		{
			_E001 = value;
		}
	}

	public float StartTime
	{
		[CompilerGenerated]
		get
		{
			return _E002;
		}
		[CompilerGenerated]
		protected set
		{
			_E002 = value;
		}
	}

	public float EndTime
	{
		[CompilerGenerated]
		get
		{
			return _E003;
		}
		[CompilerGenerated]
		protected set
		{
			_E003 = value;
		}
	}

	public float PastTime
	{
		get
		{
			if (StartTime > 0f)
			{
				return (!(EndTime > 0f)) ? (Time.time - StartTime) : EndTime;
			}
			return 0f;
		}
	}
}
