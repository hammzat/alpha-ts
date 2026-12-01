using System;
using System.IO;

namespace EFT;

[Serializable]
public class ResourceKey
{
	public string path;

	public string rcid;

	public string _E000()
	{
		if (!string.IsNullOrEmpty(rcid))
		{
			return rcid;
		}
		if (string.IsNullOrEmpty(path))
		{
			return null;
		}
		string text = Path.GetDirectoryName(path);
		if (!string.IsNullOrEmpty(text))
		{
			text += _E914._E000(833);
		}
		return (text + Path.GetFileNameWithoutExtension(path)).ToLower();
	}

	public override bool Equals(object obj)
	{
		return obj is ResourceKey resourceKey && string.Equals(path, resourceKey.path) && ((string.IsNullOrEmpty(rcid) && string.IsNullOrEmpty(resourceKey.rcid)) || string.Equals(rcid, resourceKey.rcid));
	}

	public override int GetHashCode()
	{
		return ((path != null) ? path.GetHashCode() : 0) + ((rcid != null) ? rcid.GetHashCode() : 0);
	}

	public override string ToString()
	{
		return string.Format(_E914._E000(61337), GetType(), path, rcid);
	}
}
