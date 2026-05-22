using System;

namespace GAudio
{
	// Token: 0x02000412 RID: 1042
	public class GATHighShelfFilter : AGATBiQuadPeak
	{
		// Token: 0x06002A57 RID: 10839 RVA: 0x000FF5FC File Offset: 0x000FD7FC
		protected override void CalcBiquad()
		{
			double num;
			if (this._peakGain >= 0f)
			{
				num = 1.0 / (1.0 + 1.414213562373095 * this._K + this._KSq);
				this._a0 = (this._V + this._sqrt2V * this._K + this._KSq) * num;
				this._a1 = 2.0 * (this._KSq - this._V) * num;
				this._a2 = (this._V - this._sqrt2V * this._K + this._KSq) * num;
				this._b1 = 2.0 * (this._KSq - 1.0) * num;
				this._b2 = (1.0 - 1.414213562373095 * this._K + this._KSq) * num;
				return;
			}
			num = 1.0 / (this._V + this._sqrt2V * this._K + this._KSq);
			this._a0 = (1.0 + 1.414213562373095 * this._K + this._KSq) * num;
			this._a1 = 2.0 * (this._KSq - 1.0) * num;
			this._a2 = (1.0 - 1.414213562373095 * this._K + this._KSq) * num;
			this._b1 = 2.0 * (this._KSq - this._V) * num;
			this._b2 = (this._V - this._sqrt2V * this._K + this._KSq) * num;
		}

		// Token: 0x06002A58 RID: 10840 RVA: 0x000FF7D2 File Offset: 0x000FD9D2
		static GATHighShelfFilter()
		{
			AGATMonoFilter.RegisterMonoFilter("High Shelf", typeof(GATHighShelfFilter));
		}
	}
}
