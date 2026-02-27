using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.Inventory;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using YiGu.ThreeKingdoms.Modules.GhostMarketplace.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.GhostMarketplace
{
	// Token: 0x02000225 RID: 549
	public class GhostMarketplaceTownNpc : CampaignBehaviorBase
	{
		// Token: 0x06001205 RID: 4613 RVA: 0x000AEAC0 File Offset: 0x000ACCC0
		public ItemObject GetRandomItem(int level)
		{
			int index = MBRandom.RandomInt(0, this.ItemPriceScopes[level].ItemObjects.Count);
			return this.ItemPriceScopes[level].ItemObjects[index];
		}

		// Token: 0x06001206 RID: 4614 RVA: 0x000AEB00 File Offset: 0x000ACD00
		public void InitAddItem(ItemObject item)
		{
			foreach (GhostMarketplaceTownNpc.ItemPriceScope itemPriceScope in this.ItemPriceScopes)
			{
				bool flag = item.Value >= itemPriceScope.MinPrice && item.Value <= itemPriceScope.MaxPrice;
				if (flag)
				{
					itemPriceScope.ItemObjects.Add(item);
				}
			}
		}

		// Token: 0x06001207 RID: 4615 RVA: 0x000AEB60 File Offset: 0x000ACD60
		public override void RegisterEvents()
		{
			CampaignEvents.LocationCharactersAreReadyToSpawnEvent.AddNonSerializedListener(this, new Action<Dictionary<string, int>>(this.LocationCharactersAreReadyToSpawn));
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			CampaignEvents.PlayerInventoryExchangeEvent.AddNonSerializedListener(this, new Action<List<ValueTuple<ItemRosterElement, int>>, List<ValueTuple<ItemRosterElement, int>>, bool>(this.OnEndInventory));
			CampaignEvents.OnMissionEndedEvent.AddNonSerializedListener(this, new Action<IMission>(this.ClearTreasureBoxInfo));
			CampaignEvents.OnMissionStartedEvent.AddNonSerializedListener(this, new Action<IMission>(this.InitTreasureBox));
		}

		// Token: 0x06001208 RID: 4616 RVA: 0x000AEBE6 File Offset: 0x000ACDE6
		private void InitTreasureBox(IMission obj)
		{
			this.InitTreasureBox();
		}

		// Token: 0x06001209 RID: 4617 RVA: 0x000AEBF0 File Offset: 0x000ACDF0
		private void ClearTreasureBoxInfo(IMission obj)
		{
			this.ItemPriceScopes = null;
			this.ghostMarketplacetTreasureBox = null;
			this.isInit = false;
		}

		// Token: 0x0600120A RID: 4618 RVA: 0x000AEC08 File Offset: 0x000ACE08
		private void OnEndInventory(List<ValueTuple<ItemRosterElement, int>> arg1, List<ValueTuple<ItemRosterElement, int>> arg2, bool arg3)
		{
			foreach (ValueTuple<ItemRosterElement, int> valueTuple in arg1)
			{
				ItemRosterElement item = valueTuple.Item1;
				int amount = item.Amount;
				item = valueTuple.Item1;
				bool flag = item.EquipmentElement.Item.StringId.Contains(GhostMarketplaceData.Items[0].ItemId);
				if (flag)
				{
					for (int i = 0; i < amount; i++)
					{
						this.InitTreasureBox();
						item = valueTuple.Item1;
						string stringId = item.EquipmentElement.Item.StringId;
						int num = int.Parse(stringId.Substring(stringId.Length - 1));
						ItemObject randomItem = this.GetRandomItem(num - 1);
						MBTextManager.SetTextVariable("BXITEM_NAME", randomItem.Name, false);
						MBHelper.DisplayMessage("{=dkbxhde}打开宝箱获得了{BXITEM_NAME}", null);
						MobileParty.MainParty.ItemRoster.Add(new ItemRosterElement(randomItem, 1, null));
					}
					MobileParty.MainParty.ItemRoster.Remove(valueTuple.Item1);
				}
			}
			this.ClearTreasureBoxInfo(null);
		}

		// Token: 0x0600120B RID: 4619 RVA: 0x000AED78 File Offset: 0x000ACF78
		private void OnSessionLaunched(CampaignGameStarter campaignGameStarter)
		{
			campaignGameStarter.AddDialogLine("gm_npc_talk_start", "start", "gm_npc_buy", "{=nzzydyy}能在这里遇到我说明我们有缘", new ConversationSentence.OnConditionDelegate(this.Is_gm_npc), null, 100, null);
			campaignGameStarter.AddPlayerLine("gm_buy_info", "gm_npc_buy", "ghostMarketplace_buy_item_talk", "{=wzzgs}我在找鬼市商人", null, null, 100, null, null);
			campaignGameStarter.AddPlayerLine("gm_buy_info", "gm_npc_buy", "close_window", "{=gsdrl}打扰了", null, null, 100, null, null);
			campaignGameStarter.AddDialogLine("gm_npc_talk_end", "ghostMarketplace_buy_item_talk", "start", "{=hysmxyde}祝你好运", null, new ConversationSentence.OnConsequenceDelegate(this.Market), 100, null);
		}

		// Token: 0x0600120C RID: 4620 RVA: 0x000AEE20 File Offset: 0x000AD020
		private bool conversation_weaponsmith_talk_start_normal_on_condition()
		{
			return this.Is_gm_npc();
		}

		// Token: 0x0600120D RID: 4621 RVA: 0x000AEE38 File Offset: 0x000AD038
		private bool Is_gm_npc()
		{
			return CharacterObject.OneToOneConversationCharacter.StringId == GhostMarketplaceTownNpc.gm_npc_id;
		}

		// Token: 0x0600120E RID: 4622 RVA: 0x000AEE60 File Offset: 0x000AD060
		private void InitTreasureBox()
		{
			bool flag = this.isInit;
			if (!flag)
			{
				this.isInit = true;
				List<GhostMarketplaceTownNpc.ItemPriceScope> list = new List<GhostMarketplaceTownNpc.ItemPriceScope>();
				foreach (GhostMarketplaceItemData ghostMarketplaceItemData in GhostMarketplaceData.Items)
				{
					list.Add(new GhostMarketplaceTownNpc.ItemPriceScope
					{
						MinPrice = ghostMarketplaceItemData.MinPrice,
						MaxPrice = ghostMarketplaceItemData.MaxPrice
					});
				}
				this.ItemPriceScopes = list.ToArray();
				this.ghostMarketplacetTreasureBox = new ItemRoster();
				foreach (ItemObject itemObject in Items.All)
				{
					bool flag2 = itemObject.StringId.Contains(GhostMarketplaceData.Items[0].ItemId);
					if (flag2)
					{
						int num = int.Parse(itemObject.StringId.Substring(itemObject.StringId.Length - 1));
						this.ghostMarketplacetTreasureBox.AddToCounts(itemObject, GhostMarketplaceData.Items[num - 1].Amount);
					}
					else
					{
						this.InitAddItem(itemObject);
					}
				}
				foreach (GhostMarketplaceTownNpc.ItemPriceScope itemPriceScope in this.ItemPriceScopes)
				{
					TKLog.Instance.Debug("初始化物品 " + itemPriceScope.ItemObjects.Count.ToString());
				}
			}
		}

		// Token: 0x0600120F RID: 4623 RVA: 0x000AF014 File Offset: 0x000AD214
		private void Market()
		{
			try
			{
				InventoryManager.OpenScreenAsTrade(this.ghostMarketplacetTreasureBox, Settlement.CurrentSettlement.Town, -1, null);
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error(ex, ex.Message);
				throw;
			}
		}

		// Token: 0x06001210 RID: 4624 RVA: 0x000AF064 File Offset: 0x000AD264
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06001211 RID: 4625 RVA: 0x000AF068 File Offset: 0x000AD268
		private void LocationCharactersAreReadyToSpawn(Dictionary<string, int> unusedUsablePointCount)
		{
			Location locationWithId = PlayerEncounter.LocationEncounter.Settlement.LocationComplex.GetLocationWithId("center");
			bool flag = CampaignMission.Current.Location == locationWithId && Campaign.Current.IsDay;
			if (flag)
			{
				this.AddTradersToCenter(unusedUsablePointCount);
			}
		}

		// Token: 0x06001212 RID: 4626 RVA: 0x000AF0B8 File Offset: 0x000AD2B8
		private void AddTradersToCenter(Dictionary<string, int> unusedUsablePointCount)
		{
			try
			{
				bool isCreate_gm_npc = GhostMarketplaceBehavior.isCreate_gm_npc;
				if (!isCreate_gm_npc)
				{
					Location locationWithId = Settlement.CurrentSettlement.LocationComplex.GetLocationWithId("center");
					locationWithId.AddLocationCharacters(new CreateLocationCharacterDelegate(GhostMarketplaceTownNpc.CreateGMnpc), Settlement.CurrentSettlement.Culture, 0, 1);
					this.InitTreasureBox();
					MBHelper.DisplayMessage("创建鬼市NPC完毕", null);
				}
			}
			catch (Exception ex)
			{
				TKLog.Instance.Error(ex, ex.Message);
				throw;
			}
		}

		// Token: 0x06001213 RID: 4627 RVA: 0x000AF14C File Offset: 0x000AD34C
		private static LocationCharacter CreateGMnpc(CultureObject culture, LocationCharacter.CharacterRelations relation)
		{
			Monster monsterWithSuffix = FaceGen.GetMonsterWithSuffix(CharacterObject.Find(GhostMarketplaceTownNpc.gm_npc_id).Race, "_settlement");
			return new LocationCharacter(new AgentData(new SimpleAgentOrigin(CharacterObject.Find(GhostMarketplaceTownNpc.gm_npc_id), -1, null, default(UniqueTroopDescriptor))).Monster(monsterWithSuffix).Age(MBRandom.RandomInt(Campaign.Current.Models.AgeModel.BecomeOldAge, Campaign.Current.Models.AgeModel.MaxAge)), new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddWandererBehaviors), "sp_merchant", true, relation, null, true, false, null, false, false, true);
		}

		// Token: 0x04000817 RID: 2071
		private static string gm_npc_id = "ghost_marketplace_npc";

		// Token: 0x04000818 RID: 2072
		private ItemRoster ghostMarketplacetTreasureBox;

		// Token: 0x04000819 RID: 2073
		public GhostMarketplaceTownNpc.ItemPriceScope[] ItemPriceScopes;

		// Token: 0x0400081A RID: 2074
		private bool isInit = false;

		// Token: 0x020003B4 RID: 948
		public class ItemPriceScope
		{
			// Token: 0x04000D7A RID: 3450
			public int MinPrice;

			// Token: 0x04000D7B RID: 3451
			public int MaxPrice;

			// Token: 0x04000D7C RID: 3452
			public List<ItemObject> ItemObjects = new List<ItemObject>();
		}
	}
}
