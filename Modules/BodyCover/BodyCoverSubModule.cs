using System;
using YiGu.ThreeKingdoms.Core.Frameworks;

namespace YiGu.ThreeKingdoms.Modules.BodyCover
{
	// Token: 0x0200027A RID: 634
	internal class BodyCoverSubModule : ModuleBase
	{
		// Token: 0x060014A0 RID: 5280 RVA: 0x000C0DB3 File Offset: 0x000BEFB3
		public override void OnSubModuleLoad()
		{
			base.OnSubModuleLoad();
			BodyCover.LoadResources();
		}
	}
}
