using System;
using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v1;
using MCM.Abstractions.Base.PerSave;
using TaleWorlds.CampaignSystem;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.CampaignBehaviors;

namespace YiGu.ThreeKingdoms.Modules.SpecialitySystem.Config
{
	// Token: 0x020000C2 RID: 194
	internal sealed class SpecialityMCMUISettings : AttributePerSaveSettings<SpecialityMCMUISettings>
	{
		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x0003FC43 File Offset: 0x0003DE43
		public override string Id
		{
			get
			{
				return "TK_Speciality";
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000457 RID: 1111 RVA: 0x0003FC4A File Offset: 0x0003DE4A
		public override string DisplayName
		{
			get
			{
				return "英才特性";
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000458 RID: 1112 RVA: 0x0003FC51 File Offset: 0x0003DE51
		public override string FolderName
		{
			get
			{
				return "英才特性";
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000459 RID: 1113 RVA: 0x0003FC58 File Offset: 0x0003DE58
		// (set) Token: 0x0600045A RID: 1114 RVA: 0x0003FC69 File Offset: 0x0003DE69
		[SettingProperty("战斗胜利方-经验获取难度", 1, 10, Order = 0, RequireRestart = false, HintText = "NPC以及玩家，战斗后作为胜利方获取经验值的难度。")]
		[SettingPropertyGroup("特性成长难度")]
		public int Speciality_Exp_Gain_Winner_Difficulty
		{
			get
			{
				return Campaign.Current.SpecialityAiComponent().WinnerSideSpecialityExpGainDifficulty;
			}
			set
			{
				Campaign.Current.SpecialityAiComponent().WinnerSideSpecialityExpGainDifficulty = value;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600045B RID: 1115 RVA: 0x0003FC7C File Offset: 0x0003DE7C
		// (set) Token: 0x0600045C RID: 1116 RVA: 0x0003FC8D File Offset: 0x0003DE8D
		[SettingProperty("战斗败北方-经验获取难度", 1, 10, Order = 1, RequireRestart = false, HintText = "NPC以及玩家，战斗后作为败北方获取经验值的难度。")]
		[SettingPropertyGroup("特性成长难度")]
		public int Speciality_Exp_Gain_Loser_Difficulty
		{
			get
			{
				return Campaign.Current.SpecialityAiComponent().LoserSideSpecialityExpGainDifficulty;
			}
			set
			{
				Campaign.Current.SpecialityAiComponent().LoserSideSpecialityExpGainDifficulty = value;
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x0600045D RID: 1117 RVA: 0x0003FCA0 File Offset: 0x0003DEA0
		// (set) Token: 0x0600045E RID: 1118 RVA: 0x0003FCB7 File Offset: 0x0003DEB7
		[SettingProperty("2级", 20, 2000, Order = 2, RequireRestart = false, HintText = "NPC以及玩家，某特性升级至等级2所需战斗经验值。")]
		[SettingPropertyGroup("特性等级")]
		public int Speciality_Level_1_Exp
		{
			get
			{
				return TKCampaign.Current.SpecialitySystem.LevelToExpDict[1];
			}
			set
			{
				TKCampaign.Current.SpecialitySystem.LevelToExpDict[1] = value;
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x0600045F RID: 1119 RVA: 0x0003FCD0 File Offset: 0x0003DED0
		// (set) Token: 0x06000460 RID: 1120 RVA: 0x0003FCE7 File Offset: 0x0003DEE7
		[SettingProperty("3级", 20, 2000, Order = 3, RequireRestart = false, HintText = "NPC以及玩家，某特性升级至等级3所需战斗经验值。")]
		[SettingPropertyGroup("特性等级")]
		public int Speciality_Level_2_Exp
		{
			get
			{
				return TKCampaign.Current.SpecialitySystem.LevelToExpDict[2];
			}
			set
			{
				TKCampaign.Current.SpecialitySystem.LevelToExpDict[2] = value;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000461 RID: 1121 RVA: 0x0003FD00 File Offset: 0x0003DF00
		// (set) Token: 0x06000462 RID: 1122 RVA: 0x0003FD17 File Offset: 0x0003DF17
		[SettingProperty("4级", 20, 2000, Order = 4, RequireRestart = false, HintText = "NPC以及玩家，某特性升级至等级4所需战斗经验值。")]
		[SettingPropertyGroup("特性等级")]
		public int Speciality_Level_3_Exp
		{
			get
			{
				return TKCampaign.Current.SpecialitySystem.LevelToExpDict[3];
			}
			set
			{
				TKCampaign.Current.SpecialitySystem.LevelToExpDict[3] = value;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000463 RID: 1123 RVA: 0x0003FD30 File Offset: 0x0003DF30
		// (set) Token: 0x06000464 RID: 1124 RVA: 0x0003FD47 File Offset: 0x0003DF47
		[SettingProperty("5级", 20, 2000, Order = 5, RequireRestart = false, HintText = "NPC以及玩家，某特性升级至等级5所需战斗经验值。")]
		[SettingPropertyGroup("特性等级")]
		public int Speciality_Level_4_Exp
		{
			get
			{
				return TKCampaign.Current.SpecialitySystem.LevelToExpDict[4];
			}
			set
			{
				TKCampaign.Current.SpecialitySystem.LevelToExpDict[4] = value;
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000465 RID: 1125 RVA: 0x0003FD60 File Offset: 0x0003DF60
		// (set) Token: 0x06000466 RID: 1126 RVA: 0x0003FD77 File Offset: 0x0003DF77
		[SettingProperty("6级", 20, 2000, Order = 6, RequireRestart = false, HintText = "NPC以及玩家，某特性升级至等级6所需战斗经验值。")]
		[SettingPropertyGroup("特性等级")]
		public int Speciality_Level_5_Exp
		{
			get
			{
				return TKCampaign.Current.SpecialitySystem.LevelToExpDict[5];
			}
			set
			{
				TKCampaign.Current.SpecialitySystem.LevelToExpDict[5] = value;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000467 RID: 1127 RVA: 0x0003FD90 File Offset: 0x0003DF90
		// (set) Token: 0x06000468 RID: 1128 RVA: 0x0003FDA7 File Offset: 0x0003DFA7
		[SettingProperty("7级", 20, 2000, Order = 7, RequireRestart = false, HintText = "NPC以及玩家，某特性升级至等级7所需战斗经验值。")]
		[SettingPropertyGroup("特性等级")]
		public int Speciality_Level_6_Exp
		{
			get
			{
				return TKCampaign.Current.SpecialitySystem.LevelToExpDict[6];
			}
			set
			{
				TKCampaign.Current.SpecialitySystem.LevelToExpDict[6] = value;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000469 RID: 1129 RVA: 0x0003FDC0 File Offset: 0x0003DFC0
		// (set) Token: 0x0600046A RID: 1130 RVA: 0x0003FDD7 File Offset: 0x0003DFD7
		[SettingProperty("8级", 20, 2000, Order = 8, RequireRestart = false, HintText = "NPC以及玩家，某特性升级至等级8所需战斗经验值。")]
		[SettingPropertyGroup("特性等级")]
		public int Speciality_Level_7_Exp
		{
			get
			{
				return TKCampaign.Current.SpecialitySystem.LevelToExpDict[7];
			}
			set
			{
				TKCampaign.Current.SpecialitySystem.LevelToExpDict[7] = value;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x0600046B RID: 1131 RVA: 0x0003FDF0 File Offset: 0x0003DFF0
		// (set) Token: 0x0600046C RID: 1132 RVA: 0x0003FE07 File Offset: 0x0003E007
		[SettingProperty("9级", 20, 2000, Order = 9, RequireRestart = false, HintText = "NPC以及玩家，某特性升级至等级9所需战斗经验值。")]
		[SettingPropertyGroup("特性等级")]
		public int Speciality_Level_8_Exp
		{
			get
			{
				return TKCampaign.Current.SpecialitySystem.LevelToExpDict[8];
			}
			set
			{
				TKCampaign.Current.SpecialitySystem.LevelToExpDict[8] = value;
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x0600046D RID: 1133 RVA: 0x0003FE20 File Offset: 0x0003E020
		// (set) Token: 0x0600046E RID: 1134 RVA: 0x0003FE38 File Offset: 0x0003E038
		[SettingProperty("极", 20, 2000, Order = 10, RequireRestart = false, HintText = "NPC以及玩家，某特性升级至等级10（极）所需战斗经验值。")]
		[SettingPropertyGroup("特性等级")]
		public int Speciality_Level_9_Exp
		{
			get
			{
				return TKCampaign.Current.SpecialitySystem.LevelToExpDict[9];
			}
			set
			{
				TKCampaign.Current.SpecialitySystem.LevelToExpDict[9] = value;
			}
		}
	}
}
