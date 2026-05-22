using System;
using UnityEngine;

namespace GAudio
{
	// Token: 0x0200046C RID: 1132
	[ExecuteInEditMode]
	public abstract class AGATPulsedPattern : AGATPulseClient
	{
		// Token: 0x17000B04 RID: 2820
		// (get) Token: 0x06002D3C RID: 11580 RVA: 0x001088EA File Offset: 0x00106AEA
		// (set) Token: 0x06002D3D RID: 11581 RVA: 0x001088F2 File Offset: 0x00106AF2
		public GATPlayer Player
		{
			get
			{
				return this._player;
			}
			set
			{
				if (this._player == value)
				{
					return;
				}
				this._player = value;
				if (this._player != null)
				{
					base.SubscribeToPulseIfNeeded();
					return;
				}
				base.UnsubscribeToPulse();
			}
		}

		// Token: 0x17000B05 RID: 2821
		// (get) Token: 0x06002D3E RID: 11582 RVA: 0x00108925 File Offset: 0x00106B25
		// (set) Token: 0x06002D3F RID: 11583 RVA: 0x0010892D File Offset: 0x00106B2D
		public GATActiveSampleBank SampleBank
		{
			get
			{
				return this._sampleBank;
			}
			set
			{
				if (this._sampleBank == value)
				{
					return;
				}
				this._sampleBank = value;
				if (this._sampleBank != null)
				{
					base.SubscribeToPulseIfNeeded();
					return;
				}
				base.UnsubscribeToPulse();
			}
		}

		// Token: 0x06002D40 RID: 11584 RVA: 0x00108960 File Offset: 0x00106B60
		protected override bool CanSubscribeToPulse()
		{
			return base.CanSubscribeToPulse() && this._sampleBank && !(this._player == null);
		}

		// Token: 0x17000B06 RID: 2822
		// (get) Token: 0x06002D41 RID: 11585 RVA: 0x00108988 File Offset: 0x00106B88
		// (set) Token: 0x06002D42 RID: 11586 RVA: 0x00108990 File Offset: 0x00106B90
		public int TrackNb
		{
			get
			{
				return this._trackNb;
			}
			set
			{
				if (this._trackNb == value)
				{
					return;
				}
				if (this._player == null || this._player.NbOfTracks <= value)
				{
					return;
				}
				this._trackNb = value;
			}
		}

		// Token: 0x17000B07 RID: 2823
		// (get) Token: 0x06002D43 RID: 11587 RVA: 0x001089C0 File Offset: 0x00106BC0
		// (set) Token: 0x06002D44 RID: 11588 RVA: 0x001089C8 File Offset: 0x00106BC8
		public AGATPulsedPattern.PlayingOrder SamplesOrdering
		{
			get
			{
				return this._playingOrder;
			}
			set
			{
				if (this._playingOrder == value)
				{
					return;
				}
				this._playingOrder = value;
			}
		}

		// Token: 0x17000B08 RID: 2824
		// (get) Token: 0x06002D45 RID: 11589 RVA: 0x001089DB File Offset: 0x00106BDB
		// (set) Token: 0x06002D46 RID: 11590 RVA: 0x001089E3 File Offset: 0x00106BE3
		public bool AddRandomDelay
		{
			get
			{
				return this._randomDelay;
			}
			set
			{
				if (this._randomDelay == value)
				{
					return;
				}
				this._randomDelay = value;
			}
		}

		// Token: 0x17000B09 RID: 2825
		// (get) Token: 0x06002D47 RID: 11591 RVA: 0x001089F6 File Offset: 0x00106BF6
		// (set) Token: 0x06002D48 RID: 11592 RVA: 0x001089FE File Offset: 0x00106BFE
		public float RandomDelayMaxRatio
		{
			get
			{
				return this._randomDelayMaxRatio;
			}
			set
			{
				if (this._randomDelayMaxRatio == value)
				{
					return;
				}
				this._randomDelayMaxRatio = value;
			}
		}

		// Token: 0x17000B0A RID: 2826
		// (get) Token: 0x06002D49 RID: 11593 RVA: 0x00108A11 File Offset: 0x00106C11
		// (set) Token: 0x06002D4A RID: 11594 RVA: 0x00108A19 File Offset: 0x00106C19
		public bool RandomBypass
		{
			get
			{
				return this._randomBypass;
			}
			set
			{
				if (this._randomBypass == value)
				{
					return;
				}
				this._randomBypass = value;
			}
		}

