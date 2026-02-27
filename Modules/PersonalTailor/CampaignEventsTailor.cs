using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace YiGu.ThreeKingdoms.Modules.PersonalTailor
{
	// Token: 0x020000F8 RID: 248
	public class CampaignEventsTailor
	{
		// Token: 0x06000620 RID: 1568 RVA: 0x0004AEC8 File Offset: 0x000490C8
		public void OnHeroWounded(Hero _h)
		{
			bool flag = _h != Hero.MainHero;
			if (!flag)
			{
				float num = TailorPatch.CalculateProbabilityOfDeath();
				bool flag2 = num < 0.25f;
				if (flag2)
				{
					bool flag3 = (float)Campaign.Current.MainHeroIllDays == -1f;
					if (flag3)
					{
						InformationManager.ShowInquiry(new InquiryData(new TextObject("{=zhansisc}Seriously injured", null).ToString(), new TextObject("{=zsschang}You have been seriously injured in the battlefield and are powerless. Enjoy your life in the rest of the time and determine an heir for your family.", null).ToString(), true, false, new TextObject("{=yQtzabbe}Close", null).ToString(), "", null, null, "event:/ui/notification/quest_fail", 0f, null, null, null), true, false);
					}
					Campaign.Current.MainHeroIllDays++;
				}
			}
		}
	}
}
