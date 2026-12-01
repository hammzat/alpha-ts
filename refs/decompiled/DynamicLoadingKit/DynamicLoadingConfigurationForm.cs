using UnityEngine;

namespace DynamicLoadingKit;

public class DynamicLoadingConfigurationForm : MonoBehaviour
{
	[SerializeField]
	private Transform player;

	[SerializeField]
	private WorldGrid worldGrid;

	[SerializeField]
	private int innerRows = 1;

	[SerializeField]
	private int innerColumns = 1;

	[SerializeField]
	private int outerRingWidth = 1;

	[SerializeField]
	private bool isHorizontalAxisEndless;

	[SerializeField]
	private bool isVerticalAxisEndless;

	[SerializeField]
	private bool usePositionOfThisGameObjectAsOrigin = true;

	[SerializeField]
	private bool useDynamicBoundaries = true;

	[SerializeField]
	private Vector3 originOfWorld;

	private bool _E000 = true;

	public bool IsHorizontalAxisEndless
	{
		get
		{
			return isHorizontalAxisEndless;
		}
		set
		{
			if (_E000)
			{
				isHorizontalAxisEndless = value;
			}
		}
	}

	public bool IsVerticalAxisEndless
	{
		get
		{
			return isVerticalAxisEndless;
		}
		set
		{
			if (_E000)
			{
				isVerticalAxisEndless = value;
			}
		}
	}

	public int InnerRows
	{
		get
		{
			return innerRows;
		}
		set
		{
			if (_E000)
			{
				innerRows = value;
			}
		}
	}

	public int InnerColumns
	{
		get
		{
			return innerColumns;
		}
		set
		{
			if (_E000)
			{
				innerColumns = value;
			}
		}
	}

	public int OuterRingWidth
	{
		get
		{
			return outerRingWidth;
		}
		set
		{
			if (_E000)
			{
				outerRingWidth = value;
			}
		}
	}

	public Transform Player
	{
		get
		{
			return player;
		}
		set
		{
			if (_E000)
			{
				player = value;
			}
		}
	}

	public Vector3 WorldOrigin
	{
		get
		{
			return originOfWorld;
		}
		set
		{
			if (_E000)
			{
				originOfWorld = value;
			}
		}
	}

	public bool UseDynamicBoundaries
	{
		get
		{
			return useDynamicBoundaries;
		}
		set
		{
			if (_E000)
			{
				useDynamicBoundaries = value;
			}
		}
	}

	public WorldGrid World_Grid
	{
		get
		{
			return worldGrid;
		}
		set
		{
			if (_E000)
			{
				worldGrid = value;
			}
		}
	}

	public bool UsePositionOfThisGameObjectAsOrigin
	{
		get
		{
			return usePositionOfThisGameObjectAsOrigin;
		}
		set
		{
			if (_E000)
			{
				usePositionOfThisGameObjectAsOrigin = value;
			}
		}
	}
}
