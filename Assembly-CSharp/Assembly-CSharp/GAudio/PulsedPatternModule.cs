using System;
using System.Collections.Generic;
using UnityEngine;

namespace GAudio
{
	// Token: 0x02000468 RID: 1128
	[ExecuteInEditMode]
	public class PulsedPatternModule : AGATPulsedPattern
	{
		// Token: 0x17000AF7 RID: 2807
		// (get) Token: 0x06002D0C RID: 11532 RVA: 0x00108116 File Offset: 0x00106316
		// (set) Token: 0x06002D0D RID: 11533 RVA: 0x00108120 File Offset: 0x00106320
		public EnvelopeModule Envelope
		{
			get
			{
				return this._envelopeModule;
			}
			set
			{
				if (this._envelopeModule == value)
				{
					return;
				}
				for (int i = 0; i < this._samples.Count; i++)
				{
					this._samples[i].ProcessedSample = null;
				}
				this._envelopeModule = value;
			}
		}

		// Token: 0x17000AF8 RID: 2808
		// (get) Token: 0x06002D0E RID: 11534 RVA: 0x0010816C File Offset: 0x0010636C
		public PatternSample[] Samples
		{
			get
			{
				PatternSample[] array = new PatternSample[this._samples.Count];
				this._samples.CopyTo(array, 0);
				return array;
			}
		}

		// Token: 0x06002D0F RID: 11535 RVA: 0x00108198 File Offset: 0x00106398
		public void AddSample(string sampleName)
		{
			this._samples.Add(new PatternSample(sampleName, 1f, 0));
			this._sampleCount++;
			if (this._sampleCount == 1)
			{
				base.SubscribeToPulseIfNeeded();
			}
		}

		// Token: 0x06002D10 RID: 11536 RVA: 0x001081D0 File Offset: 0x001063D0
		public void InsertSample(PatternSample newSample, int index)
		{
			if (index > this._samples.Count)
			{
				index = this._samples.Count;
			}
			this._samples.Insert(index, newSample);
			this._sampleCount++;
			if (this._sampleCount == 1)
			{
				base.SubscribeToPulseIfNeeded();
			}
		}

		// Token: 0x06002D11 RID: 11537 RVA: 0x00108222 File Offset: 0x00106422
		public void RemoveSampleAt(int index)
		{
			this._samples[index].ProcessedSample = null;
			this._samples.RemoveAt(index);
			this._sampleCount--;
			if (this._sampleCount == 0)
			{
				base.UnsubscribeToPulse();
			}
		}

		// Token: 0x06002D12 RID: 11538 RVA: 0x00108260 File Offset: 0x00106460
		public override void PlaySample(int index, double dspTime)
		{
			if (!this._sampleBank.IsLoaded)
			{
				return;
			}
			PatternSample patternSample = this._samples[index];
			if (this.onPatternWillPlay != null)
			{
				this.onPatternWillPlay(patternSample, index, dspTime);
			}
			if (this._envelopeModule != null)
			{
				if (patternSample.ProcessedSample == null)
				{
					patternSample.ProcessedSample = this._sampleBank.GetProcessedSample(patternSample.SampleName, this._envelopeModule.Envelope, (double)patternSample.Pitch);
				}
				patternSample.ProcessedSample.PlayScheduled(this._player, dspTime, this._trackNb, patternSample.Gain, null);
				return;
			}
			GATData audioData = this._sampleBank.GetAudioData(patternSample.SampleName);
			this._player.PlayDataScheduled(audioData, dspTime, this._trackNb, patternSample.Gain, null);
		}

		// Token: 0x06002D13 RID: 11539 RVA: 0x0010832B File Offset: 0x0010652B
		protected override int UpdatedSampleCount()
		{
			return this._samples.Count;
		}

		// Token: 0x06002D14 RID: 11540 RVA: 0x00108338 File Offset: 0x00106538
		protected void OnDestroy()
		{
			for (int i = 0; i < this._samples.Count; i++)
			{
				this._samples[i].ProcessedSample = null;
			}
		}

		// Token: 0x06002D15 RID: 11541 RVA: 0x0010836D File Offset: 0x0010656D
		protected override bool CanSubscribeToPulse()
		{
			return base.CanSubscribeToPulse() && this._samples.Count != 0;
		}

		// Token: 0x04001E46 RID: 7750
		[SerializeField]
		protected EnvelopeModule _envelopeModule;

		// Token: 0x04001E47 RID: 7751
		[SerializeField]
		protected List<PatternSample> _samples = new List<PatternSample>();
	}
}
