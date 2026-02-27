using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Screen.KingdomManagement.InquiryData
{
	// Token: 0x02000132 RID: 306
	public class AbolishOfficialPositionInquiryData : UpdateOfficialPositionInquiryData
	{
		// Token: 0x0600077D RID: 1917 RVA: 0x00052E78 File Offset: 0x00051078
		public AbolishOfficialPositionInquiryData(Kingdom kingdom, OfficialPosition currentOP, Hero heroInThisOP, bool isPropose, string titleText, Dictionary<string, int> availableOfficialPositionLevelStrs, Dictionary<string, OfficialPosition> courtOfficialPositionStrs, bool isAffirmativeOptionShown, bool isNegativeOptionShown, string affirmativeText, string negativeText, Action<OfficialPosition, Hero, OfficialPosition, Hero, int> affirmativeAction, Action negativeAction, Func<int, Tuple<bool, string>> abolishOfficialPositionConditon = null, string soundEventPath = "", string defaultInputText = "") : base(kingdom, currentOP, heroInThisOP, isPropose, titleText, availableOfficialPositionLevelStrs, courtOfficialPositionStrs, isAffirmativeOptionShown, isNegativeOptionShown, affirmativeText, negativeText, negativeAction, soundEventPath, defaultInputText)
		{
			this.AbolishOfficialPositionConditon = abolishOfficialPositionConditon;
			this.AbolishAffirmativeAction = affirmativeAction;
			this.CurrentOfficialPosition = currentOP;
			this.CurrentHeroInOP = heroInThisOP;
			this.IsPropose = isPropose;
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

		// Token: 0x04000352 RID: 850
		public Func<int, Tuple<bool, string>> AbolishOfficialPositionConditon;

		// Token: 0x04000353 RID: 851
		public Action<OfficialPosition, Hero, OfficialPosition, Hero, int> AbolishAffirmativeAction;
	}
}
