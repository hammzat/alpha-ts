using UnityEngine;

[ExecuteInEditMode]
public class LocalDustParticles : MonoBehaviour
{
	public LocalDustParticlesParent PurticlesParent;

	public int Count = 100;

	public Color ParticlesColor = Color.white;

	public float AlphaRandomness;

	public float SizeRandomness;

	public float SideSpeed;

	private Matrix4x4 _E000;

	private int _E001;

	private float _E002;

	private Color _E003;

	private float _E004;

	private float _E005;

	private void OnDrawGizmosSelected()
	{
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Color particlesColor = ParticlesColor;
		particlesColor.a *= 0.1f;
		Gizmos.color = particlesColor;
		Gizmos.DrawCube(new Vector3(0f, 0f, 0f), new Vector3(1f, 1f, 1f));
		particlesColor.a = 0.5f;
		Gizmos.color = particlesColor;
		Gizmos.DrawWireCube(new Vector3(0f, 0f, 0f), new Vector3(1f, 1f, 1f));
		if (!(PurticlesParent == null) && (_E000 != base.transform.localToWorldMatrix || _E001 != Count || _E002 != SideSpeed || _E003 != ParticlesColor || _E004 != AlphaRandomness || _E005 != SizeRandomness))
		{
			_E003 = ParticlesColor;
			_E002 = SideSpeed;
			_E001 = Count;
			_E000 = base.transform.localToWorldMatrix;
			_E004 = AlphaRandomness;
			_E005 = SizeRandomness;
			PurticlesParent._E001();
		}
	}

	private void OnEnable()
	{
	}
}
