using System;
using SandBox;
using SandBox.GameComponents;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace YiGu.ThreeKingdoms.Modules.TKModels.GameModels
{
	// Token: 0x02000057 RID: 87
	public class TKAgentDecideKilledOrUnconsciousModel : SandboxAgentDecideKilledOrUnconsciousModel
	{
		// Token: 0x060001B5 RID: 437 RVA: 0x0001775C File Offset: 0x0001595C
		public override float GetAgentStateProbability(Agent affectorAgent, Agent effectedAgent, DamageTypes damageType, WeaponFlags weaponFlags, out float useSurgeryProbability)
		{
			useSurgeryProbability = 1f;
			bool isHuman = effectedAgent.IsHuman;
			if (isHuman)
			{
				CharacterObject characterObject = (CharacterObject)effectedAgent.Character;
				bool flag = Campaign.Current != null;
				if (flag)
				{
					bool flag2 = characterObject.IsHero && !characterObject.HeroObject.CanDie(4);
					if (flag2)
					{
						return 0f;
					}
					CampaignAgentComponent component = effectedAgent.GetComponent<CampaignAgentComponent>();
					PartyBase partyBase = (component != null) ? component.OwnerParty : null;
					bool flag3 = affectorAgent != null && affectorAgent.IsHuman;
					if (flag3)
					{
						CampaignAgentComponent component2 = affectorAgent.GetComponent<CampaignAgentComponent>();
						PartyBase partyBase2 = (component2 != null) ? component2.OwnerParty : null;
						return 1f - Campaign.Current.Models.PartyHealingModel.GetSurvivalChance(partyBase, characterObject, damageType, Extensions.HasAnyFlag<WeaponFlags>(weaponFlags, 1048576L), partyBase2);
					}
					return 1f - Campaign.Current.Models.PartyHealingModel.GetSurvivalChance(partyBase, characterObject, damageType, Extensions.HasAnyFlag<WeaponFlags>(weaponFlags, 1048576L), null);
				}
			}
			return 1f;
		}
	}
}
