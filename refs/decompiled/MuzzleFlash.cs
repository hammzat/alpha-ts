using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class MuzzleFlash : MonoBehaviour
{
	public int Count = 2048;

	public int TileSheetRows = 1;

	public int TileSheetColumns = 1;

	private Vector2[][] m__E000;

	private Vector3[] _E001;

	private Vector2[] _E002;

	private Vector2[] _E003;

	private int[] _E004;

	private Mesh _E005;

	private int _E006;

	private bool _E007;

	private int _E008;

	private _E5B0._E5B1 _E009;

	private void Awake()
	{
		int num = Count << 2;
		_E001 = new Vector3[num];
		_E002 = new Vector2[num];
		_E003 = new Vector2[num];
		_E004 = new int[Count * 6];
		int i = 0;
		int num2 = 0;
		for (; i < Count; i++)
		{
			int num3 = i << 2;
			_E004[num2++] = num3;
			_E004[num2++] = num3 + 1;
			_E004[num2++] = num3 + 2;
			_E004[num2++] = num3 + 2;
			_E004[num2++] = num3 + 3;
			_E004[num2++] = num3;
		}
		int j = 0;
		int num4 = 0;
		for (; j < Count; j++)
		{
			ref Vector2 reference = ref _E002[num4++];
			reference = new Vector2(0f, 0f);
			ref Vector2 reference2 = ref _E002[num4++];
			reference2 = new Vector2(0f, 1f);
			ref Vector2 reference3 = ref _E002[num4++];
			reference3 = new Vector2(1f, 1f);
			ref Vector2 reference4 = ref _E002[num4++];
			reference4 = new Vector2(1f, 0f);
		}
		_E006 = TileSheetRows * TileSheetColumns;
		_E007 = _E006 == 1;
		if (!_E007)
		{
			_E009 = new _E5B0._E5B1(_E006);
			this.m__E000 = new Vector2[_E006][];
			float num5 = 1f / (float)TileSheetRows;
			float num6 = 1f / (float)TileSheetColumns;
			int k = 0;
			int num7 = 0;
			int num8 = 0;
			for (; k < _E006; k++)
			{
				float x = num5 * (float)num7;
				float x2 = num5 * (float)(num7 + 1);
				float y = num6 * (float)num8;
				float y2 = num6 * (float)(num8 + 1);
				this.m__E000[k] = new Vector2[4];
				ref Vector2 reference5 = ref this.m__E000[k][0];
				reference5 = new Vector2(x, y);
				ref Vector2 reference6 = ref this.m__E000[k][1];
				reference6 = new Vector2(x, y2);
				ref Vector2 reference7 = ref this.m__E000[k][2];
				reference7 = new Vector2(x2, y2);
				ref Vector2 reference8 = ref this.m__E000[k][3];
				reference8 = new Vector2(x2, y);
				num7++;
				if (num7 >= TileSheetRows)
				{
					num8++;
					num7 = 0;
				}
			}
		}
		_E005 = new Mesh
		{
			vertices = _E001,
			uv = _E002,
			uv2 = _E003,
			triangles = _E004
		};
		_E005.bounds = new Bounds(Vector3.zero, new Vector3(2f, 2f, 2f));
		GetComponent<MeshFilter>().mesh = _E005;
	}

	public void _E000(float _E000, float _E001, float _E002, bool _E003)
	{
		Vector3 vector;
		Vector3 vector2;
		if (_E003)
		{
			vector = Random.insideUnitCircle * _E000;
			vector2 = new Vector2(vector.y, 0f - vector.x);
		}
		else
		{
			vector = new Vector2(_E000, _E000);
			vector2 = new Vector2(_E000, 0f - _E000);
		}
		int num = _E008 << 2;
		int num2 = num++;
		int num3 = num++;
		int num4 = num++;
		_E008 = (_E008 + 1) % Count;
		ref Vector3 reference = ref this._E001[num2];
		reference = -vector;
		ref Vector3 reference2 = ref this._E001[num3];
		reference2 = -vector2;
		this._E001[num4] = vector;
		this._E001[num] = vector2;
		if (_E007)
		{
			ref Vector2 reference3 = ref this._E002[num2];
			reference3 = new Vector2(0f, 0f);
			ref Vector2 reference4 = ref this._E002[num3];
			reference4 = new Vector2(0f, 1f);
			ref Vector2 reference5 = ref this._E002[num4];
			reference5 = new Vector2(1f, 1f);
			ref Vector2 reference6 = ref this._E002[num];
			reference6 = new Vector2(1f, 0f);
		}
		else
		{
			Vector2[] array = this.m__E000[_E009._E000()];
			ref Vector2 reference7 = ref this._E002[num2];
			reference7 = array[0];
			ref Vector2 reference8 = ref this._E002[num3];
			reference8 = array[1];
			ref Vector2 reference9 = ref this._E002[num4];
			reference9 = array[2];
			ref Vector2 reference10 = ref this._E002[num];
			reference10 = array[3];
		}
		ref Vector2 reference11 = ref this._E003[num2];
		ref Vector2 reference12 = ref this._E003[num3];
		ref Vector2 reference13 = ref this._E003[num4];
		ref Vector2 reference14 = ref this._E003[num];
		reference11 = (reference12 = (reference13 = (reference14 = new Vector2(Time.time + _E001 + _E002, _E001))));
		base.enabled = true;
	}

	private void LateUpdate()
	{
		_E005.vertices = _E001;
		_E005.uv = _E002;
		_E005.uv2 = _E003;
		base.enabled = false;
	}
}
