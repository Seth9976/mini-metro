using System;

namespace GAudio
{
	// Token: 0x02000411 RID: 1041
	public class GATHighPassFilter : AGATBiQuad
	{
		// Token: 0x06002A54 RID: 10836 RVA: 0x000FF534 File Offset: 0x000FD734
		protected override void CalcBiquad()
		{
			double num = 1.0 / (1.0 + this._K / this._Q + this._KSq);
			this._a0 = this._K / this._Q * num;
			this._a1 = 0.0;
			this._a2 = -this._a0;
			this._b1 = 2.0 * (this._KSq - 1.0) * num;
			this._b2 = (1.0 - this._K / this._Q + this._KSq) * num;
		}

		// Token: 0x06002A55 RID: 10837 RVA: 0x000FF5E3 File Offset: 0x000FD7E3
		static GATHighPassFilter()
		{
			AGATMonoFilter.RegisterMonoFilter("High Pass", typeof(GATHighPassFilter));
		}
	}
}
