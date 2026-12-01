using UnityEngine;

namespace EFT;

internal sealed class EndByTimerScenario : MonoBehaviour
{
	internal interface _E218 : _E1F1
	{
		void _E0B7();
	}

	private _E218 m__E000;

	internal static EndByTimerScenario _E000(_E218 _E000)
	{
		EndByTimerScenario endByTimerScenario = _E000.gameObject.AddComponent<EndByTimerScenario>();
		endByTimerScenario.m__E000 = _E000;
		return endByTimerScenario;
	}

	private void Update()
	{
		if (this.m__E000.Status == GameStatus.Started && this.m__E000.SessionTime > 0 && this.m__E000.PastTime > (float)this.m__E000.SessionTime)
		{
			this.m__E000._E0B7();
			base.enabled = false;
		}
	}
}
