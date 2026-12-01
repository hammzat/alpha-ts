using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[ExecuteInEditMode]
public class CullingManager : MonoBehaviour
{
	private struct _E8BA
	{
		public CullingObject CullingObject;

		public float CullingDistanceSqr;

		public _E8BB VisibilityData;
	}

	private struct _E8BB
	{
		public bool InOpticFructum;

		public bool InFpsFrustum;

		public bool IsCulledByDistance;

		public float CurrentCameraDistanceSqr;

		public bool IsAimingOn;

		public void Reset()
		{
			InOpticFructum = false;
			InFpsFrustum = false;
			IsCulledByDistance = true;
		}
	}

	private const int m__E000 = 3000;

	[SerializeField]
	private Camera _debugCamera;

	private static int m__E001;

	private static Dictionary<Camera, CullingGroup> m__E002;

	private static Queue<int> m__E003;

	private static BoundingSphere[] m__E004;

	private static List<int> m__E005;

	private static _E8BA[] m__E006;

	private static Camera m__E007;

	[CompilerGenerated]
	private static Action<CullingObject> m__E008;

	static CullingManager()
	{
		CullingManager.m__E001 = 0;
		CullingManager.m__E002 = new Dictionary<Camera, CullingGroup>();
		CullingManager.m__E003 = new Queue<int>(3000);
		CullingManager.m__E004 = new BoundingSphere[3000];
		CullingManager.m__E005 = new List<int>(3000);
		CullingManager.m__E006 = new _E8BA[3000];
	}

