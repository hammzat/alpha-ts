using UnityEngine;

public class WeaponCubeMapper : CubeMapper
{
	private new float _E000;

	protected override void Update()
	{
		float num = Vector3.Dot(-base.transform.up, -Vector3.up);
		Shader.SetGlobalFloat(_E914._E000(98122), num);
		Shader.SetGlobalFloat(_E914._E000(98105), num - _E000);
		_E000 = num;
		base.Update();
	}
}
