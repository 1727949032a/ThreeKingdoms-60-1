using System;
using TaleWorlds.Library.EventSystem;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Merit
{
	// Token: 0x02000151 RID: 337
	public class MeritTradeFilterChangedEvent : EventBase
	{
		// Token: 0x170001BD RID: 445
		// (get) Token: 0x060008D9 RID: 2265 RVA: 0x0005A931 File Offset: 0x00058B31
		// (set) Token: 0x060008DA RID: 2266 RVA: 0x0005A939 File Offset: 0x00058B39
		public SGMeritTradeVM.Filters NewFilter { get; private set; }

		// Token: 0x060008DB RID: 2267 RVA: 0x0005A942 File Offset: 0x00058B42
		public MeritTradeFilterChangedEvent(SGMeritTradeVM.Filters newFilter)
		{
			this.NewFilter = newFilter;
		}
	}
}
