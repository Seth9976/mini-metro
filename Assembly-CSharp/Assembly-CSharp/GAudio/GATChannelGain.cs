using System;

namespace GAudio
{
	// Token: 0x02000462 RID: 1122
	public class GATChannelGain
	{
		// Token: 0x17000AEA RID: 2794
		// (get) Token: 0x06002CD8 RID: 11480 RVA: 0x00107620 File Offset: 0x00105820
		// (set) Token: 0x06002CD9 RID: 11481 RVA: 0x00107628 File Offset: 0x00105828
		public int ChannelNumber { get; protected set; }

		// Token: 0x17000AEB RID: 2795
		// (get) Token: 0x06002CDA RID: 11482 RVA: 0x00107631 File Offset: 0x00105831
		// (set) Token: 0x06002CDB RID: 11483 RVA: 0x00031F6C File Offset: 0x0003016C
		public virtual float Gain
		{
			get
			{
				return this._gain;
			}
			protected set
			{
				this._gain = value;
			}
		}

		// Token: 0x06002CDC RID: 11484 RVA: 0x00107639 File Offset: 0x00105839
		public GATChannelGain(int ichannelnumber, float igain)
		{
			this.ChannelNumber = ichannelnumber;
			this.Gain = igain;
		}

		// Token: 0x04001E33 RID: 7731
		protected float _gain;
	}
}
