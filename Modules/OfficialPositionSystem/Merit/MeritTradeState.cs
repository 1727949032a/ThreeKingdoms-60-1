using System;
using TaleWorlds.Core;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Merit
{
	// Token: 0x02000155 RID: 341
	public class MeritTradeState : PlayerGameState
	{
		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x0600096B RID: 2411 RVA: 0x0005E1EC File Offset: 0x0005C3EC
		public override bool IsMenuState
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x0600096C RID: 2412 RVA: 0x0005E1FF File Offset: 0x0005C3FF
		// (set) Token: 0x0600096D RID: 2413 RVA: 0x0005E207 File Offset: 0x0005C407
		public MeritTradeLogic MeritTradeLogic { get; private set; }

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x0600096E RID: 2414 RVA: 0x0005E210 File Offset: 0x0005C410
		// (set) Token: 0x0600096F RID: 2415 RVA: 0x0005E228 File Offset: 0x0005C428
		public IMeritTradeStateHandler Handler
		{
			get
			{
				return this._handler;
			}
			set
			{
				this._handler = value;
			}
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x0005E232 File Offset: 0x0005C432
		public void InitializeLogic(MeritTradeLogic meritTradeLogic)
		{
			this.MeritTradeLogic = meritTradeLogic;
		}

		// Token: 0x0400048E RID: 1166
		private IMeritTradeStateHandler _handler;
	}
}