		// Token: 0x17000B0B RID: 2827
		// (get) Token: 0x06002D4B RID: 11595 RVA: 0x00108A2C File Offset: 0x00106C2C
		// (set) Token: 0x06002D4C RID: 11596 RVA: 0x00108A34 File Offset: 0x00106C34
		public float RandomBypassChance
		{
			get
			{
				return this._randomBypassChance;
			}
			set
			{
				if (this._randomBypassChance == value)
				{
					return;
				}
				this._randomBypassChance = value;
			}
		}

		// Token: 0x06002D4D RID: 11597 RVA: 0x00108A48 File Offset: 0x00106C48
		public override void OnPulse(IGATPulseInfo pulseInfo)
		{
			if (!this._subscribedSteps[pulseInfo.StepIndex])
			{
				return;
			}
			if (this._randomBypass && global::UnityEngine.Random.value < this._randomBypassChance)
			{
				return;
			}
			this.UpdateIndex(pulseInfo);
			double num = pulseInfo.PulseDspTime;
			if (this._randomDelay)
			{
				num += (double)global::UnityEngine.Random.Range(0f, this._randomDelayMaxRatio) * pulseInfo.PulseDuration;
			}
			if (this._playingOrder != AGATPulsedPattern.PlayingOrder.Together)
			{
				this.PlaySample(this._sampleIndex, num);
				return;
			}
			for (int i = 0; i < this._sampleCount; i++)
			{
				this.PlaySample(i, num);
			}
		}

		// Token: 0x06002D4E RID: 11598 RVA: 0x00108ADC File Offset: 0x00106CDC
		protected override void Awake()
		{
			base.Awake();
			this._sampleCount = this.UpdatedSampleCount();
			if (this._player == null)
			{
				this._player = GATManager.DefaultPlayer;
			}
		}

		// Token: 0x06002D4F RID: 11599
		public abstract void PlaySample(int index, double dspTime);

		// Token: 0x06002D50 RID: 11600
		protected abstract int UpdatedSampleCount();

		// Token: 0x06002D51 RID: 11601 RVA: 0x00108B0C File Offset: 0x00106D0C
		private void UpdateIndex(IGATPulseInfo pulseInfo)
		{
			switch (this._playingOrder)
			{
			case AGATPulsedPattern.PlayingOrder.MapToPulseIndex:
				this._sampleIndex = pulseInfo.StepIndex % this._sampleCount;
				return;
			case AGATPulsedPattern.PlayingOrder.Sequential:
				this._sampleIndex = (this._sampleIndex + 1) % this._sampleCount;
				return;
			case AGATPulsedPattern.PlayingOrder.Randomized:
				this._sampleIndex = global::UnityEngine.Random.Range(0, this._sampleCount);
				return;
			case AGATPulsedPattern.PlayingOrder.MapToMasterPulseIndex:
				this._sampleIndex = pulseInfo.PulseSender.MasterPulseInfo.StepIndex;
				return;
			default:
				return;
			}
		}

		// Token: 0x04001E58 RID: 7768
		public AGATPulsedPattern.OnPatternWillPlay onPatternWillPlay;

		// Token: 0x04001E59 RID: 7769
		[SerializeField]
		protected GATPlayer _player;

		// Token: 0x04001E5A RID: 7770
		[SerializeField]
		protected GATActiveSampleBank _sampleBank;

		// Token: 0x04001E5B RID: 7771
		[SerializeField]
		protected int _trackNb;

		// Token: 0x04001E5C RID: 7772
		[SerializeField]
		protected AGATPulsedPattern.PlayingOrder _playingOrder;

		// Token: 0x04001E5D RID: 7773
		[SerializeField]
		protected bool _randomDelay;

		// Token: 0x04001E5E RID: 7774
		[SerializeField]
		protected float _randomDelayMaxRatio;

		// Token: 0x04001E5F RID: 7775
		[SerializeField]
		protected bool _randomBypass;

		// Token: 0x04001E60 RID: 7776
		[SerializeField]
		protected float _randomBypassChance;

		// Token: 0x04001E61 RID: 7777
		private int _sampleIndex = -1;

		// Token: 0x04001E62 RID: 7778
		protected int _sampleCount;

		// Token: 0x0200046D RID: 1133
		// (Invoke) Token: 0x06002D54 RID: 11604
		public delegate void OnPatternWillPlay(PatternSample sample, int indexInPattern, double dspTime);

		// Token: 0x0200046E RID: 1134
		public enum PlayingOrder
		{
			// Token: 0x04001E64 RID: 7780
			MapToPulseIndex,
			// Token: 0x04001E65 RID: 7781
			Sequential,
			// Token: 0x04001E66 RID: 7782
			Randomized,
			// Token: 0x04001E67 RID: 7783
			MapToMasterPulseIndex,
			// Token: 0x04001E68 RID: 7784
			Together
		}
	}
}
