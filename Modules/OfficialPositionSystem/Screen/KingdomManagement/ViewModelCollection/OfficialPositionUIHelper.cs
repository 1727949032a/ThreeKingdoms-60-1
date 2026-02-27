using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Screen.KingdomManagement.ViewModelCollection
{
	// Token: 0x0200012D RID: 301
	public static class OfficialPositionUIHelper
	{
		// Token: 0x0600072D RID: 1837 RVA: 0x00051188 File Offset: 0x0004F388
		public static OfficialPositionPanelIconStringItemWithHintVM GetCharacterStatusInForceData(Hero hero, bool isBig = false)
		{
			bool flag = hero != null && hero.IsKingdomLeader;
			OfficialPositionPanelIconStringItemWithHintVM result;
			if (flag)
			{
				string text = "OfficialPosition\\ico_zhugong" + (isBig ? "_1" : string.Empty);
				TextObject hint = GameTexts.FindText("sg_kingdom_leader", null);
				result = new OfficialPositionPanelIconStringItemWithHintVM(text, hint);
			}
			else
			{
				result = new OfficialPositionPanelIconStringItemWithHintVM("", TextObject.Empty);
			}
			return result;
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x000511EC File Offset: 0x0004F3EC
		public static OfficialPositionPanelIconStringItemWithHintVM GetCharacterCourtOPData(Hero hero, bool isBig = false)
		{
			OfficialPosition heroActiveMilitaryOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveMilitaryOP(hero);
			bool flag = heroActiveMilitaryOP == null || heroActiveMilitaryOP.IsLowLevelMilitaryOP();
			OfficialPositionPanelIconStringItemWithHintVM result;
			if (flag)
			{
				result = new OfficialPositionPanelIconStringItemWithHintVM("", TextObject.Empty);
			}
			else
			{
				string text = "OfficialPosition\\ico_wuguan" + (isBig ? "_1" : string.Empty);
				TextObject hint = new TextObject("{=!}" + heroActiveMilitaryOP.Name.ToString() + " 位阶" + OfficialPositionUtilities.NumToChinese((int)heroActiveMilitaryOP.Level), null);
				result = new OfficialPositionPanelIconStringItemWithHintVM(text, hint);
			}
			return result;
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x00051284 File Offset: 0x0004F484
		public static OfficialPositionPanelIconStringItemWithHintVM GetCharacterTaiShouOPData(Hero hero, bool isBig = false)
		{
			OfficialPosition heroActivePoliticalOp = TKCampaign.Current.OfficialPositionSystem.GetHeroActivePoliticalOp(hero);
			bool flag = heroActivePoliticalOp == null || heroActivePoliticalOp.IsLowLevelMilitaryOP();
			OfficialPositionPanelIconStringItemWithHintVM result;
			if (flag)
			{
				result = new OfficialPositionPanelIconStringItemWithHintVM("", TextObject.Empty);
			}
			else
			{
				string text = "OfficialPosition\\ico_wanghou" + (isBig ? "_1" : string.Empty);
				TextObject hint = new TextObject("{=!}" + heroActivePoliticalOp.Name.ToString() + " 位阶" + OfficialPositionUtilities.NumToChinese((int)heroActivePoliticalOp.Level), null);
				result = new OfficialPositionPanelIconStringItemWithHintVM(text, hint);
			}
			return result;
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x0005131C File Offset: 0x0004F51C
		public static OfficialPositionPanelIconStringItemWithHintVM GetCharacterNobleOPData(Hero hero, bool isBig = false)
		{
			OfficialPosition heroActiveNobleOP = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveNobleOP(hero);
			bool flag = heroActiveNobleOP == null || heroActiveNobleOP.IsLowLevelMilitaryOP();
			OfficialPositionPanelIconStringItemWithHintVM result;
			if (flag)
			{
				result = new OfficialPositionPanelIconStringItemWithHintVM("", TextObject.Empty);
			}
			else
			{
				string text = "OfficialPosition\\ico_juewei" + (isBig ? "_1" : string.Empty);
				TextObject hint = new TextObject("{=!}" + heroActiveNobleOP.Name.ToString() + " 位阶" + OfficialPositionUtilities.NumToChinese((int)heroActiveNobleOP.Level), null);
				result = new OfficialPositionPanelIconStringItemWithHintVM(text, hint);
			}
			return result;
		}
	}
}
