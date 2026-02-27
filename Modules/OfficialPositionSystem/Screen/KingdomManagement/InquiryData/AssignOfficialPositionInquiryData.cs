using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Screen.KingdomManagement.InquiryData
{
	// Token: 0x02000133 RID: 307
	public class AssignOfficialPositionInquiryData : UpdateOfficialPositionInquiryData
	{
		// Token: 0x0600077E RID: 1918 RVA: 0x00052F1C File Offset: 0x0005111C
		public AssignOfficialPositionInquiryData(Kingdom kingdom, OfficialPosition currentOP, Hero heroInThisOP, bool isPropose, string titleText, Dictionary<string, int> availableOfficialPositionLevelStrs, Dictionary<string, OfficialPosition> courtOfficialPositionStrs, bool isAffirmativeOptionShown, bool isNegativeOptionShown, string affirmativeText, string negativeText, Action<OfficialPosition, Hero, Hero, int> affirmativeAction, Action negativeAction, Func<Hero, Hero, int, Tuple<bool, string>> assignOfficialPositionConditon = null, string soundEventPath = "", string defaultInputText = "") : base(kingdom, currentOP, heroInThisOP, isPropose, titleText, availableOfficialPositionLevelStrs, courtOfficialPositionStrs, isAffirmativeOptionShown, isNegativeOptionShown, affirmativeText, negativeText, negativeAction, soundEventPath, defaultInputText)
		{
			this.AssignOfficialPositionConditon = assignOfficialPositionConditon;
			this.AssignAffirmativeAction = affirmativeAction;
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

		// Token: 0x04000354 RID: 852
		public Func<Hero, Hero, int, Tuple<bool, string>> AssignOfficialPositionConditon;

		// Token: 0x04000355 RID: 853
		public Action<OfficialPosition, Hero, Hero, int> AssignAffirmativeAction;
	}
}
