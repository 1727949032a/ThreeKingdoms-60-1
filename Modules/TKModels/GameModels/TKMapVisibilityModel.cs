using System;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using YiGu.ThreeKingdoms.Modules.CultureFeats;
using YiGu.ThreeKingdoms.Modules.TacticalOperations;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.TKModels.GameModels
{
	// Token: 0x02000066 RID: 102
	public class TKMapVisibilityModel : DefaultMapVisibilityModel
	{
		// Token: 0x06000233 RID: 563 RVA: 0x0001F9B0 File Offset: 0x0001DBB0
		public override ExplainedNumber GetPartySpottingRange(MobileParty party, bool includeDescriptions = false)
		{
			ExplainedNumber partySpottingRange = base.GetPartySpottingRange(party, includeDescriptions);
			try
			{
				TerrainType faceTerrainType = Campaign.Current.MapSceneWrapper.GetFaceTerrainType(party.CurrentNavigationFace);
				bool flag = faceTerrainType == 10 && PartyBaseHelper.HasFeat(party.Party, YiguCulturalFeats.JingzhouForestSpeedFeat);
				if (flag)
				{
					partySpottingRange.AddFactor(YiguCulturalFeats.JingzhouForestSpeedFeat.EffectBonus, YiguCulturalFeats.JingzhouForestSpeedFeat.Description);
				}
				else
				{
					bool flag2 = faceTerrainType == 10 && PartyBaseHelper.HasFeat(party.Party, YiguCulturalFeats.YizhouForestSpeedFeat);
					if (flag2)
					{
						partySpottingRange.AddFactor(YiguCulturalFeats.YizhouForestSpeedFeat.EffectBonus, YiguCulturalFeats.YizhouForestSpeedFeat.Description);
					}
				}
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error(ex, ex.Message);
			}
			return partySpottingRange;
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0001FA88 File Offset: 0x0001DC88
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
