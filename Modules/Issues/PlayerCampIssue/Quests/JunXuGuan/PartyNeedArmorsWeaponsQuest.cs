using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;
using YiGu.ThreeKingdoms.Core;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Constants;
using YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.Issues.PlayerCampIssue.Quests.JunXuGuan
{
	// Token: 0x020001F7 RID: 503
	public class PartyNeedArmorsWeaponsQuest : TKPlayerCampQuestBase
	{
		// Token: 0x06001013 RID: 4115 RVA: 0x0009C552 File Offset: 0x0009A752
		public PartyNeedArmorsWeaponsQuest(string questId, Hero questGiver, Hero questReportTo, PartyOfficer campOfficer, CampaignTime duration, int rewardGold) : base(questId, questGiver, questReportTo, campOfficer, duration, rewardGold)
		{
			this.suppliesToCollect = new List<ItemRosterElement>();
			this.SetDialogs();
			base.InitializeQuestOnCreation();
		}

		// Token: 0x06001014 RID: 4116 RVA: 0x0009C57E File Offset: 0x0009A77E
		protected override void InitializeQuestOnGameLoad()
		{
			this.SetDialogs();
			this.UpdateQuestJournalEntry();
		}

		// Token: 0x06001015 RID: 4117 RVA: 0x0009C58F File Offset: 0x0009A78F
		protected override void SetDialogs()
		{
		}

		// Token: 0x06001016 RID: 4118 RVA: 0x0009C594 File Offset: 0x0009A794
		protected override void PrepareQuestIntroDialogs(DialogFlow questsIntroDialogFlow)
		{
			this.PrepareQuestItemRoster();
			StringBuilder stringBuilder = new StringBuilder();
			int i = 0;
			while (i < this.suppliesToCollect.Count)
			{
				ItemRosterElement itemRosterElement = this.suppliesToCollect[i];
				switch (itemRosterElement.EquipmentElement.Item.Type)
				{
				case 1:
					stringBuilder.AppendLine(string.Format("\t{0}\t{1}匹", itemRosterElement.EquipmentElement.Item.Name, itemRosterElement.Amount));
					break;
				case 2:
					stringBuilder.AppendLine(string.Format("\t{0}\t{1}把", itemRosterElement.EquipmentElement.Item.Name, itemRosterElement.Amount));
					break;
				case 3:
				case 4:
				case 24:
					stringBuilder.AppendLine(string.Format("\t{0}\t{1}柄", itemRosterElement.EquipmentElement.Item.Name, itemRosterElement.Amount));
					break;
				case 5:
				case 6:
				case 10:
					stringBuilder.AppendLine(string.Format("\t {0}\t{1}袋", itemRosterElement.EquipmentElement.Item.Name, itemRosterElement.Amount));
					break;
				case 7:
					stringBuilder.AppendLine(string.Format("\t{0}\t{1}面", itemRosterElement.EquipmentElement.Item.Name, itemRosterElement.Amount));
					break;
				case 8:
				case 9:
					stringBuilder.AppendLine(string.Format("\t {0}\t{1}张", itemRosterElement.EquipmentElement.Item.Name, itemRosterElement.Amount));
					break;
				case 11:
					stringBuilder.AppendLine(string.Format("\t{0}\t{1}石", itemRosterElement.EquipmentElement.Item.Name, itemRosterElement.Amount));
					break;
				case 12:
					stringBuilder.AppendLine(string.Format("\t{0}\t{1}顶", itemRosterElement.EquipmentElement.Item.Name, itemRosterElement.Amount));
					break;
				case 13:
				case 23:
					stringBuilder.AppendLine(string.Format("\t{0}\t{1}具", itemRosterElement.EquipmentElement.Item.Name, itemRosterElement.Amount));
					break;
				case 14:
				case 15:
				case 21:
				case 22:
					stringBuilder.AppendLine(string.Format("\t{0}\t{1}件", itemRosterElement.EquipmentElement.Item.Name, itemRosterElement.Amount));
					break;
				case 16:
				case 17:
				case 18:
				case 20:
					goto IL_301;
				case 19:
					stringBuilder.AppendLine(string.Format("\t{0}\t{1}头", itemRosterElement.EquipmentElement.Item.Name, itemRosterElement.Amount));
					break;
				default:
					goto IL_301;
				}
				IL_335:
				i++;
				continue;
				IL_301:
				stringBuilder.AppendLine(string.Format("\t {0}\t{1}件", itemRosterElement.EquipmentElement.Item.Name, itemRosterElement.Amount));
				goto IL_335;
			}
			questsIntroDialogFlow.NpcLine("关于此事，是目下我们需要筹集这些军备：\n" + stringBuilder.ToString(), null, null).NpcLine("可有兴趣帮忙奔走？", null, null);
		}

		// Token: 0x06001017 RID: 4119 RVA: 0x0009C918 File Offset: 0x0009AB18
		protected override void PrepareQuestDiscussDialogs(DialogFlow questsDiscussDialogFlow)
		{
			questsDiscussDialogFlow.NpcLine("哦，是关于军中物资补给一事啊。如何？所需物件都筹措完毕了吗？", null, null).BeginPlayerOptions().PlayerOption("尽皆齐备，请检查。", null).ClickableCondition(delegate(out TextObject explanation)
			{
				bool flag = this.isMetRequirement;
				bool result;
				if (flag)
				{
					explanation = new TextObject("", null);
					result = true;
				}
				else
				{
					explanation = new TextObject("尚有物资未筹措完备。", null);
					result = false;
				}
				return result;
			}).NpcLine("好！辛苦了！。", null, null).Consequence(delegate()
			{
				base.CompleteQuestWithSuccess();
			}).GotoDialogState("start").PlayerOption("此次物资筹备颇感棘手，烦请收回成命。", null).NpcLine("如此，我也只得另寻他人相助。就这样吧。", null, null).Consequence(delegate()
			{
				base.CompleteQuestWithCancel(null);
			}).GotoDialogState("start").PlayerOption("尚未完备，容我继续筹措。", null).GotoDialogState("op_junxuguan_discuss_quest").EndPlayerOptions();
		}

		// Token: 0x06001018 RID: 4120 RVA: 0x0009C9C8 File Offset: 0x0009ABC8
		protected override void RegisterEvents()
		{
			CampaignEvents.PlayerInventoryExchangeEvent.AddNonSerializedListener(this, new Action<List<ValueTuple<ItemRosterElement, int>>, List<ValueTuple<ItemRosterElement, int>>, bool>(this.OnPlayerInventoryExchange));
		}

		// Token: 0x06001019 RID: 4121 RVA: 0x0009C9E4 File Offset: 0x0009ABE4
		protected override void HourlyTick()
		{
			int versionNo = MobileParty.MainParty.ItemRoster.VersionNo;
			bool flag = this._playerInventoryVersionNo != versionNo;
			if (flag)
			{
				this.CheckAndHandleQuestSuccessConditions();
				this._playerInventoryVersionNo = versionNo;
			}
		}

		// Token: 0x0600101A RID: 4122 RVA: 0x0009CA24 File Offset: 0x0009AC24
		private void OnPlayerInventoryExchange(List<ValueTuple<ItemRosterElement, int>> purchasedItems, List<ValueTuple<ItemRosterElement, int>> soldItems, bool isTrading)
		{
			HashSet<ItemObject> hashSet = (from s in this.suppliesToCollect
			select s.EquipmentElement.Item).ToHashSet<ItemObject>();
			bool flag = false;
			foreach (ValueTuple<ItemRosterElement, int> valueTuple in purchasedItems)
			{
				ItemRosterElement item = valueTuple.Item1;
				bool flag2 = hashSet.Contains(item.EquipmentElement.Item);
				if (flag2)
				{
					flag = true;
					break;
				}
			}
			bool flag3 = false;
			foreach (ValueTuple<ItemRosterElement, int> valueTuple2 in soldItems)
			{
				ItemRosterElement item2 = valueTuple2.Item1;
				bool flag4 = hashSet.Contains(item2.EquipmentElement.Item);
				if (flag4)
				{
					flag3 = true;
					break;
				}
			}
			bool flag5 = flag || flag3;
			if (flag5)
			{
				this.CheckAndHandleQuestSuccessConditions();
			}
			this._playerInventoryVersionNo = MobileParty.MainParty.ItemRoster.VersionNo;
		}

		// Token: 0x0600101B RID: 4123 RVA: 0x0009CB5C File Offset: 0x0009AD5C
		private void CheckAndHandleQuestSuccessConditions()
		{
			this.UpdateQuestJournalEntry();
		}

		// Token: 0x0600101C RID: 4124 RVA: 0x0009CB68 File Offset: 0x0009AD68
		private void UpdateQuestJournalEntry()
		{
			HashSet<ItemObject> hashSet = (from s in this.suppliesToCollect
			select s.EquipmentElement.Item).ToHashSet<ItemObject>();
			Dictionary<ItemObject, int> dictionary = new Dictionary<ItemObject, int>();
			foreach (ItemRosterElement itemRosterElement in MobileParty.MainParty.ItemRoster)
			{
				foreach (ItemRosterElement itemRosterElement2 in this.suppliesToCollect)
				{
					bool flag = itemRosterElement2.EquipmentElement.Item == itemRosterElement.EquipmentElement.Item;
					if (flag)
					{
						bool flag2 = !dictionary.ContainsKey(itemRosterElement2.EquipmentElement.Item);
						if (flag2)
						{
							dictionary[itemRosterElement2.EquipmentElement.Item] = 0;
						}
						Dictionary<ItemObject, int> dictionary2 = dictionary;
						ItemObject item = itemRosterElement2.EquipmentElement.Item;
						dictionary2[item] += itemRosterElement.Amount;
						hashSet.Remove(itemRosterElement2.EquipmentElement.Item);
						break;
					}
				}
			}
			this.isMetRequirement = true;
			using (Dictionary<ItemObject, int>.Enumerator enumerator3 = dictionary.GetEnumerator())
			{
				while (enumerator3.MoveNext())
				{
					KeyValuePair<ItemObject, int> keyValuePair = enumerator3.Current;
					bool flag3 = (from s in this.suppliesToCollect
					where s.EquipmentElement.Item == keyValuePair.Key
					select s).FirstOrDefault<ItemRosterElement>().Amount > keyValuePair.Value;
					if (flag3)
					{
						this.armySupplyToBeCollectedLogs[keyValuePair.Key].UpdateCurrentProgress(keyValuePair.Value);
						this.isMetRequirement = false;
					}
					else
					{
						this.armySupplyToBeCollectedLogs[keyValuePair.Key].UpdateCurrentProgress(this.armySupplyToBeCollectedLogs[keyValuePair.Key].Range);
					}
				}
			}
			foreach (ItemObject key in hashSet)
			{
				this.armySupplyToBeCollectedLogs[key].UpdateCurrentProgress(0);
				this.isMetRequirement = false;
			}
		}

		// Token: 0x0600101D RID: 4125 RVA: 0x0009CE70 File Offset: 0x0009B070
		protected override void OnCompleteWithSuccess()
		{
			using (List<ItemRosterElement>.Enumerator enumerator = this.suppliesToCollect.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ItemRosterElement armyNeededSupply = enumerator.Current;
					List<ItemRosterElement> list = (from item in (from item in MobileParty.MainParty.ItemRoster
					where item.EquipmentElement.Item == armyNeededSupply.EquipmentElement.Item
					select item).ToList<ItemRosterElement>()
					orderby item.EquipmentElement.ItemValue
					select item).ToList<ItemRosterElement>();
					int num = armyNeededSupply.Amount;
					for (int i = 0; i < list.Count; i++)
					{
						ItemRosterElement item2 = list[i];
						bool flag = num >= item2.Amount;
						if (flag)
						{
							base.GiveItemBetween(Hero.MainHero, TKCampaign.Current.PlayerCampSystem.BelongingPartyLeader, item2, item2.Amount);
							num -= item2.Amount;
						}
						else
						{
							base.GiveItemBetween(Hero.MainHero, TKCampaign.Current.PlayerCampSystem.BelongingPartyLeader, item2, num);
							num = 0;
						}
						bool flag2 = num <= 0;
						if (flag2)
						{
							break;
						}
					}
				}
			}
			Dictionary<CharacterObject, int> dictionary;
			Dictionary<CharacterObject, int> dictionary2;
			int meritChange;
			this.FinalizeQuestReward(out dictionary, out dictionary2, out meritChange);
			PartyBase playerCurrentEnrolledParty = TKCampaign.Current.PlayerCampSystem.GetPlayerCurrentEnrolledParty();
			foreach (KeyValuePair<CharacterObject, int> keyValuePair in dictionary)
			{
				playerCurrentEnrolledParty.MemberRoster.AddToCounts(keyValuePair.Key, -keyValuePair.Value, false, 0, 0, true, -1);
			}
			foreach (KeyValuePair<CharacterObject, int> keyValuePair2 in dictionary2)
			{
				playerCurrentEnrolledParty.MemberRoster.AddToCounts(keyValuePair2.Key, keyValuePair2.Value, false, 0, 0, true, -1);
			}
			TKCampaign.Current.OfficialPositionSystem.ApplyMeritChange(Hero.MainHero, meritChange, true);
			base.OnCompleteWithSuccess();
		}

		// Token: 0x0600101E RID: 4126 RVA: 0x0009D0F0 File Offset: 0x0009B2F0
		public override void OnCanceled()
		{
			Dictionary<CharacterObject, int> dictionary;
			Dictionary<CharacterObject, int> dictionary2;
			int num;
			this.FinalizeQuestReward(out dictionary, out dictionary2, out num);
			TKCampaign.Current.OfficialPositionSystem.ApplyMeritChange(Hero.MainHero, -num / 3, true);
			base.OnCanceled();
		}

		// Token: 0x0600101F RID: 4127 RVA: 0x0009D12C File Offset: 0x0009B32C
		protected override void OnTimedOut()
		{
			Dictionary<CharacterObject, int> dictionary;
			Dictionary<CharacterObject, int> dictionary2;
			int num;
			this.FinalizeQuestReward(out dictionary, out dictionary2, out num);
			TKCampaign.Current.OfficialPositionSystem.ApplyMeritChange(Hero.MainHero, -num / 2, true);
			base.OnCanceled();
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06001020 RID: 4128 RVA: 0x0009D168 File Offset: 0x0009B368
		public override TextObject Title
		{
			get
			{
				return new TextObject("{=" + this.TextObjectLocalizationPrefix + "Title}采买军需", null);
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06001021 RID: 4129 RVA: 0x0009D185 File Offset: 0x0009B385
		public override bool IsRemainingTimeHidden
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001022 RID: 4130 RVA: 0x0009D188 File Offset: 0x0009B388
		public override void StartTKQuest()
		{
			TKCampaign.Current.PlayerCampSystem.FlagPlayerWith(EnrollPartyConstants.PLAYER_CAN_LEAVE_CAMP);
			base.StartTKQuest();
		}

		// Token: 0x06001023 RID: 4131 RVA: 0x0009D1A8 File Offset: 0x0009B3A8
		private void PrepareQuestItemRoster()
		{
			PartyBase playerCurrentEnrolledParty = TKCampaign.Current.PlayerCampSystem.GetPlayerCurrentEnrolledParty();
			this.questComplexLevel = this.GetQuestComplexityBaseValue(playerCurrentEnrolledParty);
			Dictionary<int, float> dictionary = this.CalculatePartyTroopTiers(playerCurrentEnrolledParty);
			float num = 0f;
			int lowestArmySupplyTier = 0;
			int highestArmySupplyTier = 0;
			for (int i = 1; i < dictionary.Keys.Max(); i++)
			{
				bool flag = dictionary.ContainsKey(i);
				if (flag)
				{
					num += dictionary[i];
				}
				bool flag2 = (double)num > 0.4;
				if (flag2)
				{
					lowestArmySupplyTier = ((i - 1 < 1) ? 1 : (i - 1));
					highestArmySupplyTier = ((lowestArmySupplyTier + 1 > 6) ? 6 : (lowestArmySupplyTier + 1));
					break;
				}
			}
			int num2 = (playerCurrentEnrolledParty.MemberRoster.TotalRegulars / 35 < 2) ? 2 : (playerCurrentEnrolledParty.MemberRoster.TotalRegulars / 35);
			List<Settlement> list = this.FindNearestNSettlements(playerCurrentEnrolledParty.MobileParty, 4);
			bool flag3 = list.Count < num2;
			if (flag3)
			{
				num2 = list.Count;
			}
			num2 = MBRandom.RandomInt(1, num2);
			this.questComplexLevel += num2 - 1;
			Dictionary<ItemObject, int> armySuppliesToCollect = new Dictionary<ItemObject, int>();
			HashSet<Settlement> hashSet = new HashSet<Settlement>();
			Func<ItemRosterElement, bool> <>9__4;
			Action<ItemRosterElement> <>9__5;
			ItemRosterElement item5;
			for (int j = 0; j < num2; j++)
			{
				Settlement settlement;
				do
				{
					settlement = list[MBRandom.RandomInt(0, list.Count)];
				}
				while (hashSet.Contains(settlement));
				IEnumerable<ItemRosterElement> itemRoster = settlement.ItemRoster;
				Func<ItemRosterElement, bool> predicate;
				if ((predicate = <>9__4) == null)
				{
					predicate = (<>9__4 = ((ItemRosterElement townSellingItem) => !townSellingItem.IsEmpty && townSellingItem.Amount > 0 && !townSellingItem.EquipmentElement.Item.IsCivilian && ((townSellingItem.EquipmentElement.Item.HasArmorComponent && townSellingItem.EquipmentElement.Item.Tier >= lowestArmySupplyTier && townSellingItem.EquipmentElement.Item.Tier <= highestArmySupplyTier) || townSellingItem.EquipmentElement.Item.IsFood || (townSellingItem.EquipmentElement.Item.HasHorseComponent && townSellingItem.EquipmentElement.Item.Tier >= lowestArmySupplyTier / 2 && townSellingItem.EquipmentElement.Item.Tier <= highestArmySupplyTier / 2) || (townSellingItem.EquipmentElement.Item.HasWeaponComponent && townSellingItem.EquipmentElement.Item.Tier >= lowestArmySupplyTier && townSellingItem.EquipmentElement.Item.Tier <= highestArmySupplyTier))));
				}
				List<ItemRosterElement> list2 = itemRoster.Where(predicate).ToList<ItemRosterElement>();
				List<ItemRosterElement> list3 = list2;
				Action<ItemRosterElement> action;
				if ((action = <>9__5) == null)
				{
					action = (<>9__5 = delegate(ItemRosterElement armySupplyItem)
					{
						Dictionary<ItemObject, int> armySuppliesToCollect;
						bool flag11 = !armySuppliesToCollect.ContainsKey(armySupplyItem.EquipmentElement.Item);
						if (flag11)
						{
							armySuppliesToCollect[armySupplyItem.EquipmentElement.Item] = 0;
						}
						armySuppliesToCollect = armySuppliesToCollect;
						ItemObject item5 = armySupplyItem.EquipmentElement.Item;
						armySuppliesToCollect[item5] += armySupplyItem.Amount;
					});
				}
				list3.ForEach(action);
				hashSet.Add(settlement);
			}
			List<ItemRosterElement> list4 = new List<ItemRosterElement>();
			List<ItemRosterElement> list5 = new List<ItemRosterElement>();
			List<ItemRosterElement> list6 = new List<ItemRosterElement>();
			List<ItemRosterElement> list7 = new List<ItemRosterElement>();
			foreach (KeyValuePair<ItemObject, int> keyValuePair in armySuppliesToCollect)
			{
				bool hasWeaponComponent = keyValuePair.Key.HasWeaponComponent;
				if (hasWeaponComponent)
				{
					list4.Add(new ItemRosterElement(keyValuePair.Key, keyValuePair.Value, null));
				}
				else
				{
					bool hasArmorComponent = keyValuePair.Key.HasArmorComponent;
					if (hasArmorComponent)
					{
						list5.Add(new ItemRosterElement(keyValuePair.Key, keyValuePair.Value, null));
					}
					else
					{
						bool hasHorseComponent = keyValuePair.Key.HasHorseComponent;
						if (hasHorseComponent)
						{
							list6.Add(new ItemRosterElement(keyValuePair.Key, keyValuePair.Value, null));
						}
						else
						{
							bool isFood = keyValuePair.Key.IsFood;
							if (isFood)
							{
								list7.Add(new ItemRosterElement(keyValuePair.Key, keyValuePair.Value, null));
							}
						}
					}
				}
			}
			list4 = (from item in list4
			orderby item.Amount descending
			select item).ToList<ItemRosterElement>();
			list5 = (from item in list5
			orderby item.Amount descending
			select item).ToList<ItemRosterElement>();
			list6 = (from item in list6
			orderby item.Amount descending
			select item).ToList<ItemRosterElement>();
			list7 = (from item in list7
			orderby item.Amount descending
			select item).ToList<ItemRosterElement>();
			int num3 = (playerCurrentEnrolledParty.MemberRoster.TotalRegulars - playerCurrentEnrolledParty.MemberRoster.TotalWoundedRegulars) / 30 + playerCurrentEnrolledParty.MemberRoster.TotalWoundedRegulars / 15 + MBRandom.RandomInt(-playerCurrentEnrolledParty.MemberRoster.TotalRegulars / 45 * 2, playerCurrentEnrolledParty.MemberRoster.TotalRegulars / 45);
			num3 = ((num3 < 4) ? 4 : num3);
			int num4 = (playerCurrentEnrolledParty.MemberRoster.TotalRegulars - playerCurrentEnrolledParty.MemberRoster.TotalWoundedRegulars) / 40 + playerCurrentEnrolledParty.MemberRoster.TotalWoundedRegulars / 20 + MBRandom.RandomInt(-playerCurrentEnrolledParty.MemberRoster.TotalRegulars / 45 * 2, playerCurrentEnrolledParty.MemberRoster.TotalRegulars / 60);
			num4 = ((num4 < 2) ? 2 : num4);
			int num5 = num4;
			float num6 = (float)playerCurrentEnrolledParty.MemberRoster.TotalRegulars / 800f;
			int num7 = 2 + num2;
			num7 = ((num7 > 5) ? 5 : num7);
			int num8 = 0;
			int num9 = 0;
			int num10 = 0;
			int num11 = 0;
			int num12 = 15;
			while (num7 > 0 && num12-- > 0)
			{
				bool flag4 = list4.Count > num8;
				if (flag4)
				{
					num8 += MBRandom.RandomInt(0, 2);
					num7 -= num8;
				}
				bool flag5 = num7 > 0;
				if (flag5)
				{
					bool flag6 = list5.Count > num9;
					if (flag6)
					{
						num9 += MBRandom.RandomInt(0, 2);
						num7 -= num9;
					}
					bool flag7 = num7 > 0;
					if (flag7)
					{
						bool flag8 = list6.Count > num10;
						if (flag8)
						{
							num10 += MBRandom.RandomInt(0, 2);
							num7 -= num10;
						}
						bool flag9 = num7 > 0;
						if (flag9)
						{
							bool flag10 = list7.Count > num11;
							if (flag10)
							{
								num11 += MBRandom.RandomInt(0, 2);
								num7 -= num11;
							}
						}
					}
				}
			}
			this.suppliesToCollect = new List<ItemRosterElement>();
			while (num8 > 0 && num3 > 0 && list4.Count > 0)
			{
				item5..ctor(list4.First<ItemRosterElement>().EquipmentElement.Item, (num3 < list4.First<ItemRosterElement>().Amount) ? num3 : list4.First<ItemRosterElement>().Amount, null);
				this.suppliesToCollect.Add(item5);
				num3 -= item5.Amount;
				num8--;
				list4.RemoveAt(0);
			}
			while (num9 > 0 && num4 > 0 && list5.Count > 0)
			{
				ItemRosterElement item2;
				item2..ctor(list5.First<ItemRosterElement>().EquipmentElement.Item, (num4 < list5.First<ItemRosterElement>().Amount) ? num4 : list5.First<ItemRosterElement>().Amount, null);
				this.suppliesToCollect.Add(item2);
				num4 -= item2.Amount;
				num9--;
				list5.RemoveAt(0);
			}
			while (num10 > 0 && num5 > 0 && list6.Count > 0)
			{
				ItemRosterElement item3;
				item3..ctor(list6.First<ItemRosterElement>().EquipmentElement.Item, (num5 < list6.First<ItemRosterElement>().Amount) ? num5 : list6.First<ItemRosterElement>().Amount, null);
				this.suppliesToCollect.Add(item3);
				num5 -= item3.Amount;
				num10--;
				list6.RemoveAt(0);
			}
			while (num11 > 0 && list7.Count > 0)
			{
				ItemRosterElement item4;
				item4..ctor(list7.First<ItemRosterElement>().EquipmentElement.Item, (int)((float)list7.First<ItemRosterElement>().Amount * num6), null);
				this.suppliesToCollect.Add(item4);
				num11--;
				list7.RemoveAt(0);
			}
			this.questComplexLevel += this.suppliesToCollect.Count - 2;
		}

		// Token: 0x06001024 RID: 4132 RVA: 0x0009D9B4 File Offset: 0x0009BBB4
		private List<Settlement> FindNearestNSettlements(MobileParty mobileParty, int totalSettlementsToFind)
		{
			List<Settlement> list = (from s in mobileParty.ActualClan.Kingdom.Settlements
			where s.IsTown
			select s).ToList<Settlement>();
			bool flag = list != null && list.Count >= totalSettlementsToFind;
			List<Settlement> result;
			if (flag)
			{
				bool flag2 = list.Count == totalSettlementsToFind;
				if (flag2)
				{
					result = list;
				}
				else
				{
					list = (from s in list
					orderby Campaign.Current.Models.MapDistanceModel.GetDistance(mobileParty, s)
					select s).ToList<Settlement>();
					list = list.Take(totalSettlementsToFind).ToList<Settlement>();
					result = list;
				}
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06001025 RID: 4133 RVA: 0x0009DA6C File Offset: 0x0009BC6C
		private int GetQuestComplexityBaseValue(PartyBase partyBase)
		{
			int totalRegulars = partyBase.MemberRoster.TotalRegulars;
			bool flag = totalRegulars <= 60;
			int result;
			if (flag)
			{
				result = totalRegulars / 20 + 1;
			}
			else
			{
				bool flag2 = totalRegulars <= 120;
				if (flag2)
				{
					result = (totalRegulars - 60) / 30 + 1 + 3;
				}
				else
				{
					bool flag3 = totalRegulars <= 200;
					if (flag3)
					{
						result = (totalRegulars - 120) / 40 + 1 + 3 + 2;
					}
					else
					{
						result = (totalRegulars - 200) / 45 + 1 + 3 + 2 + 2;
					}
				}
			}
			return result;
		}

		// Token: 0x06001026 RID: 4134 RVA: 0x0009DAFC File Offset: 0x0009BCFC
		private Dictionary<int, float> CalculatePartyTroopTiers(PartyBase party)
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			foreach (TroopRosterElement troopRosterElement in party.MemberRoster.GetTroopRoster())
			{
				bool flag = !troopRosterElement.Character.IsHero;
				if (flag)
				{
					bool flag2 = !dictionary.ContainsKey(troopRosterElement.Character.Tier);
					if (flag2)
					{
						dictionary[troopRosterElement.Character.Tier] = 0;
					}
					Dictionary<int, int> dictionary2 = dictionary;
					int tier = troopRosterElement.Character.Tier;
					dictionary2[tier] += troopRosterElement.Number;
				}
			}
			float num = (float)party.MemberRoster.TotalRegulars;
			Dictionary<int, float> dictionary3 = new Dictionary<int, float>();
			foreach (KeyValuePair<int, int> keyValuePair in dictionary)
			{
				dictionary3[keyValuePair.Key] = (float)keyValuePair.Value / num;
				TKLog.Instance.Debug(string.Format("军中士卒等级{0}，占比{1}", keyValuePair.Key, dictionary3[keyValuePair.Key]));
			}
			return dictionary3;
		}

		// Token: 0x06001027 RID: 4135 RVA: 0x0009DC74 File Offset: 0x0009BE74
		private void FinalizeQuestReward(out Dictionary<CharacterObject, int> soldiersToUpgradeDict, out Dictionary<CharacterObject, int> soldiersUpgradeTargetDict, out int meritChange)
		{
			PartyBase playerCurrentEnrolledParty = TKCampaign.Current.PlayerCampSystem.GetPlayerCurrentEnrolledParty();
			Dictionary<int, float> dictionary = this.CalculatePartyTroopTiers(playerCurrentEnrolledParty);
			float num = 0f;
			int num2 = 0;
			for (int k = 1; k < dictionary.Keys.Max(); k++)
			{
				bool flag = dictionary.ContainsKey(k);
				if (flag)
				{
					num += dictionary[k];
				}
				bool flag2 = (double)num > 0.6;
				if (flag2)
				{
					num2 = k;
					break;
				}
			}
			soldiersToUpgradeDict = new Dictionary<CharacterObject, int>();
			soldiersUpgradeTargetDict = new Dictionary<CharacterObject, int>();
			int num3 = this.CalculateMaxRegularsToBeUpLeveled();
			meritChange = 0;
			int i;
			int num4;
			for (i = 1; i <= num2; i = num4 + 1)
			{
				bool flag3 = dictionary.ContainsKey(i);
				if (flag3)
				{
					int j = (int)((float)num3 * (dictionary[i] / num));
					TroopRosterElement[] array = (from troop in playerCurrentEnrolledParty.MemberRoster.GetTroopRoster()
					where !troop.Character.IsHero && troop.Character.Tier == i
					select troop).ToArray<TroopRosterElement>();
					bool flag4 = array.Length != 0;
					if (flag4)
					{
						while (j > 0)
						{
							CharacterObject character = array[MBRandom.RandomInt(0, array.Length)].Character;
							CharacterObject[] upgradeTargets = character.UpgradeTargets;
							bool flag5 = upgradeTargets.Length != 0;
							if (flag5)
							{
								bool flag6 = !soldiersToUpgradeDict.ContainsKey(character);
								if (flag6)
								{
									soldiersToUpgradeDict[character] = 0;
								}
								Dictionary<CharacterObject, int> dictionary2 = soldiersToUpgradeDict;
								CharacterObject key = character;
								num4 = dictionary2[key];
								dictionary2[key] = num4 + 1;
								CharacterObject characterObject = upgradeTargets[MBRandom.RandomInt(0, upgradeTargets.Length)];
								bool flag7 = !soldiersUpgradeTargetDict.ContainsKey(characterObject);
								if (flag7)
								{
									soldiersUpgradeTargetDict[characterObject] = 0;
								}
								Dictionary<CharacterObject, int> dictionary3 = soldiersUpgradeTargetDict;
								key = characterObject;
								num4 = dictionary3[key];
								dictionary3[key] = num4 + 1;
								meritChange += TKCampaign.Current.OfficialPositionSystem.CharacterToMerit(characterObject, 6f);
							}
							j--;
						}
					}
				}
				num4 = i;
			}
		}

		// Token: 0x06001028 RID: 4136 RVA: 0x0009DEA4 File Offset: 0x0009C0A4
		private int CalculateMaxRegularsToBeUpLeveled()
		{
			bool flag = this.questComplexLevel <= 2;
			int result;
			if (flag)
			{
				result = 3;
			}
			else
			{
				bool flag2 = this.questComplexLevel <= 5;
				if (flag2)
				{
					result = this.questComplexLevel;
				}
				else
				{
					bool flag3 = this.questComplexLevel <= 11;
					if (flag3)
					{
						result = (this.questComplexLevel - 5) / 2 + 5;
					}
					else
					{
						bool flag4 = this.questComplexLevel <= 20;
						if (flag4)
						{
							result = (this.questComplexLevel - 11) / 3 + 5 + 3;
						}
						else
						{
							result = (this.questComplexLevel - 20) / 4 + 5 + 3 + 3;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06001029 RID: 4137 RVA: 0x0009DF3E File Offset: 0x0009C13E
		private void HandleSoldierUpgrade()
		{
		}

		// Token: 0x0600102A RID: 4138 RVA: 0x0009DF44 File Offset: 0x0009C144
		protected override void OnStartQuest()
		{
			base.OnStartQuest();
			TextObject textObject = new TextObject("{=" + this.TextObjectLocalizationPrefix + "QuestIntro}近日军中兵器甲胄多有损毁，将军着人采买短缺军用，以备所需。", null);
			base.AddLog(textObject, false);
			this.armySupplyToBeCollectedLogs = new Dictionary<ItemObject, JournalLog>();
			foreach (ItemRosterElement itemRosterElement in this.suppliesToCollect)
			{
				this.armySupplyToBeCollectedLogs.Add(itemRosterElement.EquipmentElement.Item, base.AddDiscreteLog(new TextObject("所需物资：", null), itemRosterElement.EquipmentElement.Item.Name, 0, itemRosterElement.Amount, null, false));
			}
			TextObject textObject2 = new TextObject("{=" + this.TextObjectLocalizationPrefix + "QuestReportTo}物资筹措完备后，向军需官报告此事。", null);
			base.AddLog(textObject2, false);
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x0600102B RID: 4139 RVA: 0x0009E040 File Offset: 0x0009C240
		protected override string TextObjectLocalizationPrefix
		{
			get
			{
				return "PartyNeedArmorsWeapons_";
			}
		}

		// Token: 0x04000764 RID: 1892
		private int _playerInventoryVersionNo;

		// Token: 0x04000765 RID: 1893
		private bool isMetRequirement;

		// Token: 0x04000766 RID: 1894
		[SaveableField(1)]
		private Dictionary<ItemObject, JournalLog> armySupplyToBeCollectedLogs;

		// Token: 0x04000767 RID: 1895
		[SaveableField(2)]
		private List<ItemRosterElement> suppliesToCollect;

		// Token: 0x04000768 RID: 1896
		[SaveableField(3)]
		private int questComplexLevel;
	}
}
