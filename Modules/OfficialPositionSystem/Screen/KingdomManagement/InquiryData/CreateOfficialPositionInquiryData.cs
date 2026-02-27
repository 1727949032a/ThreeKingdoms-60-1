using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Screen.KingdomManagement.InquiryData
{
	// Token: 0x02000134 RID: 308
	public class CreateOfficialPositionInquiryData : OfficialPositionInquiryData
	{
		// Token: 0x0600077F RID: 1919 RVA: 0x00052FC0 File Offset: 0x000511C0
		public CreateOfficialPositionInquiryData(Kingdom kingdom, string titleText, Dictionary<string, int> availableOfficialPositionLevelStrs, Dictionary<string, OfficialPosition> courtOfficialPositionStrs, bool isAffirmativeOptionShown, bool isNegativeOptionShown, string affirmativeText, string negativeText, Action<Hero, int, string, OfficialPosition, int, int, int, int> affirmativeAction, Action negativeAction, bool isPropose, Func<int, string, Hero, OfficialPosition, int, int, int, int, Tuple<bool, string>> customOfficialPositionConditon = null, string soundEventPath = "", string defaultInputText = "")
		{
			this.Kingdom = kingdom;
			this.TitleText = titleText;
			this.AvailableOfficialPositionLevelDict = availableOfficialPositionLevelStrs;
			this.CourtOfficialPositionDict = courtOfficialPositionStrs;
			this.IsAffirmativeOptionShown = isAffirmativeOptionShown;
			this.IsNegativeOptionShown = isNegativeOptionShown;
			this.AffirmativeText = affirmativeText;
			this.NegativeText = negativeText;
			this.CreateAffirmativeAction = affirmativeAction;
			this.NegativeAction = negativeAction;
			this.IsPropose = isPropose;
			this.SoundEventPath = soundEventPath;
			this.DefaultInputText = defaultInputText;
			this.CreateOfficialPositionConditon = customOfficialPositionConditon;
		}

		// Token: 0x04000356 RID: 854
		public Func<int, string, Hero, OfficialPosition, int, int, int, int, Tuple<bool, string>> CreateOfficialPositionConditon;

		// Token: 0x04000357 RID: 855
		public Action<Hero, int, string, OfficialPosition, int, int, int, int> CreateAffirmativeAction;
	}
}
