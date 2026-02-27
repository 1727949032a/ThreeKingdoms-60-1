using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.CampaignBehaviors;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Helpers
{
	// Token: 0x0200015D RID: 349
	public class ConversationHelper
	{
		// Token: 0x06000B56 RID: 2902 RVA: 0x00067F58 File Offset: 0x00066158
		public static void UpdatePlayerMeetWithPartyKeyCharacters(PartyBase partyBase)
		{
			TKCampaign.Current.PlayerCampSystem.EnrollPartyJunSiMa = null;
			TKCampaign.Current.PlayerCampSystem.EnrollPartyJunXuGuan = null;
			bool flag = partyBase == null;
			if (flag)
			{
				TKLog.Official.Debug("在與隊伍見面時，指定的隊伍為null。");
			}
			else
			{
				bool flag2 = partyBase.MemberRoster == null || partyBase.MemberRoster.TotalManCount <= 0;
				if (flag2)
				{
					TKLog.Official.Debug("在與隊伍見面時，指定的隊伍已沒有可面見的人員。");
				}
				else
				{
					List<TroopRosterElement> troopRoster = partyBase.MemberRoster.GetTroopRoster();
					bool flag3 = troopRoster == null || troopRoster.Count <= 0;
					if (flag3)
					{
						TKLog.Official.Debug("在與隊伍見面時，指定的隊伍已沒有作戰人員。");
					}
					else
					{
						List<TroopRosterElement> list = troopRoster.Where(delegate(TroopRosterElement troop)
						{
							CharacterObject character = troop.Character;
							return character != null && character.IsSoldier && troop.Number > 0;
						}).ToList<TroopRosterElement>();
						bool flag4 = list.Count == 0;
						if (flag4)
						{
							list = troopRoster.Where(delegate(TroopRosterElement troop)
							{
								CharacterObject character = troop.Character;
								return character != null && character.IsBasicTroop && troop.Number > 0;
							}).ToList<TroopRosterElement>();
							bool flag5 = list.Count == 0;
							if (flag5)
							{
								list = (from troop in troopRoster
								where troop.Character.Occupation == 2 && troop.Number > 0
								select troop).ToList<TroopRosterElement>();
								bool flag6 = list.Count == 0;
								if (flag6)
								{
									list = (from troop in troopRoster
									where !troop.Character.IsHero && troop.Number > 0
									select troop).ToList<TroopRosterElement>();
									bool flag7 = list.Count == 0;
									if (flag7)
									{
										TKLog.Official.Debug("在與隊伍見面時，指定的隊伍中沒有符合條件的士卒單位。");
										return;
									}
								}
							}
						}
						CharacterObject characterObject = null;
						TroopRosterElement troopRosterElement = Extensions.MaxBy<TroopRosterElement, int>(list, (TroopRosterElement troop) => troop.Character.Tier);
						bool flag8 = troopRosterElement.Character != null;
						if (flag8)
						{
							characterObject = troopRosterElement.Character;
							TKCampaign.Current.PlayerCampSystem.EnrollPartyJunSiMa = characterObject;
						}
						bool flag9 = characterObject == null;
						if (flag9)
						{
							characterObject = list.First<TroopRosterElement>().Character;
							TKCampaign.Current.PlayerCampSystem.EnrollPartyJunSiMa = characterObject;
							TKLog.Official.Warning("在與隊伍見面時，無法獲取最高等級士卒，已默認選擇第一個士卒作為軍司馬。");
						}
						int junSiMaTier = characterObject.Tier;
						bool flag10 = false;
						int tempTier = junSiMaTier;
						Func<TroopRosterElement, bool> <>9__5;
						while (tempTier > 0 && !flag10)
						{
							int tempTier2 = tempTier;
							tempTier = tempTier2 - 1;
							IEnumerable<TroopRosterElement> source = list;
							Func<TroopRosterElement, bool> predicate;
							if ((predicate = <>9__5) == null)
							{
								predicate = (<>9__5 = ((TroopRosterElement troop) => troop.Character != null && troop.Character.Tier == tempTier));
							}
							List<TroopRosterElement> list2 = source.Where(predicate).ToList<TroopRosterElement>();
							bool flag11 = list2.Count > 0;
							if (flag11)
							{
								TKCampaign.Current.PlayerCampSystem.EnrollPartyJunXuGuan = list2.First<TroopRosterElement>().Character;
								flag10 = true;
							}
						}
						bool flag12 = !flag10;
						if (flag12)
						{
							List<TroopRosterElement> list3 = (from troop in list
							where troop.Character != null && troop.Character.Tier == junSiMaTier
							select troop).ToList<TroopRosterElement>();
							bool flag13 = list3.Count > 0;
							if (flag13)
							{
								TroopRosterElement randomElementInefficiently = Extensions.GetRandomElementInefficiently<TroopRosterElement>(list3);
								CharacterObject enrollPartyJunXuGuan = randomElementInefficiently.Character ?? list3.First<TroopRosterElement>().Character;
								TKCampaign.Current.PlayerCampSystem.EnrollPartyJunXuGuan = enrollPartyJunXuGuan;
							}
							else
							{
								TKCampaign.Current.PlayerCampSystem.EnrollPartyJunXuGuan = characterObject;
								TKLog.Official.Warning("在與隊伍見面時，無法獲取對應等級的士卒作為軍需官，已默認選擇軍司馬作為軍需官。");
							}
						}
						OfficialPositionEnrollPartyBehavior playerCampSystem = TKCampaign.Current.PlayerCampSystem;
						if (playerCampSystem.EnrollPartyJunSiMa == null)
						{
							playerCampSystem.EnrollPartyJunSiMa = list.First<TroopRosterElement>().Character;
						}
						playerCampSystem = TKCampaign.Current.PlayerCampSystem;
						if (playerCampSystem.EnrollPartyJunXuGuan == null)
						{
							playerCampSystem.EnrollPartyJunXuGuan = TKCampaign.Current.PlayerCampSystem.EnrollPartyJunSiMa;
						}
					}
				}
			}
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x00068348 File Offset: 0x00066548
		public static void MeetSomeoneOfTheTargetParty(PartyBase targetParty, PartyOfficer partyOfficer)
		{
			ConversationHelper.UpdatePlayerMeetWithPartyKeyCharacters(targetParty);
			ConversationCharacterData conversationCharacterData;
			conversationCharacterData..ctor(CharacterObject.PlayerCharacter, PartyBase.MainParty, true, false, false, false, false, false);
			ConversationCharacterData conversationCharacterData2 = default(ConversationCharacterData);
			PartyBase partyBase = (TKCampaign.Current.PlayerCampSystem.GetPlayerCurrentEnrolledParty() == null) ? TKCampaign.Current.PlayerCampSystem.CurrentEncounteredParty : TKCampaign.Current.PlayerCampSystem.GetPlayerCurrentEnrolledParty();
			switch (partyOfficer)
			{
			case PartyOfficer.General:
				conversationCharacterData2..ctor(partyBase.LeaderHero.CharacterObject, partyBase, true, false, false, false, false, false);
				Campaign.Current.CurrentConversationContext = 3;
				break;
			case PartyOfficer.JunSiMa:
				conversationCharacterData2..ctor(TKCampaign.Current.PlayerCampSystem.EnrollPartyJunSiMa, null, true, false, false, false, false, false);
				TKCampaign.Current.PlayerCampSystem.FlagPlayerWith(EnrollPartyConstants.PLAYER_TALKING_WITH_JUNSIMA);
				break;
			case PartyOfficer.JunXuGuan:
				conversationCharacterData2..ctor(TKCampaign.Current.PlayerCampSystem.EnrollPartyJunXuGuan, null, true, false, false, false, false, false);
				TKCampaign.Current.PlayerCampSystem.FlagPlayerWith(EnrollPartyConstants.PLAYER_TALKING_WITH_JUNXUGUAN);
				break;
			}
			CampaignMapConversation.OpenConversation(conversationCharacterData, conversationCharacterData2);
			TKLog.Instance.Debug("居然是异步...");
		}

		// Token: 0x06000B58 RID: 2904 RVA: 0x00068474 File Offset: 0x00066674
		public static void MeetPromotedSoldierToCompanion(Hero soldierPromotedToCompanion)
		{
			bool flag = soldierPromotedToCompanion == null;
			if (flag)
			{
				TKLog.Instance.Error("错误：晋升的士兵对象为空！");
			}
			else
			{
				bool flag2 = CharacterObject.PlayerCharacter == null || PartyBase.MainParty == null;
				if (flag2)
				{
					TKLog.Instance.Error("错误：无法获取玩家角色或玩家队伍！");
				}
				else
				{
					bool flag3 = ConversationHelper.IsHeroInPartyOrPrisoner(soldierPromotedToCompanion, PartyBase.MainParty);
					bool flag4 = flag3;
					if (flag4)
					{
						TKLog.Instance.Debug(string.Format("{0} 已经在你的队伍中，无需触发对话！", soldierPromotedToCompanion.Name));
					}
					else
					{
						try
						{
							ConversationCharacterData conversationCharacterData;
							conversationCharacterData..ctor(CharacterObject.PlayerCharacter, PartyBase.MainParty, true, false, false, false, false, false);
							bool flag5 = true;
							bool flag6 = soldierPromotedToCompanion.BattleEquipment != null;
							if (flag6)
							{
								flag5 = soldierPromotedToCompanion.BattleEquipment.Horse.IsInvalid();
							}
							CharacterObject characterObject = soldierPromotedToCompanion.CharacterObject;
							MobileParty partyBelongedTo = soldierPromotedToCompanion.PartyBelongedTo;
							ConversationCharacterData conversationCharacterData2;
							conversationCharacterData2..ctor(characterObject, (partyBelongedTo != null) ? partyBelongedTo.Party : null, flag5, false, true, false, false, false);
							CampaignMapConversation.OpenConversation(conversationCharacterData, conversationCharacterData2);
						}
						catch (Exception arg)
						{
							TKLog.Instance.Error(string.Format("打开对话失败：{0}", arg));
						}
					}
				}
			}
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x000685A4 File Offset: 0x000667A4
		private static bool IsHeroInPartyOrPrisoner(Hero hero, PartyBase party)
		{
			bool flag = hero == null || party == null || string.IsNullOrEmpty(hero.StringId) || party.MemberRoster == null || party.PrisonRoster == null;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				string stringId = hero.StringId;
				bool flag2 = false;
				for (int i = party.MemberRoster.Count - 1; i >= 0; i--)
				{
					TroopRosterElement? troopRosterElement = new TroopRosterElement?(party.MemberRoster.GetElementCopyAtIndex(i));
					CharacterObject character = troopRosterElement.Value.Character;
					flag2 = (character != null && character.HeroObject != null && !string.IsNullOrEmpty(character.HeroObject.StringId) && character.HeroObject.StringId == stringId);
				}
				bool flag3 = false;
				for (int j = party.PrisonRoster.Count - 1; j >= 0; j--)
				{
					TroopRosterElement? troopRosterElement2 = new TroopRosterElement?(party.PrisonRoster.GetElementCopyAtIndex(j));
					CharacterObject character2 = troopRosterElement2.Value.Character;
					flag3 = (character2 != null && character2.HeroObject != null && !string.IsNullOrEmpty(character2.HeroObject.StringId) && character2.HeroObject.StringId == stringId);
				}
				MobileParty partyBelongedTo = hero.PartyBelongedTo;
				bool flag4 = ((partyBelongedTo != null) ? partyBelongedTo.Party : null) == party;
				result = (flag2 || flag3 || flag4);
			}
			return result;
		}
	}
}
