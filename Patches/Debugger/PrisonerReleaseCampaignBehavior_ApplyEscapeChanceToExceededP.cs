using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Patches.Debugger
{
	// Token: 0x02000043 RID: 67
	[HarmonyPatch(typeof(PrisonerReleaseCampaignBehavior))]
	public class PrisonerReleaseCampaignBehavior_ApplyEscapeChanceToExceededPrisoners_Patch
	{
		// Token: 0x060000EB RID: 235 RVA: 0x000115EC File Offset: 0x0000F7EC
		[HarmonyPatch("ApplyEscapeChanceToExceededPrisoners")]
		[HarmonyPrefix]
		public static bool Prefix(PrisonerReleaseCampaignBehavior __instance, CharacterObject character, MobileParty capturerParty)
		{
			bool flag = __instance == null;
			bool result;
			if (flag)
			{
				TKLog.Instance.Warning("PrisonerReleaseCampaignBehavior实例为空，跳过补丁");
				result = true;
			}
			else
			{
				bool flag2 = character == null;
				if (flag2)
				{
					TKLog.Instance.Warning("囚犯CharacterObject为空，跳过补丁");
					result = true;
				}
				else
				{
					bool flag3 = capturerParty == null || !capturerParty.IsActive;
					if (flag3)
					{
						TKLog.Instance.Warning("关押部队无效（null/已销毁），跳过补丁");
						result = true;
					}
					else
					{
						try
						{
							ExplainedNumber explainedNumber;
							explainedNumber..ctor(0.1f, false, null);
							bool flag4 = capturerParty.HasPerk(DefaultPerks.Athletics.Stamina, true);
							if (flag4)
							{
								explainedNumber.AddFactor(-0.1f, DefaultPerks.Athletics.Stamina.Name);
								TKLog.Instance.Debug(string.Format("部队{0}拥有耐力特长，囚犯逃脱概率降低10%", capturerParty.Name));
							}
							bool flag5 = capturerParty.IsGarrison || capturerParty.IsMilitia;
							bool isPlayerCharacter = character.IsPlayerCharacter;
							bool flag6 = flag5 || isPlayerCharacter;
							if (flag6)
							{
								result = false;
							}
							else
							{
								bool flag7 = MBRandom.RandomFloat < explainedNumber.ResultNumber;
								if (flag7)
								{
									TKLog.Instance.Debug(string.Format("囚犯{0}逃脱概率判定通过（概率：{1:P2}）", character.Name, explainedNumber.ResultNumber));
									bool isHero = character.IsHero;
									if (isHero)
									{
										Hero heroObject = character.HeroObject;
										bool flag8 = heroObject != null;
										if (flag8)
										{
											EndCaptivityAction.ApplyByEscape(heroObject, null);
											TKLog.Instance.Debug(string.Format("英雄囚犯{0}成功逃脱", heroObject.Name));
										}
										return false;
									}
									bool flag9 = capturerParty.PrisonRoster != null;
									if (flag9)
									{
										int troopCount = capturerParty.PrisonRoster.GetTroopCount(character);
										bool flag10 = troopCount > 0;
										if (flag10)
										{
											capturerParty.PrisonRoster.AddToCounts(character, -1, false, 0, 0, true, -1);
											TKLog.Instance.Debug(string.Format("普通囚犯{0}逃脱，剩余数量：{1}", character.Name, troopCount - 1));
										}
										else
										{
											TKLog.Instance.Warning(string.Format("囚犯{0}数量为0，无法扣除", character.Name));
										}
									}
									else
									{
										TKLog.Instance.Warning(string.Format("部队{0}的PrisonRoster为空，无法执行逃脱操作", capturerParty.Name));
									}
								}
								result = false;
							}
						}
						catch (Exception ex)
						{
							TKLog.Instance.Error(string.Format("囚犯逃脱补丁执行异常：{0}\n堆栈：{1}", ex, ex.StackTrace));
							result = true;
						}
					}
				}
			}
			return result;
		}
	}
}
