using System;
using UnityEngine;

namespace GAudio
{
	// Token: 0x02000410 RID: 1040
	[Serializable]
	public abstract class AGATBiQuadPeak : AGATBiQuad, IGATBiQuadFilterPeak
	{
		// Token: 0x17000A41 RID: 2625
		// (get) Token: 0x06002A4E RID: 10830 RVA: 0x000FF47E File Offset: 0x000FD67E
		public override Type ControlInterfaceType
		{
			get
			{
				return typeof(IGATBiQuadFilterPeak);
			}
		}

		// Token: 0x17000A42 RID: 2626
		// (get) Token: 0x06002A4F RID: 10831 RVA: 0x000FF48A File Offset: 0x000FD68A
		// (set) Token: 0x06002A50 RID: 10832 RVA: 0x000FF492 File Offset: 0x000FD692
		public override float PeakGain
		{
			get
			{
				return this._peakGain;
			}
			set
			{
				this._peakGain = value;
				this.UpdateV();
				this.CalcBiquad();
			}
		}

		// Token: 0x06002A51 RID: 10833 RVA: 0x000FF4A7 File Offset: 0x000FD6A7
		public AGATBiQuadPeak()
		{
		}

		// Token: 0x06002A52 RID: 10834 RVA: 0x000FF4AF File Offset: 0x000FD6AF
		public override void SetParams(float frequency, double q, float peakGain)
		{
			this._fq = frequency / (float)GATInfo.OutputSampleRate;
			this._frequency = frequency;
			this._Q = q;
			this._peakGain = peakGain;
			base.UpdateK();
			this.UpdateV();
			this.CalcBiquad();
		}

		// Token: 0x06002A53 RID: 10835 RVA: 0x000FF4E8 File Offset: 0x000FD6E8
		private void UpdateV()
		{
			this._V = (double)Mathf.Pow(10f, Mathf.Abs(this._peakGain) / 20f);
			this._sqrt2V = (double)Mathf.Sqrt((float)(2.0 * this._V));
		}

		// Token: 0x04001CFA RID: 7418
		protected double _V;

		// Token: 0x04001CFB RID: 7419
		protected double _sqrt2V;
	}
}
