using System;
using System.Diagnostics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.SaveSystem;

namespace NavalDLC.Map
{
	// Token: 0x020000EA RID: 234
	public class Storm
	{
		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x0600110D RID: 4365 RVA: 0x0007C25C File Offset: 0x0007A45C
		public bool IsActive
		{
			get
			{
				return !this.IsInDevelopingState && !this.IsInFinalizingState;
			}
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x0600110E RID: 4366 RVA: 0x0007C271 File Offset: 0x0007A471
		// (set) Token: 0x0600110F RID: 4367 RVA: 0x0007C279 File Offset: 0x0007A479
		public Vec2 CurrentPosition
		{
			get
			{
				return this._currentPosition;
			}
			private set
			{
				this._currentPosition = value;
				if (this.IsPositionOutOfMapBoundary(this._currentPosition))
				{
					this.ForceDeactivate();
				}
				this.SetVisualDirty();
			}
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06001110 RID: 4368 RVA: 0x0007C29C File Offset: 0x0007A49C
		// (set) Token: 0x06001111 RID: 4369 RVA: 0x0007C2A4 File Offset: 0x0007A4A4
		public float Intensity
		{
			get
			{
				return this._intensity;
			}
			set
			{
				this._intensity = MBMath.ClampFloat(value, 0f, 1f);
				if (this._intensity <= 0f)
				{
					this.ForceDeactivate();
				}
			}
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06001112 RID: 4370 RVA: 0x0007C2CF File Offset: 0x0007A4CF
		public bool IsInDevelopingState
		{
			get
			{
				return this._developingStateFinishCampaignTime.IsFuture;
			}
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06001113 RID: 4371 RVA: 0x0007C2DC File Offset: 0x0007A4DC
		public bool IsInFinalizingState
		{
			get
			{
				return this._finalizingStateStartCampaignTime.IsPast;
			}
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06001114 RID: 4372 RVA: 0x0007C2EC File Offset: 0x0007A4EC
		public bool IsReadyToBeFinalized
		{
			get
			{
				return (this._finalizingStateStartCampaignTime + NavalDLCManager.Instance.GameModels.MapStormModel.GetFinalizingStateDurationOfStorm(this)).IsPast;
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06001115 RID: 4373 RVA: 0x0007C321 File Offset: 0x0007A521
		// (set) Token: 0x06001116 RID: 4374 RVA: 0x0007C329 File Offset: 0x0007A529
		public bool IsVisuallyDirty { get; private set; }

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06001117 RID: 4375 RVA: 0x0007C332 File Offset: 0x0007A532
		public float EffectRadius
		{
			get
			{
				return NavalDLCManager.Instance.GameModels.MapStormModel.GetEffectRadiusOfStorm(this);
			}
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06001118 RID: 4376 RVA: 0x0007C349 File Offset: 0x0007A549
		public float EyeRadius
		{
			get
			{
				return NavalDLCManager.Instance.GameModels.MapStormModel.GetEyeRadiusOfStorm(this);
			}
		}

		// Token: 0x06001119 RID: 4377 RVA: 0x0007C360 File Offset: 0x0007A560
		public Storm(Vec2 initialPosition, Storm.StormTypes stormType)
		{
			this.StormType = stormType;
			this.CurrentPosition = initialPosition;
			this.Intensity = 0.5f;
			this._speed = NavalDLCManager.Instance.GameModels.MapStormModel.GetSpeedOfStorm(this);
			this._developingStateFinishCampaignTime = CampaignTime.Now + NavalDLCManager.Instance.GameModels.MapStormModel.GetDevelopingStateDurationOfStorm(this);
			CampaignTime campaignTime;
			CampaignTime campaignTime2;
			NavalDLCManager.Instance.GameModels.MapStormModel.GetStormLifeSpan(out campaignTime, out campaignTime2);
			CampaignTime campaignTime3 = campaignTime + CampaignTime.Days((float)MBRandom.RandomInt(0, (int)campaignTime2.ToDays));
			this._finalizingStateStartCampaignTime = this._developingStateFinishCampaignTime + campaignTime3;
			this.ChangeMoveDirection();
			this.SetVisualDirty();
		}

		// Token: 0x0600111A RID: 4378 RVA: 0x0007C429 File Offset: 0x0007A629
		public void ForceDeactivate()
		{
			this._finalizingStateStartCampaignTime = CampaignTime.Now;
			this.SetVisualDirty();
		}

		// Token: 0x0600111B RID: 4379 RVA: 0x0007C43C File Offset: 0x0007A63C
		public void SetVisualDirty()
		{
			this.IsVisuallyDirty = true;
		}

		// Token: 0x0600111C RID: 4380 RVA: 0x0007C445 File Offset: 0x0007A645
		public void OnVisualUpdated()
		{
			this.IsVisuallyDirty = false;
		}

		// Token: 0x0600111D RID: 4381 RVA: 0x0007C450 File Offset: 0x0007A650
		public bool HasWetWeatherEffectAtPosition(Vec2 pos)
		{
			if (this.CurrentPosition.DistanceSquared(pos) < this.EffectRadius * this.EffectRadius * 1.2f)
			{
				return true;
			}
			int num = Math.Min(this._nextUpdatePreviousDataArrayIndex, 6);
			for (int i = 0; i < num; i++)
			{
				Storm.PreviousData previousData = this._previousPositionsAndRadius[i];
				if (previousData.Position.DistanceSquared(pos) < previousData.EffectRadius * previousData.EffectRadius * 1.2f)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600111E RID: 4382 RVA: 0x0007C4D0 File Offset: 0x0007A6D0
		public void HourlyTick()
		{
			if (this.IsActive && this._nextUpdateTime.IsPast)
			{
				this._previousPositionsAndRadius[this._nextUpdatePreviousDataArrayIndex] = new Storm.PreviousData(this.CurrentPosition, this.EffectRadius);
				this._nextUpdatePreviousDataArrayIndex = (this._nextUpdatePreviousDataArrayIndex + 1) % this._previousPositionsAndRadius.Length;
				this._nextUpdateTime = CampaignTime.HoursFromNow(4f);
			}
		}

		// Token: 0x0600111F RID: 4383 RVA: 0x0007C53C File Offset: 0x0007A73C
		public void Tick(float dt)
		{
			if (this.IsActive && !NavalDLCManager.Instance.StormManager.DebugVisualsStopped)
			{
				this._currentMoveDirection = Vec2.Lerp(this._currentMoveDirection, this._desiredMoveDirection, dt);
				this.CurrentPosition += this._currentMoveDirection * dt * this._speed;
			}
		}

		// Token: 0x06001120 RID: 4384 RVA: 0x0007C5A2 File Offset: 0x0007A7A2
		public void OnAfterLoad()
		{
			this._speed = NavalDLCManager.Instance.GameModels.MapStormModel.GetSpeedOfStorm(this);
			this.SetVisualDirty();
		}

		// Token: 0x06001121 RID: 4385 RVA: 0x0007C5C8 File Offset: 0x0007A7C8
		public void ChangeMoveDirection()
		{
			this._desiredMoveDirection = Campaign.Current.Models.MapWeatherModel.GetWindForPosition(new CampaignVec2(this.CurrentPosition, false));
			float num = MBRandom.RandomFloatNormal * 30f;
			this._desiredMoveDirection.RotateCCW(num * 0.017453292f);
			this._desiredMoveDirection.Normalize();
		}

		// Token: 0x06001122 RID: 4386 RVA: 0x0007C628 File Offset: 0x0007A828
		private bool IsPositionOutOfMapBoundary(Vec2 position)
		{
			Vec2 vec;
			Vec2 vec2;
			float num;
			Campaign.Current.MapSceneWrapper.GetMapBorders(ref vec, ref vec2, ref num);
			return position.X < vec.X || position.X > vec2.X || position.Y < vec.Y || position.Y > vec2.Y;
		}

		// Token: 0x06001123 RID: 4387 RVA: 0x0007C690 File Offset: 0x0007A890
		[Conditional("DEBUG")]
		private void DebugVisualTick()
		{
			if (NavalDLCManager.Instance.StormManager.DebugVisualsEnabled)
			{
				bool isActive = this.IsActive;
				new Vec3(this.CurrentPosition, 5f, -1f);
				Storm.PreviousData[] previousPositionsAndRadius = this._previousPositionsAndRadius;
				for (int i = 0; i < previousPositionsAndRadius.Length; i++)
				{
				}
			}
		}

		// Token: 0x040009B4 RID: 2484
		private const int PreviousPositionsCount = 6;

		// Token: 0x040009B5 RID: 2485
		private const int LastPositionUpdatePeriodInHours = 4;

		// Token: 0x040009B6 RID: 2486
		[SaveableField(10)]
		private Vec2 _currentPosition;

		// Token: 0x040009B7 RID: 2487
		[SaveableField(100)]
		private Storm.PreviousData[] _previousPositionsAndRadius = new Storm.PreviousData[6];

		// Token: 0x040009B8 RID: 2488
		[SaveableField(120)]
		private int _nextUpdatePreviousDataArrayIndex;

		// Token: 0x040009B9 RID: 2489
		[SaveableField(130)]
		private CampaignTime _nextUpdateTime;

		// Token: 0x040009BA RID: 2490
		[SaveableField(20)]
		public readonly Storm.StormTypes StormType;

		// Token: 0x040009BB RID: 2491
		[SaveableField(30)]
		private float _intensity;

		// Token: 0x040009BC RID: 2492
		private float _speed;

		// Token: 0x040009BD RID: 2493
		[SaveableField(50)]
		private CampaignTime _developingStateFinishCampaignTime;

		// Token: 0x040009BE RID: 2494
		[SaveableField(60)]
		private CampaignTime _finalizingStateStartCampaignTime;

		// Token: 0x040009BF RID: 2495
		[SaveableField(80)]
		private Vec2 _desiredMoveDirection;

		// Token: 0x040009C0 RID: 2496
		[SaveableField(90)]
		private Vec2 _currentMoveDirection;

		// Token: 0x0200023F RID: 575
		public enum StormTypes
		{
			// Token: 0x04000F64 RID: 3940
			Storm,
			// Token: 0x04000F65 RID: 3941
			ThunderStorm,
			// Token: 0x04000F66 RID: 3942
			Hurricane
		}

		// Token: 0x02000240 RID: 576
		public struct PreviousData : ISavedStruct
		{
			// Token: 0x170003D1 RID: 977
			// (get) Token: 0x06001990 RID: 6544 RVA: 0x000A85CC File Offset: 0x000A67CC
			public static Storm.PreviousData Invalid
			{
				get
				{
					return new Storm.PreviousData(Vec2.Invalid, -1f);
				}
			}

			// Token: 0x06001991 RID: 6545 RVA: 0x000A85DD File Offset: 0x000A67DD
			public PreviousData(Vec2 position, float effectRadius)
			{
				this.Position = position;
				this.EffectRadius = effectRadius;
			}

			// Token: 0x06001992 RID: 6546 RVA: 0x000A85ED File Offset: 0x000A67ED
			public bool IsDefault()
			{
				return this.Position == Vec2.Zero && this.EffectRadius == 0f;
			}

			// Token: 0x06001993 RID: 6547 RVA: 0x000A8610 File Offset: 0x000A6810
			public override string ToString()
			{
				return this.Position.ToString() + ": " + this.EffectRadius;
			}

			// Token: 0x04000F67 RID: 3943
			[SaveableField(10)]
			public Vec2 Position;

			// Token: 0x04000F68 RID: 3944
			[SaveableField(20)]
			public float EffectRadius;
		}
	}
}
