using UnityEngine;

public class qb_Group : MonoBehaviour
{
	public string groupName;

	private bool m__E000;

	private bool m__E001;

	public void _E000(GameObject _E000)
	{
		_E000.transform.parent = base.transform;
	}

	public void _E001()
	{
		this.m__E000 = false;
	}

	public void _E002()
	{
		this.m__E000 = true;
	}

	public void _E003()
	{
		this.m__E001 = true;
	}

	public void _E004()
	{
		this.m__E001 = false;
	}

	public void _E005()
	{
		Object.DestroyImmediate(base.gameObject);
	}
}
