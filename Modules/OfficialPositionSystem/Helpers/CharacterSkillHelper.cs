using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Helpers
{
	// Token: 0x0200015C RID: 348
	public static class CharacterSkillHelper
	{
		// Token: 0x06000B55 RID: 2901 RVA: 0x00067E6C File Offset: 0x0006606C
		public static int GetCharacterTotalSkillValue(CharacterObject character)
		{
			return character.GetSkillValue(DefaultSkills.OneHanded) + character.GetSkillValue(DefaultSkills.TwoHanded) + character.GetSkillValue(DefaultSkills.Polearm) + character.GetSkillValue(DefaultSkills.Bow) + character.GetSkillValue(DefaultSkills.Crossbow) + character.GetSkillValue(DefaultSkills.Throwing) + character.GetSkillValue(DefaultSkills.Riding) + character.GetSkillValue(DefaultSkills.Athletics) + character.GetSkillValue(DefaultSkills.Crafting) + character.GetSkillValue(DefaultSkills.Scouting) + character.GetSkillValue(DefaultSkills.Tactics) + character.GetSkillValue(DefaultSkills.Roguery) + character.GetSkillValue(DefaultSkills.Charm) + character.GetSkillValue(DefaultSkills.Leadership) + character.GetSkillValue(DefaultSkills.Trade) + character.GetSkillValue(DefaultSkills.Steward) + character.GetSkillValue(DefaultSkills.Medicine) + character.GetSkillValue(DefaultSkills.Engineering);
		}
	}
}
