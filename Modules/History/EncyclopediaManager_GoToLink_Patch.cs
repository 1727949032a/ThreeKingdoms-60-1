using System;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Encyclopedia;
using TaleWorlds.ObjectSystem;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.History
{
	// Token: 0x02000211 RID: 529
	public class EncyclopediaManager_GoToLink_Patch
	{
		// Token: 0x06001188 RID: 4488 RVA: 0x000A8D00 File Offset: 0x000A6F00
		public static bool Prefix(EncyclopediaManager __instance, string pageType, string stringID)
		{
			Action<string, object> privateFieldValue = TKReflectionHelper.GetPrivateFieldValue<EncyclopediaManager, Action<string, object>>(__instance, "_executeLink");
			bool flag = privateFieldValue == null || string.IsNullOrEmpty(pageType);
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				bool flag2 = pageType == "Home" || pageType == "LastPage";
				if (flag2)
				{
					privateFieldValue(pageType, null);
					result = false;
				}
				else
				{
					bool flag3 = pageType == "ListPage";
					if (flag3)
					{
						EncyclopediaPage arg = Campaign.Current.EncyclopediaManager.GetEncyclopediaPages().FirstOrDefault((EncyclopediaPage e) => (bool)TKReflectionHelper.InvokeNonPublicMethod<EncyclopediaPage>(e, "HasIdentifier", new object[]
						{
							stringID
						}));
						privateFieldValue(pageType, arg);
						result = false;
					}
					else
					{
						EncyclopediaPage encyclopediaPage = Campaign.Current.EncyclopediaManager.GetEncyclopediaPages().FirstOrDefault((EncyclopediaPage e) => (bool)TKReflectionHelper.InvokeNonPublicMethod<EncyclopediaPage>(e, "HasIdentifier", new object[]
						{
							pageType
						}));
						MBObjectBase @object = encyclopediaPage.GetObject(pageType, stringID);
						bool flag4 = encyclopediaPage != null && encyclopediaPage.IsValidEncyclopediaItem(@object);
						if (flag4)
						{
							privateFieldValue(pageType, @object);
						}
						result = false;
					}
				}
			}
			return result;
		}
	}
}
