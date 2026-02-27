using System;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace YiGu.ThreeKingdoms.Modules.PreloadShader
{
	// Token: 0x020000DC RID: 220
	public class BuildShaderMissionLogic : MissionLogic
	{
		// Token: 0x06000523 RID: 1315 RVA: 0x00047288 File Offset: 0x00045488
		public override void AfterStart()
		{
			base.AfterStart();
			InformationManager.DisplayMessage(new InformationMessage(new TextObject("{=*}着色器编译完成，按 TAB 退出战斗。", null).ToString(), new Color(0f, 1f, 0f, 1f)));
		}
	}
}
