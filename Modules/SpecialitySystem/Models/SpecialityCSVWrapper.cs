using System;
using CsvHelper.Configuration.Attributes;
using TaleWorlds.Core;

namespace YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models
{
	// Token: 0x020000BC RID: 188
	public class SpecialityCSVWrapper
	{
		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000426 RID: 1062 RVA: 0x0003F77A File Offset: 0x0003D97A
		// (set) Token: 0x06000427 RID: 1063 RVA: 0x0003F782 File Offset: 0x0003D982
		public string ID { get; set; }

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000428 RID: 1064 RVA: 0x0003F78B File Offset: 0x0003D98B
		// (set) Token: 0x06000429 RID: 1065 RVA: 0x0003F793 File Offset: 0x0003D993
		public string Name { get; set; }

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600042A RID: 1066 RVA: 0x0003F79C File Offset: 0x0003D99C
		// (set) Token: 0x0600042B RID: 1067 RVA: 0x0003F7A4 File Offset: 0x0003D9A4
		public SpecialityClass Class { get; set; }

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600042C RID: 1068 RVA: 0x0003F7AD File Offset: 0x0003D9AD
		// (set) Token: 0x0600042D RID: 1069 RVA: 0x0003F7B5 File Offset: 0x0003D9B5
		[Optional]
		public string RelatedTraits { get; set; }

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x0600042E RID: 1070 RVA: 0x0003F7BE File Offset: 0x0003D9BE
		// (set) Token: 0x0600042F RID: 1071 RVA: 0x0003F7C6 File Offset: 0x0003D9C6
		public string FormationClass { get; set; }

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000430 RID: 1072 RVA: 0x0003F7CF File Offset: 0x0003D9CF
		// (set) Token: 0x06000431 RID: 1073 RVA: 0x0003F7D7 File Offset: 0x0003D9D7
		public EffectRange EffectRange { get; set; }

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000432 RID: 1074 RVA: 0x0003F7E0 File Offset: 0x0003D9E0
		// (set) Token: 0x06000433 RID: 1075 RVA: 0x0003F7E8 File Offset: 0x0003D9E8
		public BattleSideEnum SimulationSide { get; set; }

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000434 RID: 1076 RVA: 0x0003F7F1 File Offset: 0x0003D9F1
		// (set) Token: 0x06000435 RID: 1077 RVA: 0x0003F7F9 File Offset: 0x0003D9F9
		public string Description { get; set; }

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000436 RID: 1078 RVA: 0x0003F802 File Offset: 0x0003DA02
		// (set) Token: 0x06000437 RID: 1079 RVA: 0x0003F80A File Offset: 0x0003DA0A
		public OfficialPositionSpecialityEffectType FirstEffectType { get; set; }

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000438 RID: 1080 RVA: 0x0003F813 File Offset: 0x0003DA13
		// (set) Token: 0x06000439 RID: 1081 RVA: 0x0003F81B File Offset: 0x0003DA1B
		public float FirstEffectBaseValue { get; set; }

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600043A RID: 1082 RVA: 0x0003F824 File Offset: 0x0003DA24
		// (set) Token: 0x0600043B RID: 1083 RVA: 0x0003F82C File Offset: 0x0003DA2C
		public float FirstEffectGrowthValue { get; set; }

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600043C RID: 1084 RVA: 0x0003F835 File Offset: 0x0003DA35
		// (set) Token: 0x0600043D RID: 1085 RVA: 0x0003F83D File Offset: 0x0003DA3D
		public string FirstEffectDescription { get; set; }

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600043E RID: 1086 RVA: 0x0003F846 File Offset: 0x0003DA46
		// (set) Token: 0x0600043F RID: 1087 RVA: 0x0003F84E File Offset: 0x0003DA4E
		public OfficialPositionSpecialityEffectType SecondEffectType { get; set; }

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x0003F857 File Offset: 0x0003DA57
		// (set) Token: 0x06000441 RID: 1089 RVA: 0x0003F85F File Offset: 0x0003DA5F
		public float SecondEffectBaseValue { get; set; }

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000442 RID: 1090 RVA: 0x0003F868 File Offset: 0x0003DA68
		// (set) Token: 0x06000443 RID: 1091 RVA: 0x0003F870 File Offset: 0x0003DA70
		public float SecondEffectGrowthValue { get; set; }

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000444 RID: 1092 RVA: 0x0003F879 File Offset: 0x0003DA79
		// (set) Token: 0x06000445 RID: 1093 RVA: 0x0003F881 File Offset: 0x0003DA81
		public string SecondEffectDescription { get; set; }

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000446 RID: 1094 RVA: 0x0003F88A File Offset: 0x0003DA8A
		// (set) Token: 0x06000447 RID: 1095 RVA: 0x0003F892 File Offset: 0x0003DA92
		public OfficialPositionSpecialityEffectType ThirdEffectType { get; set; }

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000448 RID: 1096 RVA: 0x0003F89B File Offset: 0x0003DA9B
		// (set) Token: 0x06000449 RID: 1097 RVA: 0x0003F8A3 File Offset: 0x0003DAA3
		public float ThirdEffectBaseValue { get; set; }

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600044A RID: 1098 RVA: 0x0003F8AC File Offset: 0x0003DAAC
		// (set) Token: 0x0600044B RID: 1099 RVA: 0x0003F8B4 File Offset: 0x0003DAB4
		public float ThirdEffectGrowthValue { get; set; }

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600044C RID: 1100 RVA: 0x0003F8BD File Offset: 0x0003DABD
		// (set) Token: 0x0600044D RID: 1101 RVA: 0x0003F8C5 File Offset: 0x0003DAC5
		public string ThirdEffectDescription { get; set; }

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x0600044E RID: 1102 RVA: 0x0003F8CE File Offset: 0x0003DACE
		// (set) Token: 0x0600044F RID: 1103 RVA: 0x0003F8D6 File Offset: 0x0003DAD6
		public string EliteTroop { get; set; }

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x0003F8DF File Offset: 0x0003DADF
		// (set) Token: 0x06000451 RID: 1105 RVA: 0x0003F8E7 File Offset: 0x0003DAE7
		public bool ShouldBeAutoAssigned { get; set; }
	}
}
