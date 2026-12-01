using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

namespace EFT;

public class AnimatorRecorder : MonoBehaviour
{
	public enum EState
	{
		Idling,
		Recording,
		Replaying
	}

	[Serializable]
	public class AnimatorFrameRecord
	{
		private struct _E4EC
		{
			private delegate void _E4ED(Animator _E000);

			[CompilerGenerated]
			private sealed class _E4EE
			{
				internal int _E000;
			}

			[CompilerGenerated]
			private sealed class _E4EF
			{
				internal bool _E000;

				internal _E4EE _E001;

				internal void _E000(Animator _E000)
				{
					_E000.SetBool(_E001._E000, this._E000);
				}
			}

			[CompilerGenerated]
			private sealed class _E4F0
			{
				internal float _E000;

				internal _E4EE _E001;

				internal void _E000(Animator _E000)
				{
					_E000.SetFloat(_E001._E000, this._E000);
				}
			}

			[CompilerGenerated]
			private sealed class _E4F1
			{
				internal int _E000;

				internal _E4EE _E001;

				internal void _E000(Animator _E000)
				{
					_E000.SetInteger(_E001._E000, this._E000);
				}
			}

			private _E4ED m__E000;

			[CompilerGenerated]
			private static _E4ED m__E001;

			[CompilerGenerated]
			private static _E4ED m__E002;

			public _E4EC(Animator _E000, AnimatorControllerParameter _E001)
			{
				int nameHash = _E001.nameHash;
				if (_E000.IsParameterControlledByCurve(nameHash))
				{
					this.m__E000 = delegate
					{
					};
					return;
				}
				switch (_E001.type)
				{
				case AnimatorControllerParameterType.Bool:
				{
					bool value = _E000.GetBool(nameHash);
					this.m__E000 = delegate(Animator animator)
					{
						animator.SetBool(nameHash, value);
					};
					break;
				}
				case AnimatorControllerParameterType.Float:
				{
					float value2 = _E000.GetFloat(nameHash);
					this.m__E000 = delegate(Animator animator)
					{
						animator.SetFloat(nameHash, value2);
					};
					break;
				}
				case AnimatorControllerParameterType.Int:
				{
					int integer = _E000.GetInteger(nameHash);
					this.m__E000 = delegate(Animator animator)
					{
						animator.SetInteger(nameHash, integer);
					};
					break;
				}
				default:
					this.m__E000 = delegate
					{
					};
					break;
				}
			}

			public void _E000(Animator _E000)
			{
				this.m__E000(_E000);
			}

			[CompilerGenerated]
			private static void _E001(Animator _E000)
			{
			}

			[CompilerGenerated]
			private static void _E002(Animator _E000)
			{
			}
		}

		private _E4EC[] _frameParametersData;

		private Vector3 _position;

		private Quaternion _rotation;

		public AnimatorFrameRecord(Animator _E000)
		{
			_position = _E000.transform.position;
			_rotation = _E000.transform.rotation;
			AnimatorControllerParameter[] parameters = _E000.parameters;
			_frameParametersData = new _E4EC[parameters.Length];
			for (int i = 0; i < parameters.Length; i++)
			{
				AnimatorControllerParameter animatorControllerParameter = parameters[i];
				ref _E4EC reference = ref _frameParametersData[i];
				reference = new _E4EC(_E000, animatorControllerParameter);
			}
		}

		public void _E000(Animator _E000)
		{
			_E000.transform.position = _position;
			_E000.transform.rotation = _rotation;
			for (int i = 0; i < _frameParametersData.Length; i++)
			{
				_frameParametersData[i]._E000(_E000);
			}
		}
	}

	public List<AnimatorFrameRecord> AnimatorFrameRecords;

	public Animator ObservedAnimator;

	public Animator ReplayAnimator;

	public EState State;

	public int CurrentFrame;

	private void Start()
	{
		AnimatorFrameRecords = new List<AnimatorFrameRecord>(1000);
	}

	private void _E000()
	{
		AnimatorFrameRecord animatorFrameRecord = new AnimatorFrameRecord(ObservedAnimator);
		AnimatorFrameRecords.Add(animatorFrameRecord);
		long num = 0L;
		object graph = animatorFrameRecord;
		using Stream stream = new MemoryStream();
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		binaryFormatter.Serialize(stream, graph);
		num = stream.Length;
		Debug.Log(num);
		Debug.Break();
	}

	private void FixedUpdate()
	{
		if (State != EState.Idling)
		{
			if (State == EState.Recording)
			{
				_E000();
			}
			else if (State == EState.Replaying)
			{
				_E001();
			}
		}
	}

	private void _E001()
	{
		if (CurrentFrame < AnimatorFrameRecords.Count)
		{
			AnimatorFrameRecords[CurrentFrame]._E000(ReplayAnimator);
			CurrentFrame++;
		}
	}
}
