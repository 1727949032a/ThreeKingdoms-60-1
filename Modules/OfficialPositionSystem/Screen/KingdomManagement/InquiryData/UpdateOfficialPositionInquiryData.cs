using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Screen.KingdomManagement.InquiryData
{
	// Token: 0x02000137 RID: 311
	public abstract class UpdateOfficialPositionInquiryData : OfficialPositionInquiryData
	{
		// Token: 0x06000782 RID: 1922 RVA: 0x00053054 File Offset: 0x00051254
		public UpdateOfficialPositionInquiryData(Kingdom kingdom, OfficialPosition currentOP, Hero heroInThisOP, bool isPropose, string titleText, Dictionary<string, int> availableOfficialPositionLevelStrs, Dictionary<string, OfficialPosition> courtOfficialPositionStrs, bool isAffirmativeOptionShown, bool isNegativeOptionShown, string affirmativeText, string negativeText, Action negativeAction, string soundEventPath = "", string defaultInputText = "")
		{
			this.CurrentOfficialPosition = currentOP;
			this.CurrentHeroInOP = heroInThisOP;
			this.IsPropose = isPropose;
			this.Kingdom = kingdom;
			this.TitleText = titleText;
			this.AvailableOfficialPositionLevelDict = availableOfficialPositionLevelStrs;
			this.CourtOfficialPositionDict = courtOfficialPositionStrs;
			this.IsAffirmativeOptionShown = isAffirmativeOptionShown;
			this.IsNegativeOptionShown = isNegativeOptionShown;
			this.AffirmativeText = affirmativeText;
			this.NegativeText = negativeText;
			this.NegativeAction = negativeAction;
			this.SoundEventPath = soundEventPath;
			this.DefaultInputText = defaultInputText;
		}

		// Token: 0x04000364 RID: 868
		public OfficialPosition CurrentOfficialPosition;

		// Token: 0x04000365 RID: 869
		public Hero CurrentHeroInOP;
	}
}
