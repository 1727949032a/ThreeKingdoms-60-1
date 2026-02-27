using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.TKModels.GameModels
{
	// Token: 0x02000064 RID: 100
	public class TKDefaultPartyTrainingModel : DefaultPartyTrainingModel
	{
		// Token: 0x0600022F RID: 559 RVA: 0x0001F7C4 File Offset: 0x0001D9C4
		public override ExplainedNumber GetEffectiveDailyExperience(MobileParty mobileParty, TroopRosterElement troop)
		{
			bool flag = mobileParty == null;
			ExplainedNumber result;
			if (flag)
			{
				TKLog.Instance.Warning("mobileParty is null, return 0 exp");
				result = new ExplainedNumber(0f, false, null);
			}
			else
			{
				bool flag2 = troop.Character == null;
				if (flag2)
				{
					TKLog.Instance.Warning("troop.Character is null, invalid roster element, return 0 exp");
					result = new ExplainedNumber(0f, false, null);
				}
				else
				{
					bool flag3 = mobileParty.MemberRoster == null || mobileParty.MemberRoster.Count == 0;
					if (flag3)
					{
						TKLog.Instance.Warning(string.Format("mobileParty {0} has no valid member roster, return 0 exp", mobileParty.Name));
						result = new ExplainedNumber(0f, false, null);
					}
					else
					{
						try
						{
							result = base.GetEffectiveDailyExperience(mobileParty, troop);
						}
						catch (NullReferenceException ex)
						{
							TKLog.Instance.Error("NullReferenceException: " + ex.Message + ", StackTrace: " + ex.StackTrace);
							result = new ExplainedNumber(0f, false, null);
						}
						catch (Exception ex2)
						{
							TKLog.Instance.Error("has err: " + ex2.Message + ", StackTrace: " + ex2.StackTrace);
							result = new ExplainedNumber(0f, false, null);
						}
					}
				}
			}
			return result;
		}
	}
}
