using System;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.ScreenSystem;
using YiGu.ThreeKingdoms.Core.Frameworks;

namespace YiGu.ThreeKingdoms.Modules.ModCredits
{
	// Token: 0x020001CC RID: 460
	public class ModCreditsSubModule : ModuleBase
	{
		// Token: 0x06000ECA RID: 3786 RVA: 0x0008A4AC File Offset: 0x000886AC
		public override void OnSubModuleLoad()
		{
			base.OnSubModuleLoad();
			Module.CurrentModule.AddInitialStateOption(new InitialStateOption("ModCredits", new TextObject("{=sg_mod_credits_option}制作人员表(MOD)", null), 9999, delegate()
			{
				ScreenManager.PushScreen(ViewCreatorManager.CreateScreenView<ModCreditsScreen>());
			}, () => new ValueTuple<bool, TextObject>(false, TextObject.Empty), null));
		}
	}
}
