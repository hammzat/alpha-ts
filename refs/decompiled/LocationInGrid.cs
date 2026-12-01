using System;

[Serializable]
[_E1CE]
public sealed class LocationInGrid
{
	public int x;

	public int y;

	public ItemRotation r;

	public LocationInGrid()
	{
	}

	public LocationInGrid(int _E000, int _E001, ItemRotation _E002)
	{
		x = _E000;
		y = _E001;
		r = _E002;
	}

	private bool _E000(LocationInGrid _E000)
	{
		return !object.ReferenceEquals(_E000, null) && x == _E000.x && y == _E000.y && r == _E000.r;
	}

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if (object.ReferenceEquals(this, obj))
		{
			return true;
		}
		return obj.GetType() == GetType() && _E000((LocationInGrid)obj);
	}

	public override int GetHashCode()
	{
		int num = x;
		num = num * 397 + y;
		return (int)(num * 397 + r);
	}

	public override string ToString()
	{
		return string.Concat(_E914._E000(51403), x, _E914._E000(51406), y, _E914._E000(51376), r, _E914._E000(7275));
	}

	public static bool operator ==(LocationInGrid from, LocationInGrid to)
	{
		if (object.ReferenceEquals(from, to))
		{
			return true;
		}
		if (object.ReferenceEquals(from, null) || object.ReferenceEquals(to, null))
		{
			return false;
		}
		return from.x == to.x && from.y == to.y && from.r == to.r;
	}

	public static bool operator !=(LocationInGrid from, LocationInGrid to)
	{
		return !(from == to);
	}
}
