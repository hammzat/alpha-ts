using UnityEngine;

public class PlayerAnimatorDebug : MonoBehaviour
{
	public KeyCodeAnimatorParameter[] Keys;

	private Animator _E000;

	private void Start()
	{
		_E000 = GetComponent<Animator>();
	}

	private void Update()
	{
		if (_E000 == null)
		{
			_E000 = GetComponent<Animator>();
			return;
		}
		KeyCodeAnimatorParameter[] keys = Keys;
		foreach (KeyCodeAnimatorParameter keyCodeAnimatorParameter in keys)
		{
			if (Input.GetKey(keyCodeAnimatorParameter.KeyCode))
			{
				_E000.SetBool(keyCodeAnimatorParameter.Parameter, value: true);
			}
			else
			{
				_E000.SetBool(keyCodeAnimatorParameter.Parameter, value: false);
			}
		}
	}
}
