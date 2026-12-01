using UnityEngine;

namespace EFT;

public sealed class Sounds : ScriptableObject
{
	public SurfaceSet[] Sets;

	public SoundBank Gear;

	public SoundBank GearFast;

	public AudioClip TinnitusSound;
}
