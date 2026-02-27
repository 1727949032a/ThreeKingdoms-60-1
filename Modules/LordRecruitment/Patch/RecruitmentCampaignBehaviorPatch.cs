using System;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace YiGu.ThreeKingdoms.Modules.LordRecruitment.Patch
{
	// Token: 0x020001E1 RID: 481
	[HarmonyPatch(typeof(RecruitmentCampaignBehavior))]
	public class RecruitmentCampaignBehaviorPatch
	{
		// Token: 0x06000F15 RID: 3861 RVA: 0x0008D960 File Offset: 0x0008BB60
		[HarmonyPrefix]
		[HarmonyPatch("UpdateVolunteersOfNotablesInSettlement")]
		public static bool Prefix(RecruitmentCampaignBehavior __instance, Settlement settlement)
		{
			bool flag = (settlement.IsTown && !settlement.Town.InRebelliousState) || (settlement.IsVillage && !settlement.Village.Bound.Town.InRebelliousState);
			if (flag)
			{
				foreach (Hero hero in settlement.Notables)
				{
					bool flag2 = hero.CanHaveRecruits && hero.IsAlive;
					if (flag2)
					{
						bool flag3 = false;
						CharacterObject basicVolunteer = Campaign.Current.Models.VolunteerModel.GetBasicVolunteer(hero);
						for (int i = 0; i < 6; i++)
						{
							bool flag4 = MBRandom.RandomFloat < Campaign.Current.Models.VolunteerModel.GetDailyVolunteerProductionProbability(hero, i, settlement);
							if (flag4)
							{
								CharacterObject characterObject = hero.VolunteerTypes[i];
								bool flag5 = characterObject == null;
								if (flag5)
								{
									hero.VolunteerTypes[i] = basicVolunteer;
									flag3 = true;
								}
								else
								{
									bool flag6 = characterObject.UpgradeTargets.Length != 0 && characterObject.Tier < Campaign.Current.Models.VolunteerModel.MaxVolunteerTier;
									if (flag6)
									{
										float num = MathF.Log(hero.Power / (float)characterObject.Tier, 2f) * 0.01f;
										bool flag7 = MBRandom.RandomFloat < num;
										if (flag7)
										{
											hero.VolunteerTypes[i] = characterObject.UpgradeTargets[MBRandom.RandomInt(characterObject.UpgradeTargets.Length)];
											bool flag8 = settlement.OwnerClan.MapFaction != Hero.MainHero.MapFaction;
											if (flag8)
											{
												CharacterObject characterObject2 = CharacterObject.Find("sili_sol_2001");
												for (int j = 0; j < characterObject.UpgradeTargets.Length; j++)
												{
													bool flag9 = characterObject.UpgradeTargets[j] == characterObject2;
													if (flag9)
													{
														hero.VolunteerTypes[i] = characterObject2;
														break;
													}
												}
											}
											flag3 = true;
										}
									}
								}
							}
						}
						bool flag10 = flag3;
						if (flag10)
						{
							CharacterObject[] volunteerTypes = hero.VolunteerTypes;
							for (int k = 1; k < 6; k++)
							{
								CharacterObject characterObject3 = volunteerTypes[k];
								bool flag11 = characterObject3 != null;
								if (flag11)
								{
									int num2 = 0;
									int num3 = k - 1;
									CharacterObject characterObject4 = volunteerTypes[num3];
									while (num3 >= 0 && (characterObject4 == null || (float)characterObject3.Level + (characterObject3.IsMounted ? 0.5f : 0f) < (float)characterObject4.Level + (characterObject4.IsMounted ? 0.5f : 0f)))
									{
										bool flag12 = characterObject4 == null;
										if (flag12)
										{
											num3--;
											num2++;
											bool flag13 = num3 >= 0;
											if (flag13)
											{
												characterObject4 = volunteerTypes[num3];
											}
										}
										else
										{
											volunteerTypes[num3 + 1 + num2] = characterObject4;
											num3--;
											num2 = 0;
											bool flag14 = num3 >= 0;
											if (flag14)
											{
												characterObject4 = volunteerTypes[num3];
											}
										}
									}
									volunteerTypes[num3 + 1 + num2] = characterObject3;
								}
							}
						}
					}
				}
			}
			return false;
		}
	}
}
