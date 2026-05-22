using System;

namespace GAudio
{
	// Token: 0x02000416 RID: 1046
	public class GATNotchFilter : AGATBiQuad
	{
		// Token: 0x06002A73 RID: 10867 RVA: 0x000FFD88 File Offset: 0x000FDF88
		protected override void CalcBiquad()
		{
			double num = 1.0 / (1.0 + this._K / this._Q + this._KSq);
			this._a0 = (1.0 + this._KSq) * num;
			this._a1 = 2.0 * (this._KSq - 1.0) * num;
			this._a2 = this._a0;
			this._b1 = this._a1;
			this._b2 = (1.0 - this._K / this._Q + this._KSq) * num;
		}

		// Token: 0x06002A74 RID: 10868 RVA: 0x000FFE36 File Offset: 0x000FE036
		static GATNotchFilter()
		{
			AGATMonoFilter.RegisterMonoFilter("Notch", typeof(GATNotchFilter));
		}
	}
}
