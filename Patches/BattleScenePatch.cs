using System;
using System.IO;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.ModuleManager;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Patches
{
	// Token: 0x02000016 RID: 22
	[HarmonyPatch]
	internal class BattleScenePatch
	{
		// Token: 0x06000083 RID: 131 RVA: 0x0000C574 File Offset: 0x0000A774
		[HarmonyPrefix]
		[HarmonyPatch(typeof(Campaign), "InitializeScenes")]
		private static bool RefreshValuesPatch(Campaign __instance)
		{
			GameSceneDataManager.Instance.LoadSPBattleScenes(PathHelper.GetModuleDataPath("sg_battle_scenes.xml"));
			foreach (ModuleInfo moduleInfo in ModuleHelper.GetModules())
			{
				string str = ModuleHelper.GetModuleFullPath(moduleInfo.Id) + "ModuleData/";
				string text = str + "conversation_scenes.xml";
				string text2 = str + "meeting_scenes.xml";
				bool flag = File.Exists(text);
				if (flag)
				{
					GameSceneDataManager.Instance.LoadConversationScenes(text);
				}
				bool flag2 = File.Exists(text2);
				if (flag2)
				{
					GameSceneDataManager.Instance.LoadMeetingScenes(text2);
				}
			}
			return false;
		}
	}
}
