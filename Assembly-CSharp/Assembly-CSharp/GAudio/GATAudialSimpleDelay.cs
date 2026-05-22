using System;
using UnityEngine;

namespace GAudio
{
	// Token: 0x0200040B RID: 1035
	public class GATAudialSimpleDelay : AGATMonoFilter, IGATAudialSimpleDelay
	{
		// Token: 0x17000A2D RID: 2605
		// (get) Token: 0x06002A11 RID: 10769 RVA: 0x000FE929 File Offset: 0x000FCB29
		public override Type ControlInterfaceType
		{
			get
			{
				return typeof(IGATAudialSimpleDelay);
			}
		}

		// Token: 0x06002A12 RID: 10770 RVA: 0x000FE935 File Offset: 0x000FCB35
		private void OnEnable()
		{
			this.sampleFrequency = (float)GATInfo.OutputSampleRate;
			this.ChangeDelay();
		}

		// Token: 0x17000A2E RID: 2606
		// (get) Token: 0x06002A13 RID: 10771 RVA: 0x000FE949 File Offset: 0x000FCB49
		// (set) Token: 0x06002A14 RID: 10772 RVA: 0x000FE951 File Offset: 0x000FCB51
		public float DelayMS
		{
			get
			{
				return this._delayLengthMS;
			}
			set
			{
				if (this._delayLengthMS == value)
				{
					return;
				}
				this._delayLengthMS = Mathf.Clamp(value, 10f, 3000f);
				this.ChangeDelay();
			}
		}

		// Token: 0x17000A2F RID: 2607
		// (get) Token: 0x06002A15 RID: 10773 RVA: 0x000FE979 File Offset: 0x000FCB79
		// (set) Token: 0x06002A16 RID: 10774 RVA: 0x000FE981 File Offset: 0x000FCB81
		public float DryWet
		{
			get
			{
				return this._dryWet;
			}
			set
			{
				if (this._dryWet == value)
				{
					return;
				}
				this._dryWet = Mathf.Clamp(value, 0f, 1f);
			}
		}

		// Token: 0x17000A30 RID: 2608
		// (get) Token: 0x06002A17 RID: 10775 RVA: 0x000FE9A3 File Offset: 0x000FCBA3
		// (set) Token: 0x06002A18 RID: 10776 RVA: 0x000FE9AB File Offset: 0x000FCBAB
		public float Decay
		{
			get
			{
				return this._decayLength;
			}
			set
			{
				if (this._decayLength == value)
				{
					return;
				}
				this._decayLength = Mathf.Clamp(value, 0.1f, 1f);
				this.ChangeDuration();
			}
		}

		// Token: 0x06002A19 RID: 10777 RVA: 0x000FE9D3 File Offset: 0x000FCBD3
		private void ChangeDuration()
		{
			if (this.Decay == 1f)
			{
				this.totalDelayDuration = float.PositiveInfinity;
				return;
			}
			this.totalDelayDuration = Mathf.Log(0.001f, this.Decay) * this.DelayMS / 1000f;
		}

		// Token: 0x06002A1A RID: 10778 RVA: 0x000FEA11 File Offset: 0x000FCC11
		private void ChangeDelay()
		{
			this.delaySamples = (int)Mathf.Round(this.DelayMS * this.sampleFrequency / 1000f);
			this.delayBuffer = new float[this.delaySamples];
			this.ChangeDuration();
		}

		// Token: 0x17000A31 RID: 2609
		// (get) Token: 0x06002A1B RID: 10779 RVA: 0x0000F230 File Offset: 0x0000D430
		public override int NbOfFilterableChannels
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06002A1C RID: 10780 RVA: 0x000FEA4C File Offset: 0x000FCC4C
		public override bool ProcessChunk(float[] data, int fromIndex, int length, bool emptyData)
		{
			if (emptyData)
			{
				double dspTime = AudioSettings.dspTime;
				if (this._processingEmptyData)
				{
					if (dspTime > this._emptyTargetTime)
					{
						return false;
					}
				}
				else
				{
					this._processingEmptyData = true;
					this._emptyTargetTime = dspTime + (double)this.totalDelayDuration;
				}
			}
			else
			{
				this._processingEmptyData = false;
			}
			length += fromIndex;
			for (int i = fromIndex; i < length; i++)
			{
				this.index %= this.delaySamples;
				float num = this.delayBuffer[this.index];
				this.delayBuffer[this.index] = 0f;
				float num2 = data[i];
				float num3 = num;
				this.output = num2 * (1f - this.DryWet) + num3 * this.DryWet;
				data[i] = this.output;
				this.delayBuffer[this.index] += num3 * this.Decay;
				this.delayBuffer[this.index] += num2;
				this.index++;
			}
			return true;
		}

		// Token: 0x06002A1D RID: 10781 RVA: 0x000FEB4C File Offset: 0x000FCD4C
		public override void ProcessChunk(float[] data, int fromIndex, int length, int stride)
		{
			length += fromIndex;
			for (int i = fromIndex; i < length; i++)
			{
				this.index %= this.delaySamples;
				float num = this.delayBuffer[this.index];
				this.delayBuffer[this.index] = 0f;
				float num2 = data[i];
				float num3 = num;
				this.output = num2 * (1f - this.DryWet) + num3 * this.DryWet;
				data[i] = this.output;
				this.delayBuffer[this.index] += num3 * this.Decay;
				this.delayBuffer[this.index] += num2;
				this.index++;
			}
		}

		// Token: 0x06002A1E RID: 10782 RVA: 0x000FEC0F File Offset: 0x000FCE0F
		public override void ResetFilter()
		{
			Array.Clear(this.delayBuffer, 0, this.delayBuffer.Length);
			this.index = 0;
			this._processingEmptyData = true;
			this._emptyTargetTime = 0.0;
		}

		// Token: 0x06002A1F RID: 10783 RVA: 0x000FEC42 File Offset: 0x000FCE42
		public override AGATMonoFilter GetMultiChannelWrapper<T>(int nbOfChannels)
		{
			throw new GATException("Audial Simple Delay( G-Audio version ) does not support multichannel audio - please use the standard Audial Delay instead.");
		}

		// Token: 0x06002A20 RID: 10784 RVA: 0x000FEC4E File Offset: 0x000FCE4E
		static GATAudialSimpleDelay()
		{
			AGATMonoFilter.RegisterMonoFilter("Audial > Simple Delay", typeof(GATAudialSimpleDelay));
		}

		// Token: 0x04001CDC RID: 7388
		private float sampleFrequency;

		// Token: 0x04001CDD RID: 7389
		private float[] delayBuffer;

		// Token: 0x04001CDE RID: 7390
		private int index;

		// Token: 0x04001CDF RID: 7391
		[Range(10f, 3000f)]
		[SerializeField]
		private float _delayLengthMS = 120f;

		// Token: 0x04001CE0 RID: 7392
		[Range(0f, 1f)]
		[SerializeField]
		private float _dryWet = 0.5f;

		// Token: 0x04001CE1 RID: 7393
		[Range(0.1f, 1f)]
		[SerializeField]
		private float _decayLength = 0.25f;

		// Token: 0x04001CE2 RID: 7394
		private int delaySamples;

		// Token: 0x04001CE3 RID: 7395
		private float output;

		// Token: 0x04001CE4 RID: 7396
		private bool _processingEmptyData = true;

		// Token: 0x04001CE5 RID: 7397
		private double _emptyTargetTime;

		// Token: 0x04001CE6 RID: 7398
		private float totalDelayDuration;
	}
}
