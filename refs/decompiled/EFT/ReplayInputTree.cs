using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT;

internal sealed class ReplayInputTree : InputNodeAbstract, _E228
{
	private struct _E22C
	{
		public List<ECommand> CommandsList;

		public float[] AxesList;
	}

	private _E22C[] m__E000;

	private bool m__E001;

	private int m__E002;

	[CompilerGenerated]
	private static Func<string, _E22C> m__E003;

	[CompilerGenerated]
	private static Func<string, ECommand> _E004;

	public static ReplayInputTree _E000(string _E000, TextReader _E001)
	{
		GameObject gameObject = new GameObject(_E914._E000(10348) + _E000);
		ReplayInputTree replayInputTree = gameObject.AddComponent<ReplayInputTree>();
		replayInputTree.m__E000 = ReplayInputTree._E001(_E001).Skip(1).Select(delegate(string text)
		{
			string[] source = text.Split(' ');
			return new _E22C
			{
				AxesList = source.Take(4).Select(float.Parse).ToArray(),
				CommandsList = (from s in source.Skip(4)
					select (ECommand)long.Parse(s)).ToList()
			};
		})
			.ToArray();
		return replayInputTree;
	}

	private static IEnumerable<string> _E001(TextReader _E000)
	{
		while (true)
		{
			string text2;
			string text = (text2 = _E000.ReadLine());
			if (text2 == null)
			{
				break;
			}
			yield return text;
		}
		_E000.Close();
	}

	private void FixedUpdate()
	{
		if (Input.GetKeyDown(KeyCode.F3) && !this.m__E001)
		{
			Debug.Log(_E914._E000(10329));
			this.m__E001 = true;
		}
		else if (Input.GetKeyDown(KeyCode.F4) && this.m__E001)
		{
			Debug.Log(_E914._E000(10314));
			this.m__E001 = false;
		}
		if (this.m__E001)
		{
			if (this.m__E002 < this.m__E000.Length)
			{
				_E22C obj = this.m__E000[this.m__E002];
				ECursorResult shouldLockCursor = ECursorResult.Ignore;
				TranslateInput(obj.CommandsList, ref obj.AxesList, ref shouldLockCursor);
			}
			this.m__E002++;
		}
	}

	public void Add(InputNode node)
	{
		_children.Add(node);
	}

	public void _E0BA(InputNode _E000)
	{
		_children.Remove(_E000);
	}

	public bool _E0BB(InputNode _E000)
	{
		return _children.Contains(_E000);
	}

	[CompilerGenerated]
	private static _E22C _E002(string _E000)
	{
		string[] source = _E000.Split(' ');
		return new _E22C
		{
			AxesList = source.Take(4).Select(float.Parse).ToArray(),
			CommandsList = (from s in source.Skip(4)
				select (ECommand)long.Parse(s)).ToList()
		};
	}

	[CompilerGenerated]
	private static ECommand _E003(string _E000)
	{
		return (ECommand)long.Parse(_E000);
	}
}
