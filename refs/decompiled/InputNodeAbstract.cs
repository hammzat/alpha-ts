using System.Collections.Generic;
using UnityEngine;

public abstract class InputNodeAbstract : MonoBehaviour
{
	[SerializeField]
	protected List<InputNode> _children = new List<InputNode>();

	protected virtual void TranslateInput(List<ECommand> commands, ref float[] axes, ref ECursorResult shouldLockCursor)
	{
		for (int num = _children.Count - 1; num >= 0; num--)
		{
			InputNode inputNode = _children[num];
			if (inputNode == null)
			{
				_children.RemoveAt(num);
				num--;
			}
			else if (inputNode.enabled && inputNode.gameObject.activeSelf)
			{
				inputNode.TranslateInput(commands, ref axes, ref shouldLockCursor);
			}
		}
	}
}
