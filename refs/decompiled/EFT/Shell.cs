using System;
using System.Runtime.CompilerServices;
using EFT.Ballistics;
using UnityEngine;

namespace EFT;

public class Shell : MonoBehaviour
{
	private ECaliber m__E000;

	[CompilerGenerated]
	private Action<Vector3, BaseBallistic.ESurfaceSound, ECaliber> _E001;

	public Action<Vector3, BaseBallistic.ESurfaceSound, ECaliber> CollisionAction
	{
		[CompilerGenerated]
		get
		{
			return _E001;
		}
		[CompilerGenerated]
		set
		{
			_E001 = value;
		}
	}

	public void _E000(ECaliber _E000)
	{
		this.m__E000 = _E000;
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (CollisionAction != null && !(collision.relativeVelocity.magnitude < 0.5f) && !(_E6C3._E00A(base.transform.position) > 30f))
		{
			BallisticCollider component = collision.gameObject.GetComponent<BallisticCollider>();
			if (component != null)
			{
				CollisionAction(base.transform.position, component._E086(base.transform.position), this.m__E000);
			}
			else
			{
				CollisionAction(base.transform.position, BaseBallistic.ESurfaceSound.Soil, this.m__E000);
			}
		}
	}
}
