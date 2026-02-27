using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace YiGu.ThreeKingdoms.Patches
{
	// Token: 0x0200001A RID: 26
	[HarmonyPatch(typeof(HideoutCampaignBehavior), "game_menu_hideout_place_on_init")]
	public static class CustomHideoutDescriptionPatch
	{
		// Token: 0x0600008B RID: 139 RVA: 0x0000C74C File Offset: 0x0000A94C
		[HarmonyPostfix]
		public static void Postfix(MenuCallbackArgs args)
		{
			bool flag = Settlement.CurrentSettlement == null;
			if (!flag)
			{
				bool flag2 = !Settlement.CurrentSettlement.IsHideout;
				if (!flag2)
				{
					Settlement currentSettlement = Settlement.CurrentSettlement;
					bool flag3 = currentSettlement.Culture.StringId.Equals("beifangshizu_bandits");
					if (flag3)
					{
						GameTexts.SetVariable("HIDEOUT_DESCRIPTION", "在北方的草原上，你发现了一个由游牧民族建立的临时据点，帐篷错落有致，马匹在附近悠闲地吃草");
					}
					bool flag4 = currentSettlement.Culture.StringId.Equals("shuizei_bandits");
					if (flag4)
					{
						GameTexts.SetVariable("HIDEOUT_DESCRIPTION", "在芦苇密布的河泽深处，隐藏着一个水贼的巢穴，破旧的船只被改造成住所，水面上的栈桥随着波浪轻轻摇晃");
					}
					bool flag5 = currentSettlement.Culture.StringId.Equals("huangjin_bandits");
					if (flag5)
					{
						GameTexts.SetVariable("HIDEOUT_DESCRIPTION", "在偏僻的山谷中，黄巾余党建立了一个简陋的营地，黄色的头巾随处可见，简陋的防御工事显示出他们的戒备");
					}
					bool flag6 = currentSettlement.Culture.StringId.Equals("manzu_bandits");
					if (flag6)
					{
						GameTexts.SetVariable("HIDEOUT_DESCRIPTION", "在茂密的森林中，蛮族土匪建立了一个隐蔽的营地，四周被高大的树木环绕，篝火在营地中央燃烧，土匪们警惕地巡视四周");
					}
					bool flag7 = currentSettlement.Culture.StringId.Equals("xingtu_bandits");
					if (flag7)
					{
						GameTexts.SetVariable("HIDEOUT_DESCRIPTION", "在崎岖的山地中，刑徒土匪建立了一个隐蔽的据点，岩石堆砌的防御工事依山而建，土匪们在山间小道上巡逻，警惕着任何入侵者");
					}
					bool flag8 = currentSettlement.Culture.StringId.Equals("heximazei");
					if (flag8)
					{
						GameTexts.SetVariable("HIDEOUT_DESCRIPTION", "在河西走廊的荒漠中，河西马贼建立了一个隐蔽的营地，周围是无尽的沙丘和岩石，马贼们骑着骏马在沙漠中巡逻，警惕着任何入侵者");
					}
					bool flag9 = currentSettlement.Culture.StringId.Equals("shanyue_bandits");
					if (flag9)
					{
						GameTexts.SetVariable("HIDEOUT_DESCRIPTION", "在深山老林中，山越土匪建立了一个隐蔽的藏身处，四周被茂密的树木和藤蔓覆盖，土匪们在山林间穿梭，警惕着任何入侵者");
					}
				}
			}
		}
	}
}
