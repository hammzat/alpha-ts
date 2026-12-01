using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;
using UnityEngine.UI;

public class DressRoomScreen : UIElement
{
	[CompilerGenerated]
	private sealed class _E642
	{
		private sealed class _E643
		{
			private sealed class _E644
			{
				internal EBodyModelPart _E000;

				internal _E642 _E001;

				internal _E643 _E002;

				internal void _E000(ResourceKey _E000)
				{
					_E001._E000.Customization[this._E000] = _E000;
					_E002._E000._E003(new KeyValuePair<EBodyModelPart, ResourceKey>(this._E000, _E000), (this._E000 != EBodyModelPart.Hands) ? _E002._E000.SkeletonRootJoint : _E002._E000.SkeletonHands);
				}
			}

			internal PlayerBody _E000;

			internal _E642 _E001;

			internal void _E000(EBodyModelPart _E000, DressItemPanel _E001)
			{
				_E642 obj = this._E001;
				_E001._E000(_E000, this._E001._E000.Customization[_E000], delegate(ResourceKey value)
				{
					obj._E000.Customization[_E000] = value;
					this._E000._E003(new KeyValuePair<EBodyModelPart, ResourceKey>(_E000, value), (_E000 != EBodyModelPart.Hands) ? this._E000.SkeletonRootJoint : this._E000.SkeletonHands);
				});
			}
		}

		internal Profile _E000;

		internal DressRoomScreen _E001;

		internal void _E000()
		{
			this._E001._playerModelView._E000(this._E000, delegate
			{
				GameObject modelGameObject = this._E001._playerModelView.ModelGameObject;
				modelGameObject.transform.SetParent(this._E001._modelParent, worldPositionStays: false);
				modelGameObject.transform.localPosition = new Vector3(0f, -1f, 0f);
				modelGameObject.transform.localRotation = new Quaternion(0f, 180f, 0f, 0f);
				PlayerBody component = modelGameObject.GetComponent<PlayerBody>();
				this._E001.UI._E006(BodyParts.Keys, this._E001._dressItemPanelTemplate, this._E001._panelsContainer, delegate(EBodyModelPart _E000, DressItemPanel _E001)
				{
					_E642 obj = this;
					_E001._E000(_E000, this._E000.Customization[_E000], delegate(ResourceKey value)
					{
						obj._E000.Customization[_E000] = value;
						component._E003(new KeyValuePair<EBodyModelPart, ResourceKey>(_E000, value), (_E000 != EBodyModelPart.Hands) ? component.SkeletonRootJoint : component.SkeletonHands);
					});
				});
			});
			this._E001.UI._E000(this._E001._playerModelView);
		}

		internal void _E001()
		{
			GameObject modelGameObject = this._E001._playerModelView.ModelGameObject;
			modelGameObject.transform.SetParent(this._E001._modelParent, worldPositionStays: false);
			modelGameObject.transform.localPosition = new Vector3(0f, -1f, 0f);
			modelGameObject.transform.localRotation = new Quaternion(0f, 180f, 0f, 0f);
			PlayerBody component = modelGameObject.GetComponent<PlayerBody>();
			this._E001.UI._E006(BodyParts.Keys, this._E001._dressItemPanelTemplate, this._E001._panelsContainer, delegate(EBodyModelPart _E000, DressItemPanel _E001)
			{
				_E642 obj = this;
				_E001._E000(_E000, this._E000.Customization[_E000], delegate(ResourceKey value)
				{
					obj._E000.Customization[_E000] = value;
					component._E003(new KeyValuePair<EBodyModelPart, ResourceKey>(_E000, value), (_E000 != EBodyModelPart.Hands) ? component.SkeletonRootJoint : component.SkeletonHands);
				});
			});
		}
	}

	[SerializeField]
	private PlayerModelView _playerModelView;

	[SerializeField]
	private Button _saveButton;

	[SerializeField]
	private Transform _panelsContainer;

	[SerializeField]
	private DressItemPanel _dressItemPanelTemplate;

	[SerializeField]
	private Transform _modelParent;

	private new Action m__E000;

