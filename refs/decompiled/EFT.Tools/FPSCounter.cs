using UnityEngine;

namespace EFT.Tools;

[_E0CE(20000)]
public class FPSCounter : MonoBehaviour
{
	private GUIStyle m__E000;

	private _E1EC m__E001;

	private _E1EC _E002;

	private _E1EC _E003;

	private _E1EC _E004;

	private _E1EC _E005;

	private _E1EC _E006;

	private _E1EC _E007;

	private _E1EC _E008;

	private void Start()
	{
		_E1E8 instance = _E049<_E1E8>.Instance;
		_E002 = instance.FixedUpdatesBetweenUpdateMeasurer.MeasureStatistics;
		this.m__E001 = instance.SingleFixedUpdatesMeasurer.MeasureStatistics;
		_E003 = instance.UpdateMeasurer.MeasureStatistics;
		_E006 = instance.GameUpdateMeasurer.MeasureStatistics;
		_E004 = instance.RenderMeasurer.MeasureStatistics;
		_E005 = instance.FrameMeasurer.MeasureStatistics;
		_E007 = instance.UpdateCountMeasurer.MeasureStatistics;
		_E008 = instance.FixedUpdateCountMeasurer.MeasureStatistics;
		this.m__E000 = new GUIStyle
		{
			fontStyle = FontStyle.Bold,
			fontSize = 14,
			normal = new GUIStyleState
			{
				textColor = Color.yellow
			}
		};
	}

	private void OnGUI()
	{
		Rect rect = new Rect(Screen.width - 150, 32f, 185f, 32f);
		Rect position = rect;
		position.height += 150f;
		float num = Time.fixedDeltaTime * 1000f;
		Color color = GUI.color;
		GUI.color = new Color(0.5f, 0.5f, 0.5f, 0.7f);
		GUI.Box(position, string.Empty);
		GUI.color = Color.white;
		_E001(_E914._E000(92761) + Application.targetFrameRate, Color.white, rect);
		int num2 = 16;
		rect.yMin += num2;
		rect.yMax += num2;
		_E000(_E914._E000(92737), (float)_E007.LastValue, Color.green, Color.red, 60f, 10f, rect);
		rect.yMin += num2;
		rect.yMax += num2;
		_E000(_E914._E000(92747), (float)_E007.Average, Color.green, Color.red, 60f, 10f, rect);
		rect.yMin += num2;
		rect.yMax += num2;
		_E001(_E914._E000(92721) + _E008.LastValue, Color.white, rect);
		rect.yMin += num2;
		rect.yMax += num2;
		_E001(_E914._E000(92729) + _E008.Average, Color.white, rect);
		rect.yMin += num2;
		rect.yMax += num2;
		_E000(_E914._E000(92709), (float)this.m__E001.Average, Color.green, Color.red, num * 0.3f, num, rect);
		rect.yMin += num2;
		rect.yMax += num2;
		_E000(_E914._E000(92695), (float)_E002.Average, Color.green, Color.red, num * 0.3f, num, rect);
		rect.yMin += num2;
		rect.yMax += num2;
		_E000(_E914._E000(92696), (float)_E003.Average, Color.green, Color.red, num * 0.3f, num, rect);
		rect.yMin += num2;
		rect.yMax += num2;
		_E000(_E914._E000(92674), (float)_E006.Average, Color.green, Color.red, num * 0.6f, num, rect);
		rect.yMin += num2;
		rect.yMax += num2;
		_E000(_E914._E000(92680), (float)_E004.Average, Color.green, Color.red, num * 0.6f, num, rect);
		rect.yMin += num2;
		rect.yMax += num2;
		_E000(_E914._E000(92916), (float)_E005.Average, Color.green, Color.red, num * 1.3f, 5f * num, rect);
		GUI.color = color;
	}

	private void _E000(string _E000, float _E001, Color _E002, Color _E003, float _E004, float _E005, Rect _E006)
	{
		Color color = Color.Lerp(_E002, _E003, Mathf.InverseLerp(_E004, _E005, _E001));
		this._E001(_E000 + _E001.ToString(_E914._E000(50060)), color, _E006);
	}

	private void _E001(string _E000, Color _E001, Rect _E002)
	{
		this.m__E000.normal.textColor = _E001;
		GUI.Label(_E002, _E000, this.m__E000);
	}
}
