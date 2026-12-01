using UnityEngine;

public class CoverpointHolder
{
	public _E432 Pos;

	public _E432 Forw;

	public _E432 RayPos;

	public CoverpointHolder(Transform _E000, Vector3 _E001)
	{
		Pos = _E000.position;
		Forw = _E000.forward;
		RayPos = _E001;
	}
}
