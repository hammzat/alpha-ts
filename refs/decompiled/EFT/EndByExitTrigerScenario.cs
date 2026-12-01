using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace EFT;

public class EndByExitTrigerScenario : MonoBehaviour
{
	public interface _E216 : _E1F1
	{
		void _E0B7(string _E000, ExitStatus _E001);
	}

	public interface _E217
	{
		void _E068(string _E000, float _E001);

		void _E069(string _E000);
	}

	private _E216 m__E000;

	private _E217 m__E001;

	private float m__E002;

	private float m__E003;

	private ExitTrigger[] _E004;

	private readonly Dictionary<string, float> _E005 = new Dictionary<string, float>();

	public static EndByExitTrigerScenario _E000(_E216 _E000, float _E001 = 10f, float _E002 = 40f)
	{
		EndByExitTrigerScenario endByExitTrigerScenario = _E000.gameObject.AddComponent<EndByExitTrigerScenario>();
		endByExitTrigerScenario.m__E000 = _E000;
		endByExitTrigerScenario.m__E002 = _E001;
		endByExitTrigerScenario.m__E003 = _E002;
		return endByExitTrigerScenario;
	}

	public void _E001(_E217 _E000)
	{
		this.m__E001 = _E000;
		_E004 = Object.FindObjectsOfType<ExitTrigger>();
		ExitTrigger[] array = _E004;
		foreach (ExitTrigger exitTrigger in array)
		{
			exitTrigger.OnExitTriggerEntered = _E002;
			exitTrigger.OnExitTriggerExit = _E003;
		}
	}

	private void _E002(Player _E000)
	{
		if (this.m__E000.Status == GameStatus.Started)
		{
			string profileId = _E000.ProfileId;
			if (!_E005.ContainsKey(profileId))
			{
				_E005.Add(profileId, this.m__E000.PastTime);
				this.m__E001._E068(profileId, this.m__E002);
			}
		}
	}

	private void _E003(Player _E000)
	{
		if (this.m__E000.Status == GameStatus.Started)
		{
			string profileId = _E000.ProfileId;
			if (_E005.ContainsKey(profileId))
			{
				_E005.Remove(profileId);
				this.m__E001._E069(profileId);
			}
		}
	}

	private void Update()
	{
		int num = 0;
		while (num < _E005.Count)
		{
			KeyValuePair<string, float> keyValuePair = _E005.ElementAt(num);
			float num2 = this.m__E000.PastTime - keyValuePair.Value;
			if (num2 >= this.m__E002)
			{
				_E005.Remove(keyValuePair.Key);
				ExitStatus exitStatus = ((!(this.m__E000.PastTime > this.m__E003)) ? ExitStatus.Runner : ExitStatus.Survived);
				this.m__E000._E0B7(keyValuePair.Key, exitStatus);
			}
			else
			{
				num++;
			}
		}
	}
}
