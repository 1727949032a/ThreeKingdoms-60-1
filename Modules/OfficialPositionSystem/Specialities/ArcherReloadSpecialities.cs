using System;
using HarmonyLib;
using SandBox.GameComponents;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem;
using YiGu.ThreeKingdoms.Modules.SpecialitySystem.Models;
using YiGu.ThreeKingdoms.Utils;

namespace YiGu.ThreeKingdoms.Modules.OfficialPositionSystem.Specialities
{
	// Token: 0x02000117 RID: 279
	[HarmonyPatch(typeof(SandboxAgentStatCalculateModel))]
	public class ArcherReloadSpecialities
	{
		// Token: 0x06000687 RID: 1671 RVA: 0x0004DF50 File Offset: 0x0004C150
		[HarmonyPostfix]
		[HarmonyPatch("UpdateAgentStats")]
		private static void Postfix(Agent agent, ref AgentDrivenProperties agentDrivenProperties)
		{
			bool isHuman = agent.IsHuman;
			if (isHuman)
			{
				CharacterObject characterObject = agent.Character as CharacterObject;
				MissionEquipment equipment = agent.Equipment;
				EquipmentIndex wieldedItemIndex = agent.GetWieldedItemIndex(0);
				WeaponComponentData weaponComponentData = (wieldedItemIndex != -1) ? equipment[wieldedItemIndex].CurrentUsageItem : null;
				bool flag = !characterObject.IsMounted && weaponComponentData != null && weaponComponentData.IsRangedWeapon;
				bool flag2 = flag;
				if (flag2)
				{
					ExplainedNumber explainedNumber;
					explainedNumber..ctor(agentDrivenProperties.ReloadSpeed, false, null);
					Hero agentPartyLeader = SpecialityHelper.GetAgentPartyLeader(agent);
					bool flag3 = agentPartyLeader != null;
					if (flag3)
					{
						float resultNumber = explainedNumber.ResultNumber;
						TKLog.Speciality.Debug(string.Format("[特性系统] 步弓手拔箭速度 before：{0}", resultNumber));
						SpecialityHelper.AddPerkBonusForCharacter(SpecialityCollection.FootArcherReload, agentPartyLeader, ref resultNumber, 1);
						TKLog.Speciality.Debug(string.Format("[特性系统] 步弓手拔箭速度 after：{0}", resultNumber));
						agentDrivenProperties.ReloadSpeed = resultNumber;
					}
				}
			}
		}
	}
}
