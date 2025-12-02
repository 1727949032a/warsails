using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ComponentInterfaces;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000129 RID: 297
	public class NavalMissionShipParametersModel : MissionShipParametersModel
	{
		// Token: 0x06001366 RID: 4966 RVA: 0x000875A0 File Offset: 0x000857A0
		public override int CalculateMainDeckCrewSize(IShipOrigin shipOrigin, Agent captain)
		{
			ExplainedNumber explainedNumber;
			explainedNumber..ctor((float)shipOrigin.MainDeckCrewCapacity, false, null);
			if (captain != null)
			{
				CharacterObject characterObject = captain.Character as CharacterObject;
				if (characterObject != null)
				{
					PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Boatswain.PopularCaptain, characterObject, ref explainedNumber);
				}
			}
			return MathF.Min(MathF.Ceiling(explainedNumber.ResultNumber), shipOrigin.TotalCrewCapacity);
		}

		// Token: 0x06001367 RID: 4967 RVA: 0x000875F4 File Offset: 0x000857F4
		public override float CalculateWindBonus(IShipOrigin shipOrigin, Agent captain, float baseSailForceMagnitude)
		{
			ExplainedNumber explainedNumber;
			explainedNumber..ctor(baseSailForceMagnitude, false, null);
			if (captain != null)
			{
				CharacterObject characterObject = captain.Character as CharacterObject;
				if (characterObject != null)
				{
					int skillValue = characterObject.GetSkillValue(NavalSkills.Shipmaster);
					SkillHelper.AddSkillBonusForSkillLevel(NavalSkillEffects.WindBonus, ref explainedNumber, skillValue);
					PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Shipmaster.Windborne, characterObject, ref explainedNumber);
				}
			}
			return explainedNumber.ResultNumber;
		}

		// Token: 0x06001368 RID: 4968 RVA: 0x0008764C File Offset: 0x0008584C
		public override float CalculateOarForceMultiplier(Agent pilotAgent, float baseOarForceMultiplier)
		{
			ExplainedNumber explainedNumber;
			explainedNumber..ctor(baseOarForceMultiplier, false, null);
			explainedNumber.LimitMin(0f);
			Agent agent;
			if (pilotAgent == null)
			{
				agent = null;
			}
			else
			{
				Formation formation = pilotAgent.Formation;
				agent = ((formation != null) ? formation.Captain : null);
			}
			Agent agent2 = agent;
			if (agent2 != null)
			{
				CharacterObject characterObject = agent2.Character as CharacterObject;
				if (characterObject != null)
				{
					PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Shipmaster.ChainToOars, characterObject, ref explainedNumber);
				}
			}
			return explainedNumber.ResultNumber;
		}
	}
}
