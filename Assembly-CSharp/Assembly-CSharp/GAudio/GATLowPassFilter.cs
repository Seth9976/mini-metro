using System;

namespace GAudio
{
	// Token: 0x02000413 RID: 1043
	public class GATLowPassFilter : AGATBiQuad
	{
		// Token: 0x06002A5A RID: 10842 RVA: 0x000FF7F0 File Offset: 0x000FD9F0
		protected override void CalcBiquad()
		{
			double num = 1.0 / (1.0 + this._K / this._Q + this._KSq);
			this._a0 = this._KSq * num;
			this._a1 = 2.0 * this._a0;
			this._a2 = this._a0;
			this._b1 = 2.0 * (this._KSq - 1.0) * num;
			this._b2 = (1.0 - this._K / this._Q + this._KSq) * num;
		}

		// Token: 0x06002A5B RID: 10843 RVA: 0x000FF89E File Offset: 0x000FDA9E
		protected override void OnEnable()
		{
			base.OnEnable();
		}

		// Token: 0x06002A5C RID: 10844 RVA: 0x000FF8A6 File Offset: 0x000FDAA6
		static GATLowPassFilter()
		{
			AGATMonoFilter.RegisterMonoFilter("Low Pass", typeof(GATLowPassFilter));
		}
	}
}
