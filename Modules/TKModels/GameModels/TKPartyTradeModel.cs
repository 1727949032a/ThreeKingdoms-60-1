using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.Library;
using YiGu.ThreeKingdoms.Modules.CultureFeats;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.TKModels.GameModels
{
	// Token: 0x0200006B RID: 107
	public class TKPartyTradeModel : DefaultPartyTradeModel
	{
		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600024E RID: 590 RVA: 0x00021DD0 File Offset: 0x0001FFD0
		public override int SmallCaravanFormingCostForPlayer
		{
			get
			{
				int result;
				try
				{
					bool flag = CharacterObject.PlayerCharacter.Culture.HasFeat(YiguCulturalFeats.YongliangCaravanCostFeat);
					if (flag)
					{
						result = MathF.Round(15000f * YiguCulturalFeats.YongliangCaravanCostFeat.EffectBonus);
					}
					else
					{
						result = (CharacterObject.PlayerCharacter.Culture.HasFeat(YiguCulturalFeats.YuzhouCaravanCostFeat) ? MathF.Round(15000f * YiguCulturalFeats.YuzhouCaravanCostFeat.EffectBonus) : 15000);
					}
				}
				catch (Exception ex)
				{
					TKLog.Instance.Error(ex, ex.Message);
					result = base.SmallCaravanFormingCostForPlayer;
				}
				return result;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600024F RID: 591 RVA: 0x00021E74 File Offset: 0x00020074
		public override int LargeCaravanFormingCostForPlayer
		{
			get
			{
				int result;
				try
				{
					bool flag = CharacterObject.PlayerCharacter.Culture.HasFeat(YiguCulturalFeats.YongliangCaravanCostFeat);
					if (flag)
					{
						result = MathF.Round(22500f * YiguCulturalFeats.YongliangCaravanCostFeat.EffectBonus);
					}
					else
					{
						result = (CharacterObject.PlayerCharacter.Culture.HasFeat(YiguCulturalFeats.YuzhouCaravanCostFeat) ? MathF.Round(22500f * YiguCulturalFeats.YuzhouCaravanCostFeat.EffectBonus) : 22500);
					}
				}
				catch (Exception ex)
				{
					TKLog.Instance.Error(ex, ex.Message);
					result = base.LargeCaravanFormingCostForPlayer;
				}
				return result;
			}
		}
	}
}
