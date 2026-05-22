using System;

namespace GAudio
{
	// Token: 0x02000463 RID: 1123
	public class GATDynamicChannelGain : GATChannelGain
	{
		// Token: 0x17000AEC RID: 2796
		// (get) Token: 0x06002CDD RID: 11485 RVA: 0x0010764F File Offset: 0x0010584F
		// (set) Token: 0x06002CDE RID: 11486 RVA: 0x00107657 File Offset: 0x00105857
		public bool ShouldInterpolate { get; set; }

		// Token: 0x17000AED RID: 2797
		// (get) Token: 0x06002CDF RID: 11487 RVA: 0x00107660 File Offset: 0x00105860
		// (set) Token: 0x06002CE0 RID: 11488 RVA: 0x00107668 File Offset: 0x00105868
		public float InterpolationDelta { get; private set; }

		// Token: 0x17000AEE RID: 2798
		// (get) Token: 0x06002CE1 RID: 11489 RVA: 0x00107631 File Offset: 0x00105831
		// (set) Token: 0x06002CE2 RID: 11490 RVA: 0x00107671 File Offset: 0x00105871
		public override float Gain
		{
			get
			{
				return this._gain;
			}
			protected set
			{
				this._prevGain = this._gain;
				this._gain = value;
			}
		}

		// Token: 0x17000AEF RID: 2799
		// (get) Token: 0x06002CE3 RID: 11491 RVA: 0x00107686 File Offset: 0x00105886
		public float PrevGain
		{
			get
			{
				return this._prevGain;
			}
		}

		// Token: 0x17000AF0 RID: 2800
		// (set) Token: 0x06002CE4 RID: 11492 RVA: 0x0010768E File Offset: 0x0010588E
		public float NextGain
		{
			set
			{
				this._nextGain = value;
				this._needsUpdate = true;
			}
		}

		// Token: 0x06002CE5 RID: 11493 RVA: 0x0010769E File Offset: 0x0010589E
		public GATDynamicChannelGain(int ichannelnumber, float igain)
			: base(ichannelnumber, igain)
		{
		}

		// Token: 0x06002CE6 RID: 11494 RVA: 0x001076A8 File Offset: 0x001058A8
		public void PlayerWillMix()
		{
			if (!this._needsUpdate)
			{
				return;
			}
			this.Gain = this._nextGain;
			float num = this._gain - this._prevGain;
			if (num > GATInfo.MaxGainDelta || num < -GATInfo.MaxGainDelta)
			{
				this.InterpolationDelta = num / (float)GATInfo.AudioBufferSizePerChannel;
				this.ShouldInterpolate = true;
			}
			else
			{
				this.ShouldInterpolate = false;
			}
			this._needsUpdate = false;
		}

		// Token: 0x06002CE7 RID: 11495 RVA: 0x0010770E File Offset: 0x0010590E
		public void PlayerDidMix()
		{
			this.ShouldInterpolate = false;
		}

		// Token: 0x04001E36 RID: 7734
		private bool _needsUpdate;

		// Token: 0x04001E37 RID: 7735
		private float _prevGain;

		// Token: 0x04001E38 RID: 7736
		private float _nextGain;
	}
}
