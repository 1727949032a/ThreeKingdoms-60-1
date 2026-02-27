using System;
using System.IO;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;
using YiGu.ThreeKingdoms.Modules.Bodyguard.Helpers;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.Bodyguard.HarmonyPatches
{
	// Token: 0x02000266 RID: 614
	[HarmonyPatch]
	public static class MBObjectManagerExtensions_LoadXML
	{
		// Token: 0x060013CF RID: 5071 RVA: 0x000BBCD8 File Offset: 0x000B9ED8
		[HarmonyPostfix]
		[HarmonyPatch(typeof(MBObjectManagerExtensions), "LoadXML")]
		private static void Postfix(MBObjectManager __instance, string id, bool skipXmlFilterForEditor)
		{
			bool flag = id == "NPCCharacters";
			if (flag)
			{
				bool flag2 = Campaign.Current == null || Campaign.Current.CampaignGameLoadingType == 1;
				if (!flag2)
				{
					TKLog.Instance.Debug("读取存档名字：" + TKReflectionHelper.GetStaticFieldValue<string>(typeof(MBSaveLoad), "ActiveSaveSlotName"));
					string staticFieldValue = TKReflectionHelper.GetStaticFieldValue<string>(typeof(MBSaveLoad), "ActiveSaveSlotName");
					string codeDataPath = PathHelper.GetCodeDataPath("bodyguard");
					bool flag3 = !Directory.Exists(codeDataPath);
					if (flag3)
					{
						Directory.CreateDirectory(codeDataPath);
					}
					string str = TKCharacterObjectHelper.GenerateSixUniqueCode(staticFieldValue);
					string text = codeDataPath + "/" + str + "_bodyguard.xml";
					bool flag4 = File.Exists(text);
					if (flag4)
					{
						TKCharacterObjectHelper.LoadBodyguard(text);
					}
				}
			}
		}
	}
}
