using System;
using System.IO;

namespace EFT.InventoryLogic;

[Serializable]
[_E1CE]
public class MapMarker : ICloneable
{
	[NonSerialized]
	public const int CharacterLimit = 75;

	public MapMarkerType Type;

	public int X;

	public int Y;

	public string Note;

	public MapMarker()
	{
	}

	public MapMarker(MapMarkerType _E000, int _E001, int _E002, string _E003)
	{
		Type = _E000;
		X = _E001;
		Y = _E002;
		Note = _E003;
	}

	public MapMarker(BinaryReader _E000)
	{
		X = _E000.ReadInt32();
		Y = _E000.ReadInt32();
		Note = _E000.ReadString();
	}

	public void _E000(MapMarker _E000)
	{
		Type = _E000.Type;
		X = _E000.X;
		Y = _E000.Y;
		Note = _E000.Note;
	}

	public void _E001(BinaryWriter _E000)
	{
		_E000.Write(X);
		_E000.Write(Y);
		_E000.Write(Note);
	}

	public object Clone()
	{
		return MemberwiseClone();
	}
}
