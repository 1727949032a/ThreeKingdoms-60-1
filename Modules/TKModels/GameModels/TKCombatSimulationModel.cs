using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;

namespace YiGu.ThreeKingdoms.Modules.TKModels.GameModels
{
	// Token: 0x02000063 RID: 99
	public class TKCombatSimulationModel : DefaultCombatSimulationModel
	{
		// Token: 0x0600022B RID: 555 RVA: 0x0001F5F0 File Offset: 0x0001D7F0
		public override int SimulateHit(CharacterObject strikerTroop, CharacterObject struckTroop, PartyBase strikerParty, PartyBase struckParty, float strikerAdvantage, MapEvent mapEvent)
		{
			Hero mapEventLeader = this.GetMapEventLeader(strikerParty);
			Hero mapEventLeader2 = this.GetMapEventLeader(struckParty);
			float num = 0f;
			bool flag = mapEventLeader != null;
			if (flag)
			{
				this.TryApplySpecialityEffect(strikerTroop, struckTroop, mapEventLeader, ref num, 1, EffectRange.Army);
			}
			bool flag2 = mapEventLeader2 != null;
			if (flag2)
			{
				this.TryApplySpecialityEffect(strikerTroop, struckTroop, mapEventLeader2, ref num, 0, EffectRange.Army);
			}
			bool flag3 = strikerParty.LeaderHero != null;
			if (flag3)
			{
				this.TryApplySpecialityEffect(strikerTroop, struckTroop, strikerParty.LeaderHero, ref num, 1, EffectRange.Party);
			}
			bool flag4 = struckParty.LeaderHero != null;
			if (flag4)
			{
				this.TryApplySpecialityEffect(strikerTroop, struckTroop, struckParty.LeaderHero, ref num, 0, EffectRange.Party);
			}
			strikerAdvantage *= 1f + num;
			return base.SimulateHit(strikerTroop, struckTroop, strikerParty, struckParty, strikerAdvantage, mapEvent);
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0001F6B4 File Offset: 0x0001D8B4
		private Hero GetMapEventLeader(PartyBase party)
		{
			MapEvent mapEvent = (party != null) ? party.MapEvent : null;
			bool flag = mapEvent != null;
			if (flag)
			{
				MapEventSide mapEventSide = party.MapEventSide;
				object obj;
				if (mapEventSide == null)
				{
					obj = null;
				}
				else
				{
					PartyBase leaderParty = mapEventSide.LeaderParty;
					obj = ((leaderParty != null) ? leaderParty.LeaderHero : null);
				}
				bool flag2 = obj != null;
				if (flag2)
				{
					return party.MapEventSide.LeaderParty.LeaderHero;
				}
			}
			return null;
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0001F718 File Offset: 0x0001D918
		private bool TryApplySpecialityEffect(CharacterObject strikerTroop, CharacterObject struckTroop, Hero general, ref float strikerAdvantageBonus, BattleSideEnum battleSide, EffectRange effectRange)
		{
			FormationClass troopFormationClass = (battleSide == 1) ? strikerTroop.GetFormationClass() : struckTroop.GetFormationClass();
			List<HeroSpeciality> heroSpecialitiesForFormationReadOnly = TKCampaign.Current.SpecialitySystem.GetHeroSpecialitiesForFormationReadOnly(general, troopFormationClass, battleSide, effectRange);
			bool flag = heroSpecialitiesForFormationReadOnly != null;
			bool result;
			if (flag)
			{
				float num = (float)heroSpecialitiesForFormationReadOnly.Sum((HeroSpeciality s) => s.Level);
				bool flag2 = battleSide == 1;
				if (flag2)
				{
					strikerAdvantageBonus += num / 100f;
				}
				else
				{
					strikerAdvantageBonus -= num / 100f;
				}
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}
	}
}
