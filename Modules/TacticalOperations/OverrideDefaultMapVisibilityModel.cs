using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Library;

namespace YiGu.ThreeKingdoms.Modules.TacticalOperations
{
	// Token: 0x0200009B RID: 155
	[Obsolete("Replaced by YiGu.ThreeKingdoms.Modules.TKModels.GameModels.TKMapVisibilityModel")]
	public class OverrideDefaultMapVisibilityModel : DefaultMapVisibilityModel
	{
		// Token: 0x06000378 RID: 888 RVA: 0x00039DE0 File Offset: 0x00037FE0
		[Obsolete("Replaced by YiGu.ThreeKingdoms.Modules.TKModels.GameModels.TKMapVisibilityModel.GetPartySpottingDifficulty")]
		public override float GetPartySpottingDifficulty(MobileParty spottingParty, MobileParty party)
		{
			float num = 1f;
			bool flag = party != null && spottingParty != null && Campaign.Current.MapSceneWrapper.GetFaceTerrainType(party.CurrentNavigationFace) == 10;
			if (flag)
			{
				float num2 = 4f;
				bool flag2 = spottingParty.HasPerk(DefaultPerks.Scouting.KeenSight, false);
				if (flag2)
				{
					num2 += num2 * DefaultPerks.Scouting.KeenSight.PrimaryBonus;
				}
				num += num2;
			}
			bool flag3 = ((party != null) ? party.LeaderHero : null) != null && Campaign.Current.GameStarted;
			if (flag3)
			{
				TacticalContext tacticalContext;
				TacticalContext.GetTacticalContext(party.LeaderHero, out tacticalContext);
				bool flag4 = !tacticalContext.IsVisible;
				if (flag4)
				{
					num += TacticalOperationsConfig.ExtraSpottingDifficulty;
				}
			}
			return (1f / MathF.Pow((float)(party.Party.NumberOfAllMembers + party.Party.NumberOfPrisoners + 2) * 0.2f, 0.6f) + 0.94f) * num;
		}
	}
}
