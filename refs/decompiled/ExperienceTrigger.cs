using EFT;
using UnityEngine;

public class ExperienceTrigger : MonoBehaviour
{
	[SerializeField]
	private string _id;

	[SerializeField]
	private int _experience;

	private void OnTriggerEnter(Collider colliderPart)
	{
		BodyPartCollider component = colliderPart.GetComponent<BodyPartCollider>();
		if (!(component == null))
		{
			Player player = component.Health as Player;
			if (player != null)
			{
				player._E072(_id, _experience);
			}
			else
			{
				Debug.LogError(_E914._E000(10427));
			}
		}
	}
}
