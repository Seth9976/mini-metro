using System;
using UnityEngine;

namespace GAudio
{
	// Token: 0x0200046F RID: 1135
	[Serializable]
	public class PatternSample
	{
		// Token: 0x17000B0C RID: 2828
		// (get) Token: 0x06002D57 RID: 11607 RVA: 0x00108B99 File Offset: 0x00106D99
		// (set) Token: 0x06002D58 RID: 11608 RVA: 0x00108BA1 File Offset: 0x00106DA1
		public string SampleName
		{
			get
			{
				return this._sampleName;
			}
			set
			{
				if (this._sampleName == value)
				{
					return;
				}
				this._sampleName = value;
				this.ProcessedSample = null;
			}
		}

		// Token: 0x17000B0D RID: 2829
		// (get) Token: 0x06002D59 RID: 11609 RVA: 0x00108BC0 File Offset: 0x00106DC0
		// (set) Token: 0x06002D5A RID: 11610 RVA: 0x00108BC8 File Offset: 0x00106DC8
		public float Pitch
		{
			get
			{
				return this._pitch;
			}
			set
			{
				if (this._pitch == value)
				{
					return;
				}
				this._pitch = value;
				this.ProcessedSample = null;
			}
		}

		// Token: 0x17000B0E RID: 2830
		// (get) Token: 0x06002D5B RID: 11611 RVA: 0x00108BE2 File Offset: 0x00106DE2
		// (set) Token: 0x06002D5C RID: 11612 RVA: 0x00108BEA File Offset: 0x00106DEA
		public float SemiTones
		{
			get
			{
				return this._semiTones;
			}
			set
			{
				if (this._semiTones == value)
				{
					return;
				}
				this._semiTones = value;
				this.Pitch = GATMaths.GetRatioForInterval(value);
				this.ProcessedSample = null;
			}
		}

		// Token: 0x17000B0F RID: 2831
		// (get) Token: 0x06002D5D RID: 11613 RVA: 0x00108C10 File Offset: 0x00106E10
		// (set) Token: 0x06002D5E RID: 11614 RVA: 0x00108C18 File Offset: 0x00106E18
		public float Gain
		{
			get
			{
				return this._gain;
			}
			set
			{
				if (this._gain == value)
				{
					return;
				}
				this._gain = value;
			}
		}

		// Token: 0x17000B10 RID: 2832
		// (get) Token: 0x06002D5F RID: 11615 RVA: 0x00108C2B File Offset: 0x00106E2B
		// (set) Token: 0x06002D60 RID: 11616 RVA: 0x00108C33 File Offset: 0x00106E33
		public IGATProcessedSample ProcessedSample
		{
			get
			{
				return this._processedSample;
			}
			set
			{
				if (this._processedSample != null)
				{
					this._processedSample.Release();
				}
				this._processedSample = value;
				if (value != null)
				{
					value.Retain();
				}
			}
		}

		// Token: 0x06002D61 RID: 11617 RVA: 0x00108C58 File Offset: 0x00106E58
		public PatternSample(string sampleName, float gain = 1f, int semiTones = 0)
		{
			this._sampleName = sampleName;
			this._gain = gain;
			this._semiTones = (float)semiTones;
			this._pitch = GATMaths.GetRatioForInterval((float)semiTones);
		}

		// Token: 0x04001E69 RID: 7785
		[SerializeField]
		private string _sampleName;

		// Token: 0x04001E6A RID: 7786
		[SerializeField]
		private float _pitch;

		// Token: 0x04001E6B RID: 7787
		[SerializeField]
		private float _semiTones;

		// Token: 0x04001E6C RID: 7788
		[SerializeField]
		private float _gain = 1f;

		// Token: 0x04001E6D RID: 7789
		private IGATProcessedSample _processedSample;
	}
}
