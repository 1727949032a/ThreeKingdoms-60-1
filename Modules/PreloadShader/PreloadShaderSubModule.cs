using System;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Core.Frameworks;

namespace YiGu.ThreeKingdoms.Modules.PreloadShader
{
	// Token: 0x020000DD RID: 221
	internal class PreloadShaderSubModule : ModuleBase
	{
		// Token: 0x06000525 RID: 1317 RVA: 0x000472D0 File Offset: 0x000454D0
		public override void OnSubModuleLoad()
		{
			base.OnSubModuleLoad();
			Module.CurrentModule.AddInitialStateOption(new InitialStateOption("Build Shader Caches", new TextObject("{=*}编译着色器缓存(初次游玩使用)", null), 9990, delegate()
			{
				InformationManager.ShowInquiry(new InquiryData(new TextObject("{=*}注意", null).ToString(), new TextObject("{=*}此操作需要较长时间，需半小时至数小时左右。\n编译完成后将会缩短游戏加载时间。\n推荐在初次游戏时进行编译。", null).ToString(), true, true, new TextObject("{=*}确定", null).ToString(), new TextObject("{=*}取消", null).ToString(), delegate()
				{
					MBGameManager.StartNewGame(new BuildShaderGameManager());
				}, delegate()
				{
					InformationManager.HideInquiry();
				}, "", 0f, null, null, null), false, false);
			}, () => new ValueTuple<bool, TextObject>(false, null), null));
		}
	}
}
