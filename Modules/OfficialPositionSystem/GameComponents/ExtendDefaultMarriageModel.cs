using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.GameComponents
{
	// Token: 0x02000182 RID: 386
	public class ExtendDefaultMarriageModel : DefaultMarriageModel
	{
		// Token: 0x06000BBD RID: 3005 RVA: 0x0006C278 File Offset: 0x0006A478
		public Dictionary<Hero, Clan> GetPreMarriageClans()
		{
			return this._preMarriageClans;
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x0006C290 File Offset: 0x0006A490
		public override Clan GetClanAfterMarriage(Hero firstHero, Hero secondHero)
		{
			bool flag = !this._hasRecordedPreMarriageClans;
			if (flag)
			{
				bool flag2 = firstHero != null && !this._preMarriageClans.ContainsKey(firstHero);
				if (flag2)
				{
					this._preMarriageClans[firstHero] = firstHero.Clan;
				}
				bool flag3 = secondHero != null && !this._preMarriageClans.ContainsKey(secondHero);
				if (flag3)
				{
					this._preMarriageClans[secondHero] = secondHero.Clan;
				}
				this._hasRecordedPreMarriageClans = true;
			}
			return (firstHero.IsHumanPlayerCharacter || (!secondHero.IsHumanPlayerCharacter && (firstHero.Clan.Leader == firstHero || (secondHero.Clan.Leader != secondHero && !firstHero.IsFemale)))) ? firstHero.Clan : secondHero.Clan;
		}

		// Token: 0x04000566 RID: 1382
		private readonly Dictionary<Hero, Clan> _preMarriageClans = new Dictionary<Hero, Clan>();

		// Token: 0x04000567 RID: 1383
		private bool _hasRecordedPreMarriageClans;
	}
}
