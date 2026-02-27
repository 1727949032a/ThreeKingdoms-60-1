using System;
using MCM.Abstractions.Base.Global;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Modules.Duel.BattleDuel.Config;

namespace YiGu.ThreeKingdoms.Modules.Duel.BattleDuel
{
	// Token: 0x0200023E RID: 574
	internal class AcceptDuelEvaluation
	{
		// Token: 0x06001288 RID: 4744 RVA: 0x000B16A8 File Offset: 0x000AF8A8
		public static bool Evaluation(Agent selfAgent, Agent enemyAgent)
		{
			bool forceAccept = GlobalSettings<BattleDuelConfig>.Instance.ForceAccept;
			bool result;
			if (forceAccept)
			{
				result = true;
			}
			else
			{
				float num = (float)GlobalSettings<BattleDuelConfig>.Instance.AcceptBaseProbability;
				num += (AcceptDuelEvaluation.EvalAgentFightingCapacity(enemyAgent) - AcceptDuelEvaluation.EvalAgentFightingCapacity(selfAgent)) * GlobalSettings<BattleDuelConfig>.Instance.AcceptFightingCapacityWeight;
				num += AcceptDuelEvaluation.EvalAgentTrait(enemyAgent);
				num = MathF.Clamp(num, 0f, 100f);
				result = (MBRandom.RandomFloatRanged(0f, 101f) <= num);
			}
			return result;
		}

		// Token: 0x06001289 RID: 4745 RVA: 0x000B1724 File Offset: 0x000AF924
		private static float EvalAgentFightingCapacity(Agent agent)
		{
			BasicCharacterObject character = agent.Character;
			float num = 0f;
			int num2 = 0;
			int num3 = 0;
			for (EquipmentIndex equipmentIndex = 0; equipmentIndex < 5; equipmentIndex++)
			{
				MissionWeapon missionWeapon = agent.Equipment[equipmentIndex];
				bool isEmpty = missionWeapon.IsEmpty;
				if (!isEmpty)
				{
					bool flag = !missionWeapon.CurrentUsageItem.IsMeleeWeapon && !missionWeapon.CurrentUsageItem.IsRangedWeapon;
					if (!flag)
					{
						int skillValue = character.GetSkillValue(missionWeapon.CurrentUsageItem.RelevantSkill);
						bool isMeleeWeapon = missionWeapon.CurrentUsageItem.IsMeleeWeapon;
						if (isMeleeWeapon)
						{
							bool flag2 = num2 < skillValue;
							if (flag2)
							{
								num2 = skillValue;
							}
						}
						else
						{
							bool flag3 = num3 < skillValue;
							if (flag3)
							{
								num3 = skillValue;
							}
						}
					}
				}
			}
			num += (float)num2;
			num += (float)num3 * 0.1f;
			bool hasMount = agent.HasMount;
			if (hasMount)
			{
				num += 5f;
			}
			return num;
		}

		// Token: 0x0600128A RID: 4746 RVA: 0x000B1820 File Offset: 0x000AFA20
		private static float EvalAgentTrait(Agent enemyAgent)
		{
			float num = 0f;
			bool flag = enemyAgent.IsHero && enemyAgent.Character is CharacterObject;
			if (flag)
			{
				Hero heroObject = ((CharacterObject)enemyAgent.Character).HeroObject;
				switch (heroObject.GetTraitLevel(DefaultTraits.Valor))
				{
				case -2:
					num -= 10f;
					break;
				case -1:
					num -= 5f;
					break;
				case 1:
					num += 5f;
					break;
				case 2:
					num = 10f;
					break;
				}
				int traitLevel = heroObject.GetTraitLevel(DefaultTraits.Valor);
				int num2 = traitLevel;
				if (num2 != -2)
				{
					if (num2 == -1)
					{
						num += 10f;
					}
				}
				else
				{
					num += 5f;
				}
			}
			return num;
		}
	}
}
