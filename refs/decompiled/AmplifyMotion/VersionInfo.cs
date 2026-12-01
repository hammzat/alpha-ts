using System;
using UnityEngine;

namespace AmplifyMotion;

[Serializable]
public class VersionInfo
{
	public const byte Major = 1;

	public const byte Minor = 8;

	public const byte Release = 1;

	private static string StageSuffix = _E914._E000(20382);

	private static string TrialSuffix = string.Empty;

	[SerializeField]
	private int m_major;

	[SerializeField]
	private int m_minor;

	[SerializeField]
	private int m_release;

	public int Number => m_major * 100 + m_minor * 10 + m_release;

	private VersionInfo()
	{
		m_major = 1;
		m_minor = 8;
		m_release = 1;
	}

	private VersionInfo(byte _E000, byte _E001, byte _E002)
	{
		m_major = _E000;
		m_minor = _E001;
		m_release = _E002;
	}

	public static string _E000()
	{
		return string.Format(_E914._E000(20358), (byte)1, (byte)8, (byte)1) + StageSuffix + TrialSuffix;
	}

	public override string ToString()
	{
		return string.Format(_E914._E000(20358), m_major, m_minor, m_release) + StageSuffix + TrialSuffix;
	}

	public static VersionInfo _E001()
	{
		return new VersionInfo(1, 8, 1);
	}

	public static bool _E002(VersionInfo _E000)
	{
		return _E000.m_major == 1 && _E000.m_minor == 8 && 1 == _E000.m_release;
	}
}
