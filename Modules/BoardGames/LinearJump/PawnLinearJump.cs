using System;
using SandBox.BoardGames.Pawns;
using TaleWorlds.Engine;

namespace YiGu.ThreeKingdoms.Modules.BoardGames.LinearJump
{
	// Token: 0x02000281 RID: 641
	public class PawnLinearJump : PawnBase
	{
		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x060014C2 RID: 5314 RVA: 0x000C1D19 File Offset: 0x000BFF19
		public override bool IsPlaced
		{
			get
			{
				return this.X >= 0 && this.X < 19;
			}
		}

		// Token: 0x060014C3 RID: 5315 RVA: 0x000C1D31 File Offset: 0x000BFF31
		public PawnLinearJump(GameEntity entity, bool playerOne) : base(entity, playerOne)
		{
			this.X = -1;
		}

		// Token: 0x060014C4 RID: 5316 RVA: 0x000C1D44 File Offset: 0x000BFF44
		public override void Reset()
		{
			base.Reset();
			this.X = -1;
		}

		// Token: 0x040009A2 RID: 2466
		public int X;
	}
}