	public static readonly Dictionary<EBodyModelPart, ResourceKey[]> BodyParts = new Dictionary<EBodyModelPart, ResourceKey[]>
	{
		{
			EBodyModelPart.Head,
			new ResourceKey[5]
			{
				new ResourceKey
				{
					path = _E914._E000(28812)
				},
				new ResourceKey
				{
					path = _E914._E000(29076)
				},
				new ResourceKey
				{
					path = _E914._E000(30396)
				},
				new ResourceKey
				{
					path = _E914._E000(30709)
				},
				new ResourceKey
				{
					path = _E914._E000(29744)
				}
			}
		},
		{
			EBodyModelPart.Body,
			new ResourceKey[6]
			{
				new ResourceKey
				{
					path = _E914._E000(29007)
				},
				new ResourceKey
				{
					path = _E914._E000(30295)
				},
				new ResourceKey
				{
					path = _E914._E000(30591)
				},
				new ResourceKey
				{
					path = _E914._E000(30646)
				},
				new ResourceKey
				{
					path = _E914._E000(29937)
				},
				new ResourceKey
				{
					path = _E914._E000(30067)
				}
			}
		},
		{
			EBodyModelPart.Hands,
			new ResourceKey[6]
			{
				new ResourceKey
				{
					path = _E914._E000(29125)
				},
				new ResourceKey
				{
					path = _E914._E000(30445)
				},
				new ResourceKey
				{
					path = _E914._E000(30028)
				},
				new ResourceKey
				{
					path = _E914._E000(29958)
				},
				new ResourceKey
				{
					path = _E914._E000(30174)
				},
				new ResourceKey
				{
					path = _E914._E000(30102)
				}
			}
		},
		{
			EBodyModelPart.Feet,
			new ResourceKey[5]
			{
				new ResourceKey
				{
					path = _E914._E000(28938)
				},
				new ResourceKey
				{
					path = _E914._E000(30226)
				},
				new ResourceKey
				{
					path = _E914._E000(30522)
				},
				new ResourceKey
				{
					path = _E914._E000(29815)
				},
				new ResourceKey
				{
					path = _E914._E000(29874)
				}
			}
		}
	};

	private new _E01F<_E02C>._E020[] m__E001;

	private _E1A8 m__E002;

	[CompilerGenerated]
	private static Func<ResourceKey[], IEnumerable<string>> m__E003;

	[CompilerGenerated]
	private static Func<ResourceKey, string> _E004;

	private void Awake()
	{
		_saveButton.onClick.AddListener(delegate
		{
			this.m__E000();
		});
	}

	public void _E000(Profile _E000, Action _E001)
	{
		base._E000();
		this.m__E001 = _E049<_E024>.Instance._E005(BodyParts.Values.SelectMany((ResourceKey[] source) => source.Select((ResourceKey resourceKey) => resourceKey.path)));
		_E027._E006(this.m__E001, delegate
		{
			_playerModelView._E000(_E000, delegate
			{
				GameObject modelGameObject = _playerModelView.ModelGameObject;
				modelGameObject.transform.SetParent(_modelParent, worldPositionStays: false);
				modelGameObject.transform.localPosition = new Vector3(0f, -1f, 0f);
				modelGameObject.transform.localRotation = new Quaternion(0f, 180f, 0f, 0f);
				PlayerBody component = modelGameObject.GetComponent<PlayerBody>();
				UI._E006(BodyParts.Keys, _dressItemPanelTemplate, _panelsContainer, delegate(EBodyModelPart eBodyModelPart, DressItemPanel dressItemPanel)
				{
					dressItemPanel._E000(eBodyModelPart, _E000.Customization[eBodyModelPart], delegate(ResourceKey value)
					{
						_E000.Customization[eBodyModelPart] = value;
						component._E003(new KeyValuePair<EBodyModelPart, ResourceKey>(eBodyModelPart, value), (eBodyModelPart != EBodyModelPart.Hands) ? component.SkeletonRootJoint : component.SkeletonHands);
					});
				});
			});
			UI._E000(_playerModelView);
		}, this.m__E002 = new _E1A8());
		this.m__E000 = _E001;
	}

	public override void Close()
	{
		if (this.m__E002 != null)
		{
			this.m__E002._E000();
		}
		_E01E._E000(this.m__E001);
		base.Close();
	}

	[CompilerGenerated]
	private new void _E001()
	{
		this.m__E000();
	}

	[CompilerGenerated]
	private static IEnumerable<string> _E002(ResourceKey[] _E000)
	{
		return _E000.Select((ResourceKey resourceKey) => resourceKey.path);
	}

	[CompilerGenerated]
	private static string _E003(ResourceKey _E000)
	{
		return _E000.path;
	}
}
