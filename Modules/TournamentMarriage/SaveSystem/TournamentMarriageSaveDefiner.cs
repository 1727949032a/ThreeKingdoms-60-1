using System;
using TaleWorlds.SaveSystem;

namespace YiGu.ThreeKingdoms.Modules.TournamentMarriage.SaveSystem
{
	// Token: 0x02000052 RID: 82
	public class TournamentMarriageSaveDefiner : SaveableTypeDefiner
	{
		// Token: 0x0600019D RID: 413 RVA: 0x000154B8 File Offset: 0x000136B8
		public TournamentMarriageSaveDefiner() : base(20241216)
		{
		}

		// Token: 0x0600019E RID: 414 RVA: 0x000154C7 File Offset: 0x000136C7
		protected override void DefineEnumTypes()
		{
		}

		// Token: 0x0600019F RID: 415 RVA: 0x000154CA File Offset: 0x000136CA
		protected override void DefineStructTypes()
		{
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x000154CD File Offset: 0x000136CD
		protected override void DefineClassTypes()
		{
			base.AddClassDefinition(typeof(MarriageTournament), 1, null);
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x000154E3 File Offset: 0x000136E3
		protected override void DefineContainerDefinitions()
		{
		}
	}
}
