using System;
using SandBox.BoardGames.Pawns;
using TaleWorlds.Engine;

namespace YiGu.ThreeKingdoms.Modules.BoardGames.Gobang.Models
{
	// Token: 0x0200028B RID: 651
	public class PawnGobang : PawnBase
	{
		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x060014F7 RID: 5367 RVA: 0x000C3BF5 File Offset: 0x000C1DF5
		public override bool IsPlaced
		{
			get
			{
				return this.X >= 0 || this.Y >= 0;
			}
		}

		// Token: 0x060014F8 RID: 5368 RVA: 0x000C3C0F File Offset: 0x000C1E0F
		public PawnGobang(GameEntity entity, bool playerOne) : base(entity, playerOne)
		{
			this.X = -1;
			this.Y = -1;
		}

		// Token: 0x060014F9 RID: 5369 RVA: 0x000C3C29 File Offset: 0x000C1E29
		public override void Reset()
		{
			base.Reset();
			this.X = -1;
			this.Y = -1;
		}

		// Token: 0x040009BF RID: 2495
		public int X;

		// Token: 0x040009C0 RID: 2496
		public int Y;
	}
}
