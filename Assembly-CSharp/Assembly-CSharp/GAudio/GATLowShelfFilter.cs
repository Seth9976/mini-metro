using System;

namespace GAudio
{
	// Token: 0x02000414 RID: 1044
	public class GATLowShelfFilter : AGATBiQuadPeak
	{
		// Token: 0x06002A5E RID: 10846 RVA: 0x000FF8BC File Offset: 0x000FDABC
		protected override void CalcBiquad()
		{
			double num;
			if (this._peakGain >= 0f)
			{
				num = 1.0 / (1.0 + 1.414213562373095 * this._K + this._KSq);
				this._a0 = (1.0 + this._sqrt2V * this._K + this._V * this._K * this._K) * num;
				this._a1 = 2.0 * (this._V * this._K * this._K - 1.0) * num;
				this._a2 = (1.0 - this._sqrt2V * this._K + this._V * this._KSq) * num;
				this._b1 = 2.0 * (this._KSq - 1.0) * num;
				this._b2 = (1.0 - 1.414213562373095 * this._K + this._KSq) * num;
				return;
			}
			num = 1.0 / (1.0 + this._sqrt2V * this._K + this._V * this._KSq);
			this._a0 = (1.0 + 1.414213562373095 * this._K + this._KSq) * num;
			this._a1 = 2.0 * (this._K * this._K - 1.0) * num;
			this._a2 = (1.0 - 1.414213562373095 * this._K + this._KSq) * num;
			this._b1 = 2.0 * (this._V * this._K * this._K - 1.0) * num;
			this._b2 = (1.0 - this._sqrt2V * this._K + this._V * this._KSq) * num;
		}

		// Token: 0x06002A5F RID: 10847 RVA: 0x000FFAEA File Offset: 0x000FDCEA
		static GATLowShelfFilter()
		{
			AGATMonoFilter.RegisterMonoFilter("Low Shelf", typeof(GATLowShelfFilter));
		}
	}
}
