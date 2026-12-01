using UnityEngine;

namespace EFT;

internal sealed class BotSpawnDevelopScenario : MonoBehaviour
{
	private EPlayerSide m__E000;

	internal static BotSpawnDevelopScenario _E000(_E1F1 _E000, _E1F4 _E001)
	{
		BotSpawnDevelopScenario botSpawnDevelopScenario = _E000.gameObject.AddComponent<BotSpawnDevelopScenario>();
		botSpawnDevelopScenario.m__E000 = EPlayerSide.Savage;
		return botSpawnDevelopScenario;
	}
}
