using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

public class ReplayRecorder : InputManager
{
	private new string m__E000;

	private new StringWriter m__E001;

	private bool m__E002;

	private new int _E003;

	[CompilerGenerated]
	private static Func<float, string> _E004;

	[CompilerGenerated]
	private static Func<ECommand, string> _E005;

	public static ReplayRecorder _E000(IEnumerable<GameSettings.KeyGroup> _E000, IEnumerable<GameSettings.AxisGroup> _E001, string _E002, StringWriter _E003)
	{
		GameObject gameObject = new GameObject(_E914._E000(11174));
		ReplayRecorder replayRecorder = gameObject.AddComponent<ReplayRecorder>();
		replayRecorder.Init(_E000, _E001);
		replayRecorder.m__E001 = _E003;
		replayRecorder.m__E000 = _E002;
		return replayRecorder;
	}

	protected override void FixedUpdate()
	{
		if (Input.GetKeyDown(KeyCode.F3) && !this.m__E002)
		{
			Debug.Log(_E914._E000(11144));
			this.m__E002 = true;
		}
		else if (Input.GetKeyDown(KeyCode.F4) && this.m__E002)
		{
			Debug.Log(_E914._E000(10366));
			this.m__E002 = false;
			this.m__E001.Flush();
			File.WriteAllText(this.m__E000, this.m__E001.ToString());
		}
		base.FixedUpdate();
	}

	protected override void DispatchInput(List<ECommand> commandsList, float[] axesList)
	{
		if (this.m__E002)
		{
			string text = string.Join(_E914._E000(24357), AxesList.Select((float _E000) => _E000.ToString()).ToArray());
			string text2 = string.Join(_E914._E000(24357), base.CommandsList.Select(delegate(ECommand _E000)
			{
				long num = (long)_E000;
				return num.ToString();
			}).ToArray());
			string value = text + ((base.CommandsList.Count <= 0) ? string.Empty : (_E914._E000(24357) + text2));
			this.m__E001.WriteLine(value);
			_E003++;
			base.DispatchInput(commandsList, axesList);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		this.m__E001.Flush();
		this.m__E001.Close();
	}

	[CompilerGenerated]
	private static string _E001(float _E000)
	{
		return _E000.ToString();
	}

	[CompilerGenerated]
	private static string _E002(ECommand _E000)
	{
		long num = (long)_E000;
		return num.ToString();
	}
}
