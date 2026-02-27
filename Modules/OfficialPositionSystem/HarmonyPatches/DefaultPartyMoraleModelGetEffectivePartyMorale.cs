using System;
using HarmonyLib;
using Serilog;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.HarmonyPatches
{
	// Token: 0x0200016D RID: 365
	[HarmonyPatch(typeof(DefaultPartyMoraleModel))]
	public class DefaultPartyMoraleModelGetEffectivePartyMorale
	{
		// Token: 0x06000B85 RID: 2949 RVA: 0x0006A1D8 File Offset: 0x000683D8
		[HarmonyPrefix]
		[HarmonyPatch(typeof(DefaultPartyMoraleModel), "GetEffectivePartyMorale")]
		public static void Prefix(MobileParty mobileParty, ref ExplainedNumber __result)
		{
			try
			{
				bool flag = mobileParty == null;
				if (flag)
				{
					TKLog.Instance.Error("MobileParty is null in GetEffectivePartyMorale Prefix");
				}
				else
				{
					bool flag2 = mobileParty.MemberRoster == null || mobileParty.MemberRoster.Count == 0;
					if (flag2)
					{
						TKLog.Instance.Debug(string.Format("MobileParty {0} 名册为空/无效，跳过士气加成", mobileParty.Name));
					}
					else
					{
						bool flag3 = TKCampaign.Current == null;
						if (flag3)
						{
							TKLog.Instance.Error("TKCampaign.Current is null in GetEffectivePartyMorale Prefix");
						}
						else
						{
							OfficialPositionJunSiMaBehavior junSiMa = TKCampaign.Current.JunSiMa;
							bool flag4 = junSiMa == null;
							if (flag4)
							{
								TKLog.Instance.Error("JunSiMaBehavior is null in GetEffectivePartyMorale Prefix");
							}
							else
							{
								OfficialPositionEnrollPartyBehavior playerCampSystem = TKCampaign.Current.PlayerCampSystem;
								bool flag5 = playerCampSystem == null;
								if (flag5)
								{
									TKLog.Instance.Error("PlayerCampSystem is null in GetEffectivePartyMorale Prefix");
								}
								else
								{
									PartyBase partyToFollow = playerCampSystem.PartyToFollow;
									bool flag6 = partyToFollow != null && partyToFollow.MobileParty != null && playerCampSystem.PartyToFollow.MobileParty.MemberRoster != null && playerCampSystem.PartyToFollow.MobileParty.MemberRoster.Count > 0;
									bool flag7 = (flag6 && mobileParty.Party == playerCampSystem.PartyToFollow) || mobileParty == MobileParty.MainParty;
									if (flag7)
									{
										bool flag8 = playerCampSystem.IsPlayerFlaggedWith(EnrollPartyConstants.PLAYER_DOING_SENTRY);
										if (flag8)
										{
											float num = junSiMa.GetSentryWinningStreakMoraleBonusFactor();
											num = MathF.Clamp(num, -100f, 100f);
											__result.Add(num, new TextObject("哨騎先鋒連勝", null), null);
										}
									}
									else
									{
										bool flag9 = junSiMa.IsRecentlyEncounteredEnemyMobileParty(mobileParty);
										if (flag9)
										{
											float num2 = junSiMa.GetEnemyMoraleBonusFactor(mobileParty);
											num2 = MathF.Clamp(num2, -100f, 100f);
											__result.Add(num2, new TextObject("哨騎先鋒戰", null), null);
										}
									}
								}
							}
						}
					}
				}
			}
			catch (IndexOutOfRangeException ex)
			{
				ILogger instance = TKLog.Instance;
				string format = " Prefix 数组越界：{0}，部队名称：{1}，名册长度：{2}，堆栈：{3}";
				object[] array = new object[4];
				array[0] = ex.Message;
				array[1] = ((mobileParty != null) ? mobileParty.Name : null);
				int num3 = 2;
				int? num4;
				if (mobileParty == null)
				{
					num4 = null;
				}
				else
				{
					TroopRoster memberRoster = mobileParty.MemberRoster;
					num4 = ((memberRoster != null) ? new int?(memberRoster.Count) : null);
				}
				array[num3] = num4;
				array[3] = ex.StackTrace;
				instance.Error(string.Format(format, array));
			}
			catch (NullReferenceException ex2)
			{
				TKLog.Instance.Error(string.Format(" Prefix 空引用：{0}，部队名称：{1}，堆栈：{2}", ex2.Message, (mobileParty != null) ? mobileParty.Name : null, ex2.StackTrace));
			}
			catch (Exception ex3)
			{
				TKLog.Instance.Error(string.Format(" Prefix 未知错误：{0}，部队名称：{1}，堆栈：{2}", ex3.Message, (mobileParty != null) ? mobileParty.Name : null, ex3.StackTrace));
			}
		}
	}
}
