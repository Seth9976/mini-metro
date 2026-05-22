using System;

namespace GAudio
{
	// Token: 0x02000417 RID: 1047
	public class GATPeakFilter : AGATBiQuadPeak
	{
		// Token: 0x06002A76 RID: 10870 RVA: 0x000FFE4C File Offset: 0x000FE04C
		protected override void CalcBiquad()
		{
			double num;
			if (this._peakGain >= 0f)
			{
				num = 1.0 / (1.0 + 1.0 / this._Q * this._K + this._KSq);
				this._a0 = (1.0 + this._V / this._Q * this._K + this._KSq) * num;
				this._a1 = 2.0 * (this._KSq - 1.0) * num;
				this._a2 = (1.0 - this._V / this._Q * this._K + this._KSq) * num;
				this._b1 = this._a1;
				this._b2 = (1.0 - 1.0 / this._Q * this._K + this._KSq) * num;
				return;
			}
			num = 1.0 / (1.0 + this._V / this._Q * this._K + this._KSq);
			this._a0 = (1.0 + 1.0 / this._Q * this._K + this._KSq) * num;
			this._a1 = 2.0 * (this._KSq - 1.0) * num;
			this._a2 = (1.0 - 1.0 / this._Q * this._K + this._KSq) * num;
			this._b1 = this._a1;
			this._b2 = (1.0 - this._V / this._Q * this._K + this._KSq) * num;
		}

		// Token: 0x06002A77 RID: 10871 RVA: 0x00100040 File Offset: 0x000FE240
		static GATPeakFilter()
		{
			AGATMonoFilter.RegisterMonoFilter("Peak", typeof(GATPeakFilter));
		}
	}
}
