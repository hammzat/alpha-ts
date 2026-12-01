using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class SpawnArea : MonoBehaviour
{
	[Serializable]
	public class SpawnAreaSettings
	{
		[HideInInspector]
		public string Id;

		[HideInInspector]
		public EPlayerSide[] Sides;

		[HideInInspector]
		public _E432 Position;

		[HideInInspector]
		public _E432 Center;

		[HideInInspector]
		public _E432 Size;

		public override string ToString()
		{
			return string.Format(_E914._E000(10764), Id, _E914._E000(10953) + string.Join(_E914._E000(26671), Sides.Select((EPlayerSide _E000) => _E000.ToString()).ToArray()) + _E914._E000(10959), Position._E000(), Center._E000(), Size._E000());
		}

		[CompilerGenerated]
		private static string _E000(EPlayerSide _E000)
		{
			return _E000.ToString();
		}
	}

	public SpawnAreaSettings Settings;
}
