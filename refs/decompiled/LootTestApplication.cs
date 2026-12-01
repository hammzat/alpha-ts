using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

public class LootTestApplication : ClientApplication
{
	[CompilerGenerated]
	private sealed class _E5E8 : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal _E619 _E000;

		internal Result<_E16C, InputTree> _E001;

		internal _E694 _E002;

		internal _E628 _E003;

		internal int _E004;

		internal IEnumerator<Item> _E005;

		internal Item _E006;

		internal GameObject _E007;

		internal int _E008;

		internal object _E009;

		internal LootTestApplication _E00A;

		private static _E8D8<_E6A1, _E6B4, double> _E00B;

		private static Func<KeyValuePair<string, ItemTemplate>, bool> _E00C;

		private static Func<KeyValuePair<string, ItemTemplate>, IEnumerable<ResourceKey>> _E00D;

		private static Func<ResourceKey, string> _E00E;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return _E009;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _E009;
			}
		}

		public bool MoveNext()
		{
			uint num = (uint)_E008;
			_E008 = -1;
			bool flag = false;
			switch (num)
			{
			case 0u:
				_E009 = ((ClientApplication)_E00A).Start();
				_E008 = 1;
				break;
			case 1u:
				this._E000 = _E619._E000(_E00A, _E001: false);
				_E009 = this._E000;
				_E008 = 2;
				break;
			case 2u:
				if (this._E000.Failed)
				{
					UnityEngine.Debug.LogError(_E914._E000(35742));
				}
				this._E001 = this._E000.Result;
				this._E002 = _E694._E001(_E00A.AsyncWorker, null, _E914._E000(7298));
				_E00A.Init(this._E001.Value0, this._E001.Value1, this._E002);
				this._E002._E25A(_E914._E000(34943), _E914._E000(34943), _E000);
				this._E003 = _E628._E000(_E00A._backEnd.Session);
				_E009 = this._E003;
				_E008 = 3;
				break;
			case 3u:
				if (this._E003.Failed)
				{
					UnityEngine.Debug.LogError(_E914._E000(34912));
				}
				_E049<_E25D>._E000(this._E003.Result);
				_E049<_E4E2>._E000(new _E4E2
				{
					UsePools = false
				});
				_E009 = _E14A.Manager._E06F(_E049<_E25D>.Instance.ItemTemplates.Where(_E001).SelectMany(_E002).Select(_E003)
					.ToArray());
				_E008 = 4;
				break;
			case 4u:
				_E004 = 0;
				_E005 = _E049<_E25D>.Instance.ItemTemplates._E000().GetEnumerator();
				num = 4294967293u;
				goto case 5u;
			case 5u:
				try
				{
					switch (num)
					{
					case 5u:
						_E007 = _E049<_E4E2>.Instance._E00D(_E006);
						_E007.transform.position = new Vector3(_E004 % 16, 0f, _E004 / 16);
						_E004++;
						break;
					}
					if (_E005.MoveNext())
					{
						_E006 = _E005.Current;
						_E009 = null;
						_E008 = 5;
						flag = true;
						break;
					}
				}
				finally
				{
					if (!flag && _E005 != null)
					{
						_E005.Dispose();
					}
				}
				_E008 = -1;
				goto default;
			default:
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public void Dispose()
		{
			uint num = (uint)_E008;
			_E008 = -1;
			switch (num)
			{
			case 5u:
				try
				{
					break;
				}
				finally
				{
					if (_E005 != null)
					{
						_E005.Dispose();
					}
				}
			case 0u:
			case 1u:
			case 2u:
			case 3u:
			case 4u:
				break;
			}
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		private static void _E000(Result<_E6A1, _E6B4, double> _E000)
		{
		}

		private static bool _E001(KeyValuePair<string, ItemTemplate> _E000)
		{
			return _E000.Value.Prefab != null;
		}

		private static IEnumerable<ResourceKey> _E002(KeyValuePair<string, ItemTemplate> _E000)
		{
			return _E000.Value.AllResources;
		}

		private static string _E003(ResourceKey _E000)
		{
			return _E000.path;
		}
	}

	protected override IEnumerator Start()
	{
		yield return base.Start();
		_E619 obj = _E619._E000(this, _E001: false);
		yield return obj;
		if (obj.Failed)
		{
			UnityEngine.Debug.LogError(_E914._E000(35742));
		}
		Result<_E16C, InputTree> result = obj.Result;
		_E694 obj2 = _E694._E001(AsyncWorker, null, _E914._E000(7298));
		Init(result.Value0, result.Value1, obj2);
		obj2._E25A(_E914._E000(34943), _E914._E000(34943), (_E8D8<_E6A1, _E6B4, double>)(object)_E5E8._E000);
		_E628 obj3 = _E628._E000(_backEnd.Session);
		yield return obj3;
		if (obj3.Failed)
		{
			UnityEngine.Debug.LogError(_E914._E000(34912));
		}
		_E049<_E25D>._E000(obj3.Result);
		_E4E2 obj4 = new _E4E2();
		obj4.UsePools = false;
		_E049<_E4E2>._E000(obj4);
		yield return _E14A.Manager._E06F(((IEnumerable<KeyValuePair<string, ItemTemplate>>)_E049<_E25D>.Instance.ItemTemplates).Where((Func<KeyValuePair<string, ItemTemplate>, bool>)_E5E8._E001).SelectMany((Func<KeyValuePair<string, ItemTemplate>, IEnumerable<ResourceKey>>)(object)_E5E8._E002).Select((Func<ResourceKey, string>)(object)_E5E8._E003)
			.ToArray());
		int num = 0;
		foreach (Item item in _E049<_E25D>.Instance.ItemTemplates._E000())
		{
			yield return null;
			GameObject gameObject = _E049<_E4E2>.Instance._E00D(item);
			gameObject.transform.position = new Vector3(num % 16, 0f, num / 16);
			num++;
		}
	}
}
