using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.Core;

namespace YiGu.ThreeKingdoms.Modules.CharacterCreationPatches.Models
{
	// Token: 0x02000260 RID: 608
	public class CharacterCreationConfigBackStoryOption
	{
		// Token: 0x0400093C RID: 2364
		public string Text;

		// Token: 0x0400093D RID: 2365
		public string Description;

		// Token: 0x0400093E RID: 2366
		public CharacterCreationConfigStageType Stage;

		// Token: 0x0400093F RID: 2367
		public CharacterCreationConfigBackStoryCondition Condition;

		// Token: 0x04000940 RID: 2368
		public List<SkillObject> Skills;

		// Token: 0x04000941 RID: 2369
		public CharacterAttribute Attribute;

		// Token: 0x04000942 RID: 2370
		public List<TraitObject> Traits;

		// Token: 0x04000943 RID: 2371
		public int Renown;

		// Token: 0x04000944 RID: 2372
		public int ParentType;

		// Token: 0x04000945 RID: 2373
		public string OccupationType;

		// Token: 0x04000946 RID: 2374
		public string Animation;

		// Token: 0x04000947 RID: 2375
		public string AnimationItem;

		// Token: 0x04000948 RID: 2376
		public int TitleType;
	}
}
