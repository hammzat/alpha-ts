using System;
using UnityEngine;

namespace EFT;

public class PhraseSounds : MonoBehaviour
{
	public TagBank[] Scav1;

	public TagBank[] Scav2;

	public TagBank[] Scav3;

	public TagBank[] Scav4;

	public TagBank[] Scav5;

	public TagBank[] Scav6;

	public TagBank[] Bear1;

	public TagBank[] Usec1;

	[NonSerialized]
	private readonly int[] m__E000 = new int[5];

	public TagBank[] _E000(EPlayerSide _E000)
	{
		if (this.m__E000.Length <= (int)_E000)
		{
			Debug.LogWarningFormat(_E914._E000(39908), _E000, this.m__E000.Length, (int)_E000);
			return new TagBank[0];
		}
		int num = this.m__E000[(int)_E000];
		TagBank[] result = _E000 switch
		{
			EPlayerSide.Savage => (num % 4) switch
			{
				0 => Scav1, 
				1 => Scav2, 
				2 => Scav3, 
				3 => Scav4, 
				_ => Scav1, 
			}, 
			EPlayerSide.Bear => Bear1, 
			_ => Usec1, 
		};
		this.m__E000[(int)_E000]++;
		return result;
	}
}
