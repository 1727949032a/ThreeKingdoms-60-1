using System;
using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v1;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.PerSave;
using TaleWorlds.CampaignSystem;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Config
{
	// Token: 0x020001AB RID: 427
	public sealed class CongJunXingMCMUISettings : AttributePerSaveSettings<CongJunXingMCMUISettings>
	{
		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000C6F RID: 3183 RVA: 0x00070535 File Offset: 0x0006E735
		public override string Id
		{
			get
			{
				return "TK_EnlistAsSoldier";
			}
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000C70 RID: 3184 RVA: 0x0007053C File Offset: 0x0006E73C
		public override string DisplayName
		{
			get
			{
				return "从军行";
			}
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000C71 RID: 3185 RVA: 0x00070543 File Offset: 0x0006E743
		public override string FolderName
		{
			get
			{
				return "从军行";
			}
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000C72 RID: 3186 RVA: 0x0007054A File Offset: 0x0006E74A
		// (set) Token: 0x06000C73 RID: 3187 RVA: 0x0007055C File Offset: 0x0006E75C
		[SettingProperty("哨骑 - 最小触发间隔", 1, 24, Order = 0, RequireRestart = false, HintText = "哨骑战斗的最低战斗触发时间间隔（小时）。")]
		[SettingPropertyGroup("哨骑")]
		public int PlayerAsSentryEncounterEnemyNextPollMin
		{
			get
			{
				return Campaign.Current.JunSiMa().Sentry_EncounterEnemy_MinPollHour;
			}
			set
			{
				Campaign.Current.JunSiMa().Sentry_EncounterEnemy_MinPollHour = value;
				bool flag = value >= this.PlayerAsSentryEncounterEnemyNextPollMax;
				if (flag)
				{
					this.PlayerAsSentryEncounterEnemyNextPollMax = value + 1;
				}
			}
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000C74 RID: 3188 RVA: 0x00070597 File Offset: 0x0006E797
		// (set) Token: 0x06000C75 RID: 3189 RVA: 0x000705A8 File Offset: 0x0006E7A8
		[SettingProperty("哨骑 - 最大触发间隔", 2, 48, Order = 1, RequireRestart = false, HintText = "哨骑战斗的最高战斗触发时间间隔（小时）。")]
		[SettingPropertyGroup("哨骑")]
		public int PlayerAsSentryEncounterEnemyNextPollMax
		{
			get
			{
				return Campaign.Current.JunSiMa().Sentry_EncounterEnemy_MaxPollHour;
			}
			set
			{
				Campaign.Current.JunSiMa().Sentry_EncounterEnemy_MaxPollHour = value;
				bool flag = value <= this.PlayerAsSentryEncounterEnemyNextPollMin;
				if (flag)
				{
					this.PlayerAsSentryEncounterEnemyNextPollMin = value - 1;
				}
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06000C76 RID: 3190 RVA: 0x000705E3 File Offset: 0x0006E7E3
		// (set) Token: 0x06000C77 RID: 3191 RVA: 0x000705F4 File Offset: 0x0006E7F4
		[SettingPropertyFloatingInteger("哨骑 - 战损临界点", 0.2f, 0.8f, "0.00", Order = 2, RequireRestart = false, HintText = "当一次哨骑战斗损失超过该比例的士卒，中军大营会考虑给与士卒补充。")]
		[SettingPropertyGroup("哨骑")]
		public float Sentry_CasualtiesRatioThreshold
		{
			get
			{
				return Campaign.Current.JunSiMa().Sentry_CasualtiesRatioThreshold;
			}
			set
			{
				Campaign.Current.JunSiMa().Sentry_CasualtiesRatioThreshold = value;
			}
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000C78 RID: 3192 RVA: 0x00070607 File Offset: 0x0006E807
		// (set) Token: 0x06000C79 RID: 3193 RVA: 0x00070618 File Offset: 0x0006E818
		[SettingPropertyFloatingInteger("哨骑 - 连胜行军速度加成", 0.001f, 1f, "0.00", Order = 3, RequireRestart = false, HintText = "哨骑战斗每一次连胜后，给与己方部队行军速度的加成。")]
		[SettingPropertyGroup("哨骑")]
		public float Sentry_WinningStreakPartySpeedBonus
		{
			get
			{
				return Campaign.Current.JunSiMa().Sentry_WinningStreakPartySpeedBonus;
			}
			set
			{
				Campaign.Current.JunSiMa().Sentry_WinningStreakPartySpeedBonus = value;
			}
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000C7A RID: 3194 RVA: 0x0007062B File Offset: 0x0006E82B
		// (set) Token: 0x06000C7B RID: 3195 RVA: 0x0007063C File Offset: 0x0006E83C
		[SettingPropertyFloatingInteger("哨骑 - 敌方行军速度减益", 0f, 5f, "0.00", Order = 4, RequireRestart = false, HintText = "击败敌方哨骑后，敌军的行军速度减益基数。")]
		[SettingPropertyGroup("哨骑")]
		public float Sentry_EnemyPartySpeedDebuff
		{
			get
			{
				return Campaign.Current.JunSiMa().Sentry_EnemyPartySpeedDebuff;
			}
			set
			{
				Campaign.Current.JunSiMa().Sentry_EnemyPartySpeedDebuff = value;
			}
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000C7C RID: 3196 RVA: 0x0007064F File Offset: 0x0006E84F
		// (set) Token: 0x06000C7D RID: 3197 RVA: 0x00070660 File Offset: 0x0006E860
		[SettingPropertyFloatingInteger("哨骑 - 连胜士气加成", 0f, 5f, "0.00", Order = 5, RequireRestart = false, HintText = "哨骑战斗每一次连胜后，给与己方部队士气的加成。")]
		[SettingPropertyGroup("哨骑")]
		public float Sentry_WinningStreakPartyMoraleBonus
		{
			get
			{
				return Campaign.Current.JunSiMa().Sentry_WinningStreakPartyMoraleBonus;
			}
			set
			{
				Campaign.Current.JunSiMa().Sentry_WinningStreakPartyMoraleBonus = value;
			}
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000C7E RID: 3198 RVA: 0x00070673 File Offset: 0x0006E873
		// (set) Token: 0x06000C7F RID: 3199 RVA: 0x00070684 File Offset: 0x0006E884
		[SettingPropertyFloatingInteger("哨骑 - 敌方士气减益", 0f, 10f, "0.00", Order = 6, RequireRestart = false, HintText = "击败敌方哨骑后，敌军的士气减益基数。")]
		[SettingPropertyGroup("哨骑")]
		public float Sentry_EnemyPartyMoraleDebuff
		{
			get
			{
				return Campaign.Current.JunSiMa().Sentry_EnemyPartyMoraleDebuff;
			}
			set
			{
				Campaign.Current.JunSiMa().Sentry_EnemyPartyMoraleDebuff = value;
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000C80 RID: 3200 RVA: 0x00070697 File Offset: 0x0006E897
		// (set) Token: 0x06000C81 RID: 3201 RVA: 0x000706A8 File Offset: 0x0006E8A8
		[SettingProperty("哨骑 - 敌方主队最小规模", 10, 120, Order = 7, RequireRestart = false, HintText = "仅在敌方主队士兵规模超过该值后，才能够触发哨骑战斗。")]
		[SettingPropertyGroup("哨骑")]
		public int Sentry_MinEnemyRegularCount
		{
			get
			{
				return Campaign.Current.JunSiMa().Sentry_MinEnemyRegularCount;
			}
			set
			{
				Campaign.Current.JunSiMa().Sentry_MinEnemyRegularCount = value;
			}
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000C82 RID: 3202 RVA: 0x000706BB File Offset: 0x0006E8BB
		// (set) Token: 0x06000C83 RID: 3203 RVA: 0x000706CC File Offset: 0x0006E8CC
		[SettingProperty("操练 - 最少耗时", 1, 12, Order = 8, RequireRestart = false, HintText = "操练完成的最少时辰。")]
		[SettingPropertyGroup("营中操练")]
		public int TrainingInCamp_MinHour
		{
			get
			{
				return Campaign.Current.JunSiMa().TrainingInCamp_MinHour;
			}
			set
			{
				Campaign.Current.JunSiMa().TrainingInCamp_MinHour = value;
				bool flag = value >= this.TrainingInCamp_MaxHour;
				if (flag)
				{
					this.TrainingInCamp_MaxHour = value + 1;
				}
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000C84 RID: 3204 RVA: 0x00070707 File Offset: 0x0006E907
		// (set) Token: 0x06000C85 RID: 3205 RVA: 0x00070718 File Offset: 0x0006E918
		[SettingProperty("操练 - 最多耗时", 2, 24, Order = 9, RequireRestart = false, HintText = "操练完成的最多时辰。")]
		[SettingPropertyGroup("营中操练")]
		public int TrainingInCamp_MaxHour
		{
			get
			{
				return Campaign.Current.JunSiMa().TrainingInCamp_MaxHour;
			}
			set
			{
				Campaign.Current.JunSiMa().TrainingInCamp_MaxHour = value;
				bool flag = value <= this.TrainingInCamp_MinHour;
				if (flag)
				{
					this.TrainingInCamp_MinHour = value - 1;
				}
			}
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000C86 RID: 3206 RVA: 0x00070753 File Offset: 0x0006E953
		// (set) Token: 0x06000C87 RID: 3207 RVA: 0x0007075B File Offset: 0x0006E95B
		[SettingProperty("操练 - 经验值获取难度", 1, 10, Order = 10, RequireRestart = false, HintText = "每一次训练获取经验值的难度。")]
		[SettingPropertyGroup("营中操练")]
		public int TrainingInCamp_GainXpDifficulty { get; set; } = 5;

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06000C88 RID: 3208 RVA: 0x00070764 File Offset: 0x0006E964
		// (set) Token: 0x06000C89 RID: 3209 RVA: 0x00070775 File Offset: 0x0006E975
		[SettingProperty("操练 - 突破能力上限难度", 1, 10, Order = 10, RequireRestart = false, HintText = "多次训练后，突破自身当前技能上限的难度。")]
		[SettingPropertyGroup("营中操练")]
		public int TrainingInCamp_BreakSkillLimitDifficulty
		{
			get
			{
				return Campaign.Current.JunSiMa().TrainingInCamp_BreakSkillLimitDifficulty;
			}
			set
			{
				Campaign.Current.JunSiMa().TrainingInCamp_BreakSkillLimitDifficulty = value;
			}
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000C8A RID: 3210 RVA: 0x00070789 File Offset: 0x0006E989
		// (set) Token: 0x06000C8B RID: 3211 RVA: 0x0007079C File Offset: 0x0006E99C
		[SettingProperty("狩猎 - 最少耗时", 1, 12, Order = 10, RequireRestart = false, HintText = "逡巡狩猎完成的最少时辰。")]
		[SettingPropertyGroup("营周狩猎")]
		public int Hunting_MinHour
		{
			get
			{
				return Campaign.Current.JunXuGuan().Hunting_MinHour;
			}
			set
			{
				Campaign.Current.JunXuGuan().Hunting_MinHour = value;
				bool flag = value >= this.Hunting_MaxHour;
				if (flag)
				{
					this.Hunting_MaxHour = value + 1;
				}
			}
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06000C8C RID: 3212 RVA: 0x000707D7 File Offset: 0x0006E9D7
		// (set) Token: 0x06000C8D RID: 3213 RVA: 0x000707E8 File Offset: 0x0006E9E8
		[SettingProperty("狩猎 - 最多耗时", 2, 24, Order = 11, RequireRestart = false, HintText = "逡巡狩猎完成的最多时辰。")]
		[SettingPropertyGroup("营周狩猎")]
		public int Hunting_MaxHour
		{
			get
			{
				return Campaign.Current.JunXuGuan().Hunting_MaxHour;
			}
			set
			{
				Campaign.Current.JunXuGuan().Hunting_MaxHour = value;
				bool flag = value <= this.Hunting_MinHour;
				if (flag)
				{
					this.Hunting_MinHour = value - 1;
				}
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06000C8E RID: 3214 RVA: 0x00070823 File Offset: 0x0006EA23
		// (set) Token: 0x06000C8F RID: 3215 RVA: 0x0007082B File Offset: 0x0006EA2B
		[SettingProperty("锻造技巧要求", 10, 200, Order = 12, RequireRestart = false, HintText = "锻造出正向词条对玩家锻造技能的要求难度。")]
		[SettingPropertyGroup("协助修理武备")]
		public int RepairWeaponArmor_CraftingLevelRequirement_Difficulty { get; set; } = 50;

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000C90 RID: 3216 RVA: 0x00070834 File Offset: 0x0006EA34
		// (set) Token: 0x06000C91 RID: 3217 RVA: 0x00070848 File Offset: 0x0006EA48
		[SettingProperty("修理武备 - 最少耗时", 2, 24, Order = 13, RequireRestart = false, HintText = "协助修理武备完成的最少时辰。")]
		[SettingPropertyGroup("协助修理武备")]
		public int RepairWeaponArmor_MinHour
		{
			get
			{
				return Campaign.Current.JunXuGuan().RepairWeaponArmor_MinHour;
			}
			set
			{
				Campaign.Current.JunXuGuan().RepairWeaponArmor_MinHour = value;
				bool flag = value >= this.RepairWeaponArmor_MaxHour;
				if (flag)
				{
					this.RepairWeaponArmor_MaxHour = value + 1;
				}
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000C92 RID: 3218 RVA: 0x00070883 File Offset: 0x0006EA83
		// (set) Token: 0x06000C93 RID: 3219 RVA: 0x00070894 File Offset: 0x0006EA94
		[SettingProperty("修理武备 - 最多耗时", 4, 36, Order = 14, RequireRestart = false, HintText = "协助修理武备完成的最多时辰。")]
		[SettingPropertyGroup("协助修理武备")]
		public int RepairWeaponArmor_MaxHour
		{
			get
			{
				return Campaign.Current.JunXuGuan().RepairWeaponArmor_MaxHour;
			}
			set
			{
				Campaign.Current.JunXuGuan().RepairWeaponArmor_MaxHour = value;
				bool flag = value <= this.RepairWeaponArmor_MinHour;
				if (flag)
				{
					this.RepairWeaponArmor_MinHour = value - 1;
				}
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000C94 RID: 3220 RVA: 0x000708CF File Offset: 0x0006EACF
		// (set) Token: 0x06000C95 RID: 3221 RVA: 0x000708D7 File Offset: 0x0006EAD7
		[SettingProperty("单次服役日数", 1, 21, Order = 15, RequireRestart = false, HintText = "在标准情况下，单次服役日数超过N天后，可以允许玩家告假省亲。")]
		[SettingPropertyGroup("告假省亲")]
		public int Vacation_StandardAtServiceDays { get; set; } = 6;

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000C96 RID: 3222 RVA: 0x000708E0 File Offset: 0x0006EAE0
		// (set) Token: 0x06000C97 RID: 3223 RVA: 0x000708E8 File Offset: 0x0006EAE8
		[SettingProperty("单次告假日数", 1, 7, Order = 16, RequireRestart = false, HintText = "在标准情况下，单次告假省亲可以允许玩家自由活动N天。")]
		[SettingPropertyGroup("告假省亲")]
		public int Vacation_StandardVacationDays { get; set; } = 3;
	}
}
