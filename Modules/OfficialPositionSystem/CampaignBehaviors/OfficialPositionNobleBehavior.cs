using System;
using System.Collections.Generic;
using System.Linq;
using MCM.Abstractions.Base.PerSave;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Config;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors
{
	// Token: 0x020001C3 RID: 451
	public class OfficialPositionNobleBehavior : CampaignBehaviorBase
	{
		// Token: 0x06000E79 RID: 3705 RVA: 0x000868CE File Offset: 0x00084ACE
		public override void RegisterEvents()
		{
			CampaignEvents.MapEventEnded.AddNonSerializedListener(this, new Action<MapEvent>(this.OnMapEventEnded));
		}

		// Token: 0x06000E7A RID: 3706 RVA: 0x000868EC File Offset: 0x00084AEC
		private void OnMapEventEnded(MapEvent mapEvent)
		{
			bool flag = mapEvent.IsFieldBattle || mapEvent.IsSiegeOutside || mapEvent.IsSallyOut || mapEvent.IsSiegeAssault || mapEvent.IsSiegeAmbush;
			if (flag)
			{
				bool flag2 = this.CheckIfAddRecord(mapEvent);
				if (flag2)
				{
					this.ProcessBattleRecord(mapEvent);
				}
			}
		}

		// Token: 0x06000E7B RID: 3707 RVA: 0x00086940 File Offset: 0x00084B40
		private bool CheckIfAddRecord(MapEvent mapEvent)
		{
			bool flag = OfficialPositionNobleBehavior.SIDE_ARR.Any((BattleSideEnum battleSide) => OfficialPositionNobleBehavior.IsPartyRegular(mapEvent.GetMapEventSide(battleSide).LeaderParty));
			bool flag2 = !flag;
			bool result;
			if (flag2)
			{
				result = false;
			}
			else
			{
				bool flag3 = OfficialPositionNobleBehavior.SIDE_ARR.Any((BattleSideEnum battleSide) => OfficialPositionNobleBehavior.IsPartyCivilian(mapEvent.GetMapEventSide(battleSide).LeaderParty));
				bool flag4 = flag3;
				if (flag4)
				{
					result = false;
				}
				else
				{
					bool flag5 = mapEvent.AttackerSide.Casualties + mapEvent.DefenderSide.Casualties < PerSaveSettings<OfficialPositionMCMUISettings>.Instance.Epic_Battle_Threshold;
					result = !flag5;
				}
			}
			return result;
		}

		// Token: 0x06000E7C RID: 3708 RVA: 0x000869E4 File Offset: 0x00084BE4
		private static bool IsPartyRegular(PartyBase party)
		{
			bool flag = party == null;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				if (party.IsMobile)
				{
					if (party.MobileParty.IsLordParty)
					{
						return true;
					}
				}
				bool flag2 = party.IsSettlement && party.Settlement.IsFortification;
				result = flag2;
			}
			return result;
		}

		// Token: 0x06000E7D RID: 3709 RVA: 0x00086A48 File Offset: 0x00084C48
		private static bool IsPartyCivilian(PartyBase party)
		{
			bool flag = party == null;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				bool flag2 = party.IsMobile && (party.MobileParty.IsCaravan || party.MobileParty.IsVillager);
				if (flag2)
				{
					result = true;
				}
				else
				{
					bool isSettlement = party.IsSettlement;
					if (!true)
					{
					}
					bool flag3;
					if (isSettlement)
					{
						if (party.Settlement.IsVillage)
						{
							flag3 = true;
							goto IL_65;
						}
					}
					flag3 = false;
					IL_65:
					if (!true)
					{
					}
					result = flag3;
				}
			}
			return result;
		}

		// Token: 0x06000E7E RID: 3710 RVA: 0x00086AC4 File Offset: 0x00084CC4
		public OfficialPosition GetEligibleNobleOP(Hero hero, Kingdom kingdom)
		{
			bool flag = hero == null || kingdom == null || hero.IsKingdomLeader;
			OfficialPosition result;
			if (flag)
			{
				result = null;
			}
			else
			{
				int num;
				bool flag2 = !this._kingdomRequiredWinCounts.TryGetValue(kingdom, out num);
				if (flag2)
				{
					num = 2;
					this._kingdomRequiredWinCounts[kingdom] = num;
				}
				List<Tuple<Kingdom, int>> list;
				bool flag3 = !this._hero2BattleWinCountDict.TryGetValue(hero, out list) || list == null || list.Count == 0;
				if (flag3)
				{
					result = null;
				}
				else
				{
					Tuple<Kingdom, int> tuple = list.FirstOrDefault((Tuple<Kingdom, int> k) => k.Item1 == kingdom);
					bool flag4 = tuple == null;
					if (flag4)
					{
						TKLog.Instance.Debug(string.Format("No kingdom record found for hero: {0} in kingdom: {1}", hero.Name, kingdom.Name));
						result = null;
					}
					else
					{
						HeroOfficialPosition heroActiveOfficialPosition = TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(hero, kingdom);
						OfficialPosition officialPosition = null;
						bool flag5 = heroActiveOfficialPosition != null;
						if (flag5)
						{
							bool flag6;
							if (heroActiveOfficialPosition.GetHeroMilitaryOP().Level > 9U)
							{
								Clan clan = hero.Clan;
								if (clan != null && clan.Tier > 4)
								{
									flag6 = heroActiveOfficialPosition.IsEligibleForNobleOp();
									goto IL_137;
								}
							}
							flag6 = false;
							IL_137:
							bool flag7 = flag6;
							if (flag7)
							{
								officialPosition = this.DetermineOfficialPosition(tuple.Item2, num, hero.IsKingdomLeader);
								bool flag8 = officialPosition != null;
								if (flag8)
								{
									bool flag9 = heroActiveOfficialPosition.GetHeroNobleOP() == null;
									if (flag9)
									{
										return officialPosition;
									}
									bool flag10 = heroActiveOfficialPosition.GetHeroNobleOP().Level > officialPosition.Level && officialPosition.Type == OfficialPositionIndex.Noble;
									if (flag10)
									{
										int num2 = hero.IsKingdomLeader ? (hero.Clan.Tier * 30) : (hero.Clan.Tier * 20);
										GainKingdomInfluenceAction.ApplyForDefault(hero, (float)num2);
										return null;
									}
								}
							}
						}
						result = officialPosition;
					}
				}
			}
			return result;
		}

		// Token: 0x06000E7F RID: 3711 RVA: 0x00086CB8 File Offset: 0x00084EB8
		private OfficialPosition DetermineOfficialPosition(int winCount, int requiredWinCount, bool isKing = false)
		{
			bool flag = (double)winCount >= (double)requiredWinCount * 1.5;
			OfficialPosition result;
			if (flag)
			{
				result = TKCampaign.Current.OfficialPositionSystem.GetOfficialPositionByID(isKing ? "sg_op_wang" : "sg_op_hou");
			}
			else
			{
				bool flag2 = winCount >= requiredWinCount;
				if (flag2)
				{
					result = TKCampaign.Current.OfficialPositionSystem.GetOfficialPositionByID(isKing ? "sg_op_gong" : "sg_op_tinghou");
				}
				else
				{
					result = null;
				}
			}
			return result;
		}

		// Token: 0x06000E80 RID: 3712 RVA: 0x00086D30 File Offset: 0x00084F30
		public void GrantNobleOPToHero(Hero hero, Kingdom kingdom, OfficialPosition nobleOP, Settlement grantedFief = null)
		{
			bool flag = grantedFief == null;
			if (flag)
			{
				grantedFief = Extensions.GetRandomElement<Settlement>((from s in kingdom.Settlements
				where s.IsVillage && !this._hero2GrantedFiefDict.ContainsValue(s)
				select s).ToArray<Settlement>());
			}
			bool flag2 = grantedFief != null;
			if (flag2)
			{
				this._hero2GrantedFiefDict[hero] = grantedFief;
				TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(hero).SetHeroNobleOP(nobleOP);
				bool flag3 = !hero.IsKingdomLeader;
				if (flag3)
				{
					MBInformationManager.AddQuickInformation(new TextObject(string.Format("{0}因功被封【{1}{2}】。", hero.Name, grantedFief.Name, nobleOP.Name), null), 2000, kingdom.Leader.CharacterObject, "");
				}
				int num;
				bool flag4 = this._kingdomRequiredWinCounts.TryGetValue(kingdom, out num);
				if (flag4)
				{
					this._kingdomRequiredWinCounts[kingdom] = num + 2;
				}
				else
				{
					this._kingdomRequiredWinCounts[kingdom] = 5;
				}
			}
		}

		// Token: 0x06000E81 RID: 3713 RVA: 0x00086E28 File Offset: 0x00085028
		public void GrantWangNobleOPToHero(Hero hero, Kingdom kingdom, OfficialPosition nobleOP, TextObject wangName, bool showNotification = true)
		{
			bool flag = wangName == null || string.IsNullOrEmpty(wangName.ToString()) || hero == null || kingdom == null;
			if (!flag)
			{
				this._hero2GrantedWangDict[hero] = wangName;
				TKCampaign.Current.OfficialPositionSystem.GetHeroActiveOfficialPosition(hero).SetHeroNobleOP(nobleOP);
				if (showNotification)
				{
					MBInformationManager.AddQuickInformation(new TextObject(string.Format("{0} 【{1}{2}】。", hero.Name, wangName, nobleOP.Name), null), 0, null, "");
					int num;
					bool flag2 = this._kingdomRequiredWinCounts.TryGetValue(kingdom, out num);
					if (flag2)
					{
						this._kingdomRequiredWinCounts[kingdom] = num + 2;
					}
					else
					{
						this._kingdomRequiredWinCounts[kingdom] = 5;
					}
				}
			}
		}

		// Token: 0x06000E82 RID: 3714 RVA: 0x00086EEC File Offset: 0x000850EC
		public ValueTuple<OfficialPosition, Settlement, TextObject> GetHeroNobleOP(Hero hero, Kingdom kingdom = null)
		{
			bool flag = hero == null;
			ValueTuple<OfficialPosition, Settlement, TextObject> result;
			if (flag)
			{
				result = new ValueTuple<OfficialPosition, Settlement, TextObject>(null, null, null);
			}
			else
			{
				Settlement item;
				bool flag2 = !this._hero2GrantedFiefDict.TryGetValue(hero, out item);
				if (flag2)
				{
					TextObject item2;
					bool flag3 = !this._hero2GrantedWangDict.TryGetValue(hero, out item2);
					if (flag3)
					{
						result = new ValueTuple<OfficialPosition, Settlement, TextObject>(null, null, null);
					}
					else
					{
						OfficialPositionCoreBehavior officialPositionSystem = TKCampaign.Current.OfficialPositionSystem;
						HeroOfficialPosition heroOfficialPosition = (kingdom == null) ? officialPositionSystem.GetHeroActiveOfficialPosition(hero) : officialPositionSystem.GetHeroActiveOfficialPosition(hero, kingdom);
						bool flag4 = heroOfficialPosition != null && heroOfficialPosition.Force != OfficialPositionConstants.BelongToNoForce.ToString();
						if (flag4)
						{
							result = new ValueTuple<OfficialPosition, Settlement, TextObject>(heroOfficialPosition.GetHeroNobleOP(), null, item2);
						}
						else
						{
							result = new ValueTuple<OfficialPosition, Settlement, TextObject>(null, null, null);
						}
					}
				}
				else
				{
					OfficialPositionCoreBehavior officialPositionSystem2 = TKCampaign.Current.OfficialPositionSystem;
					HeroOfficialPosition heroOfficialPosition2 = (kingdom == null) ? officialPositionSystem2.GetHeroActiveOfficialPosition(hero) : officialPositionSystem2.GetHeroActiveOfficialPosition(hero, kingdom);
					bool flag5 = heroOfficialPosition2 != null && heroOfficialPosition2.Force != OfficialPositionConstants.BelongToNoForce.ToString();
					if (flag5)
					{
						result = new ValueTuple<OfficialPosition, Settlement, TextObject>(heroOfficialPosition2.GetHeroNobleOP(), item, null);
					}
					else
					{
						result = new ValueTuple<OfficialPosition, Settlement, TextObject>(null, null, null);
					}
				}
			}
			return result;
		}

		// Token: 0x06000E83 RID: 3715 RVA: 0x0008701C File Offset: 0x0008521C
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<Dictionary<Hero, Settlement>>(base.GetType().Name + "_hero2GrantedFief", ref this._hero2GrantedFiefDict);
			dataStore.SyncData<Dictionary<Hero, TextObject>>(base.GetType().Name + "_hero2GrantedWangDict", ref this._hero2GrantedWangDict);
			dataStore.SyncData<Dictionary<Hero, List<Tuple<Kingdom, int>>>>(base.GetType().Name + "_hero2BattleWinCountDict", ref this._hero2BattleWinCountDict);
			dataStore.SyncData<Dictionary<Kingdom, int>>(base.GetType().Name + "_kingdomRequiredWinCounts", ref this._kingdomRequiredWinCounts);
		}

		// Token: 0x06000E84 RID: 3716 RVA: 0x000870B4 File Offset: 0x000852B4
		internal void ProcessBattleRecord(MapEvent mapEvent)
		{
			bool flag = mapEvent.HasWinner && mapEvent.GetLeaderParty(mapEvent.WinningSide) != null && mapEvent.GetLeaderParty(mapEvent.WinningSide).LeaderHero != null;
			if (flag)
			{
				OfficialPositionNobleBehavior.<>c__DisplayClass12_0 CS$<>8__locals1 = new OfficialPositionNobleBehavior.<>c__DisplayClass12_0();
				Hero leaderHero = mapEvent.GetLeaderParty(mapEvent.WinningSide).LeaderHero;
				OfficialPositionNobleBehavior.<>c__DisplayClass12_0 CS$<>8__locals2 = CS$<>8__locals1;
				Clan clan = leaderHero.Clan;
				CS$<>8__locals2.heroKingdom = ((clan != null) ? clan.Kingdom : null);
				bool flag2 = CS$<>8__locals1.heroKingdom != null;
				if (flag2)
				{
					List<Tuple<Kingdom, int>> list;
					bool flag3 = !this._hero2BattleWinCountDict.TryGetValue(leaderHero, out list);
					if (flag3)
					{
						list = new List<Tuple<Kingdom, int>>();
						this._hero2BattleWinCountDict[leaderHero] = list;
					}
					Tuple<Kingdom, int> tuple = list.FirstOrDefault((Tuple<Kingdom, int> k) => k.Item1 == CS$<>8__locals1.heroKingdom);
					bool flag4 = tuple != null;
					if (flag4)
					{
						list.Remove(tuple);
						list.Add(new Tuple<Kingdom, int>(CS$<>8__locals1.heroKingdom, tuple.Item2 + 1));
					}
					else
					{
						list.Add(new Tuple<Kingdom, int>(CS$<>8__locals1.heroKingdom, 1));
					}
				}
				OfficialPosition eligibleNobleOP = this.GetEligibleNobleOP(leaderHero, CS$<>8__locals1.heroKingdom);
				bool flag5 = eligibleNobleOP != null;
				if (flag5)
				{
					this.GrantNobleOPToHero(leaderHero, CS$<>8__locals1.heroKingdom, eligibleNobleOP, null);
				}
			}
		}

		// Token: 0x06000E86 RID: 3718 RVA: 0x0008722A File Offset: 0x0008542A
		// Note: this type is marked as 'beforefieldinit'.
		static OfficialPositionNobleBehavior()
		{
			BattleSideEnum[] array = new BattleSideEnum[2];
			array[0] = 1;
			OfficialPositionNobleBehavior.SIDE_ARR = array;
		}

		// Token: 0x040006A1 RID: 1697
		public static readonly BattleSideEnum[] SIDE_ARR;

		// Token: 0x040006A2 RID: 1698
		private Dictionary<Hero, Settlement> _hero2GrantedFiefDict = new Dictionary<Hero, Settlement>();

		// Token: 0x040006A3 RID: 1699
		private Dictionary<Hero, TextObject> _hero2GrantedWangDict = new Dictionary<Hero, TextObject>();

		// Token: 0x040006A4 RID: 1700
		private Dictionary<Hero, List<Tuple<Kingdom, int>>> _hero2BattleWinCountDict = new Dictionary<Hero, List<Tuple<Kingdom, int>>>();

		// Token: 0x040006A5 RID: 1701
		private Dictionary<Kingdom, int> _kingdomRequiredWinCounts = new Dictionary<Kingdom, int>();
	}
}
