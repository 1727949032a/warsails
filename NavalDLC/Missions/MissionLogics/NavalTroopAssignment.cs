using System;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.MissionLogics
{
	// Token: 0x020000CB RID: 203
	internal struct NavalTroopAssignment
	{
		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000F90 RID: 3984 RVA: 0x00072643 File Offset: 0x00070843
		public bool HasAgent
		{
			get
			{
				return this.Agent != null;
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06000F91 RID: 3985 RVA: 0x0007264E File Offset: 0x0007084E
		public bool IsValid
		{
			get
			{
				return this.Origin != null;
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06000F92 RID: 3986 RVA: 0x00072659 File Offset: 0x00070859
		public int Priority
		{
			get
			{
				return NavalTroopAssignment.GetPriority(this.Origin, this.Agent);
			}
		}

		// Token: 0x06000F93 RID: 3987 RVA: 0x0007266C File Offset: 0x0007086C
		private NavalTroopAssignment(IAgentOriginBase origin, Agent agent = null)
		{
			this.Origin = origin;
			this.Agent = agent;
		}

		// Token: 0x06000F94 RID: 3988 RVA: 0x0007267C File Offset: 0x0007087C
		public bool Equals(in NavalTroopAssignment other)
		{
			return this.Origin == other.Origin && this.Agent == other.Agent;
		}

		// Token: 0x06000F95 RID: 3989 RVA: 0x0007269C File Offset: 0x0007089C
		public static NavalTroopAssignment Invalid()
		{
			return new NavalTroopAssignment(null, null);
		}

		// Token: 0x06000F96 RID: 3990 RVA: 0x000726A5 File Offset: 0x000708A5
		public static NavalTroopAssignment Create(IAgentOriginBase origin, Agent agent = null)
		{
			return new NavalTroopAssignment(origin, agent);
		}

		// Token: 0x06000F97 RID: 3991 RVA: 0x000726B0 File Offset: 0x000708B0
		public static int GetPriority(IAgentOriginBase origin, Agent agent = null)
		{
			bool flag = agent != null;
			if ((flag && agent.IsMainAgent) || origin.Troop.IsPlayerCharacter)
			{
				return 4;
			}
			bool isHero = origin.Troop.IsHero;
			if (flag)
			{
				if (!isHero)
				{
					return 2;
				}
				return 3;
			}
			else
			{
				if (!isHero)
				{
					return 0;
				}
				return 1;
			}
		}

		// Token: 0x0400090B RID: 2315
		public readonly IAgentOriginBase Origin;

		// Token: 0x0400090C RID: 2316
		public readonly Agent Agent;
	}
}