	private void Awake()
	{
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(_E001));
		_E000();
		CullingObject._E000 += delegate(CullingObject _E000)
		{
			if (!(CullingManager.m__E006[_E000.Index].CullingObject == _E000))
			{
				int num = -1;
				if (CullingManager.m__E003.Count > 0)
				{
					num = CullingManager.m__E003.Dequeue();
				}
				else
				{
					num = CullingManager.m__E001;
					CullingManager.m__E001++;
					foreach (KeyValuePair<Camera, CullingGroup> item in CullingManager.m__E002)
					{
						item.Value.SetBoundingSphereCount(CullingManager.m__E001);
					}
				}
				CullingManager.m__E005.Add(num);
				_E000._E000(_E005, num);
				CullingManager.m__E006[num].CullingDistanceSqr = _E000.CullDistanceSqr;
				CullingManager.m__E006[num].CullingObject = _E000;
				if (CullingManager.m__E002.Count != 0)
				{
					foreach (KeyValuePair<Camera, CullingGroup> item2 in CullingManager.m__E002)
					{
						if (item2.Key.enabled && item2.Key.gameObject.activeSelf)
						{
							if (item2.Key.name.Contains(_E914._E000(47294)))
							{
								CullingManager.m__E006[num].VisibilityData.InOpticFructum = item2.Value.IsVisible(num);
							}
							else
							{
								bool inFpsFrustum = item2.Value.IsVisible(num);
								CullingManager.m__E006[num].VisibilityData.InFpsFrustum = inFpsFrustum;
								CullingManager.m__E006[num].VisibilityData.IsCulledByDistance = Vector3.SqrMagnitude(item2.Key.transform.position - CullingManager.m__E004[num].position) > CullingManager.m__E006[num].CullingDistanceSqr;
							}
							if ((!CullingManager.m__E006[num].VisibilityData.IsCulledByDistance && CullingManager.m__E006[num].VisibilityData.InFpsFrustum) || CullingManager.m__E006[num].VisibilityData.InOpticFructum)
							{
								CullingManager.m__E006[num].CullingObject._E2DF();
							}
							else
							{
								CullingManager.m__E006[num].CullingObject._E2DE();
							}
						}
					}
					return;
				}
				CullingManager.m__E006[num].CullingObject._E2DF();
			}
		};
		CullingObject._E001 += delegate(CullingObject _E000)
		{
			CullingManager.m__E006[_E000.Index].VisibilityData.Reset();
			CullingManager.m__E006[_E000.Index].CullingObject = null;
			CullingManager.m__E006[_E000.Index].CullingDistanceSqr = 0f;
			CullingManager.m__E003.Enqueue(_E000.Index);
			CullingManager.m__E005.Remove(_E000.Index);
		};
	}

	private static void _E000()
	{
		CullingManager.m__E003.Clear();
		CullingManager.m__E005.Clear();
		_E006();
		CullingManager.m__E002.Clear();
		Array.Clear(CullingManager.m__E004, 0, CullingManager.m__E004.Length);
		Array.Clear(CullingManager.m__E006, 0, CullingManager.m__E006.Length);
		CullingManager.m__E007 = null;
		CullingManager.m__E001 = 0;
	}

	public static void Reset()
	{
		_E006();
	}

	private void _E001(Camera _E000)
	{
		if (_E000 == null)
		{
			return;
		}
		bool flag = _E000.name.Contains(_E914._E000(47294));
		bool flag2 = false;
		if (WeatherController.Instance != null && (bool)WeatherController.Instance.PlayerCamera)
		{
			flag2 = _E000 == WeatherController.Instance.PlayerCamera;
		}
		bool flag3 = _E000 == _E6C3.Camera;
		bool flag4 = _E000 == _debugCamera;
		if (flag2 || flag3 || flag4 || flag)
		{
			if (flag)
			{
				CullingManager.m__E007 = _E000;
			}
			if (!CullingManager.m__E002.ContainsKey(_E000))
			{
				CullingGroup cullingGroup = new CullingGroup();
				cullingGroup.targetCamera = _E000;
				cullingGroup.SetBoundingSpheres(CullingManager.m__E004);
				cullingGroup.SetBoundingSphereCount(CullingManager.m__E001);
				CullingManager.m__E002.Add(_E000, cullingGroup);
			}
			_E002(_E000, CullingManager.m__E002[_E000], flag);
		}
	}

	private void _E002(Camera _E000, CullingGroup _E001, bool _E002)
	{
		for (int i = 0; i < CullingManager.m__E005.Count; i++)
		{
			bool flag = (!CullingManager.m__E006[i].VisibilityData.IsCulledByDistance && CullingManager.m__E006[i].VisibilityData.InFpsFrustum) || CullingManager.m__E006[i].VisibilityData.InOpticFructum;
			CullingManager.m__E006[i].VisibilityData.InOpticFructum &= CullingManager.m__E007 != null && CullingManager.m__E007.enabled;
			float num = Vector3.SqrMagnitude(_E000.transform.position - CullingManager.m__E004[i].position);
			if (_E002)
			{
				CullingManager.m__E006[i].VisibilityData.InOpticFructum = _E001.IsVisible(i);
			}
			else
			{
				bool inFpsFrustum = _E001.IsVisible(i);
				CullingManager.m__E006[i].VisibilityData.InFpsFrustum = inFpsFrustum;
				CullingManager.m__E006[i].VisibilityData.IsCulledByDistance = num > CullingManager.m__E006[i].CullingDistanceSqr;
				CullingManager.m__E006[i].VisibilityData.CurrentCameraDistanceSqr = num;
			}
			bool flag2 = (!CullingManager.m__E006[i].VisibilityData.IsCulledByDistance && CullingManager.m__E006[i].VisibilityData.InFpsFrustum) || CullingManager.m__E006[i].VisibilityData.InOpticFructum;
			if (flag && !flag2)
			{
				CullingManager.m__E006[i].CullingObject._E2DF();
			}
			if (!flag && flag2)
			{
				CullingManager.m__E006[i].CullingObject._E2DE();
			}
		}
	}

	public static float _E003(int _E000)
	{
		if (CullingManager.m__E006 == null)
		{
			return 0f;
		}
		return CullingManager.m__E006[_E000].VisibilityData.CurrentCameraDistanceSqr;
	}

	public static bool _E004()
	{
		return CullingManager.m__E007 != null && CullingManager.m__E007.enabled;
	}

	private void _E005(CullingObject _E000)
	{
		CullingManager.m__E004[_E000.Index].radius = _E000.Radius;
		CullingManager.m__E004[_E000.Index].position = _E000.transform.position;
	}

	private void OnDisable()
	{
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(_E001));
		_E006();
	}

	private void OnDestroy()
	{
		_E000();
	}

	private static void _E006()
	{
		foreach (KeyValuePair<Camera, CullingGroup> item in CullingManager.m__E002)
		{
			if (item.Value != null)
			{
				item.Value.Dispose();
			}
		}
	}

	[CompilerGenerated]
	private void _E007(CullingObject _E000)
	{
		if (CullingManager.m__E006[_E000.Index].CullingObject == _E000)
		{
			return;
		}
		int num = -1;
		if (CullingManager.m__E003.Count > 0)
		{
			num = CullingManager.m__E003.Dequeue();
		}
		else
		{
			num = CullingManager.m__E001;
			CullingManager.m__E001++;
			foreach (KeyValuePair<Camera, CullingGroup> item in CullingManager.m__E002)
			{
				item.Value.SetBoundingSphereCount(CullingManager.m__E001);
			}
		}
		CullingManager.m__E005.Add(num);
		_E000._E000(_E005, num);
		CullingManager.m__E006[num].CullingDistanceSqr = _E000.CullDistanceSqr;
		CullingManager.m__E006[num].CullingObject = _E000;
		if (CullingManager.m__E002.Count == 0)
		{
			CullingManager.m__E006[num].CullingObject._E2DF();
			return;
		}
		foreach (KeyValuePair<Camera, CullingGroup> item2 in CullingManager.m__E002)
		{
			if (item2.Key.enabled && item2.Key.gameObject.activeSelf)
			{
				if (item2.Key.name.Contains(_E914._E000(47294)))
				{
					CullingManager.m__E006[num].VisibilityData.InOpticFructum = item2.Value.IsVisible(num);
				}
				else
				{
					bool inFpsFrustum = item2.Value.IsVisible(num);
					CullingManager.m__E006[num].VisibilityData.InFpsFrustum = inFpsFrustum;
					CullingManager.m__E006[num].VisibilityData.IsCulledByDistance = Vector3.SqrMagnitude(item2.Key.transform.position - CullingManager.m__E004[num].position) > CullingManager.m__E006[num].CullingDistanceSqr;
				}
				if ((!CullingManager.m__E006[num].VisibilityData.IsCulledByDistance && CullingManager.m__E006[num].VisibilityData.InFpsFrustum) || CullingManager.m__E006[num].VisibilityData.InOpticFructum)
				{
					CullingManager.m__E006[num].CullingObject._E2DF();
				}
				else
				{
					CullingManager.m__E006[num].CullingObject._E2DE();
				}
			}
		}
	}

	[CompilerGenerated]
	private static void _E008(CullingObject _E000)
	{
		CullingManager.m__E006[_E000.Index].VisibilityData.Reset();
		CullingManager.m__E006[_E000.Index].CullingObject = null;
		CullingManager.m__E006[_E000.Index].CullingDistanceSqr = 0f;
		CullingManager.m__E003.Enqueue(_E000.Index);
		CullingManager.m__E005.Remove(_E000.Index);
	}
}
