using System;
using HarmonyLib;
using SandBox.View.Map;
using TaleWorlds.CampaignSystem.GameState;
using YiGu.ThreeKingdoms.Modules.TKAudioSystem.CampaignMusic;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.TKAudioSystem.Patches
{
	// Token: 0x02000080 RID: 128
	[HarmonyPatch]
	internal class CampaignMusicPatch
	{
		// Token: 0x060002BE RID: 702 RVA: 0x000294CA File Offset: 0x000276CA
		[HarmonyPostfix]
		[HarmonyPatch(typeof(MapScreen), 3)]
		[HarmonyPatch(new Type[]
		{
			typeof(MapState)
		})]
		public static void MapScreen(MapState mapState)
		{
			TKCampaignMusicHandler.Create();
			TKLog.Instance.Debug("[音乐] CampaignMusicHandler Create");
		}
	}
}
