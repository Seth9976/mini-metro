using System;
using UnityEngine;

namespace GAudio
{
	// Token: 0x0200040E RID: 1038
	[Serializable]
	public abstract class AGATBiQuad : AGATMonoFilter, IGATBiQuadFilter
	{
		// Token: 0x17000A37 RID: 2615
		// (get) Token: 0x06002A32 RID: 10802 RVA: 0x000FF07B File Offset: 0x000FD27B
		public override Type ControlInterfaceType
		{
			get
			{
				return typeof(IGATBiQuadFilter);
			}
		}

		// Token: 0x17000A38 RID: 2616
		// (get) Token: 0x06002A33 RID: 10803 RVA: 0x000FF087 File Offset: 0x000FD287
		// (set) Token: 0x06002A34 RID: 10804 RVA: 0x000FF08F File Offset: 0x000FD28F
		public virtual float Freq
		{
			get
			{
				return this._frequency;
			}
			set
			{
				this._fq = value / (float)GATInfo.OutputSampleRate;
				this._frequency = value;
				this.UpdateK();
				this.CalcBiquad();
			}
		}

		// Token: 0x17000A39 RID: 2617
		// (get) Token: 0x06002A35 RID: 10805 RVA: 0x000FF0B2 File Offset: 0x000FD2B2
		// (set) Token: 0x06002A36 RID: 10806 RVA: 0x000FF0BA File Offset: 0x000FD2BA
		public virtual double Q
		{
			get
			{
				return this._Q;
			}
			set
			{
				this._Q = value;
				this.CalcBiquad();
			}
		}

		// Token: 0x17000A3A RID: 2618
		// (get) Token: 0x06002A37 RID: 10807 RVA: 0x000FF0C9 File Offset: 0x000FD2C9
		// (set) Token: 0x06002A38 RID: 10808 RVA: 0x000FF0D1 File Offset: 0x000FD2D1
		public float Mix
		{
			get
			{
				return this._mix;
			}
			set
			{
				if (this._mix == value)
				{
					return;
				}
				this._mix = value;
			}
		}

		// Token: 0x17000A3B RID: 2619
		// (get) Token: 0x06002A39 RID: 10809 RVA: 0x000FF0E4 File Offset: 0x000FD2E4
		// (set) Token: 0x06002A3A RID: 10810 RVA: 0x000FF0EC File Offset: 0x000FD2EC
		public virtual float PeakGain { get; set; }

		// Token: 0x17000A3C RID: 2620
		// (get) Token: 0x06002A3B RID: 10811 RVA: 0x0000F230 File Offset: 0x0000D430
		public override int NbOfFilterableChannels
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06002A3C RID: 10812 RVA: 0x000FF0F5 File Offset: 0x000FD2F5
		public virtual void SetParams(float frequency, double q, float peakGain)
		{
			this._fq = frequency / (float)GATInfo.OutputSampleRate;
			this._frequency = frequency;
			this._Q = q;
			this._peakGain = peakGain;
			this.UpdateK();
			this.CalcBiquad();
		}

		// Token: 0x06002A3D RID: 10813 RVA: 0x000FF128 File Offset: 0x000FD328
		public override void ProcessChunk(float[] data, int fromIndex, int length, int stride)
		{
			if (this._mix <= 0f)
			{
				return;
			}
			length += fromIndex;
			if (this._mix < 1f)
			{
				for (int i = fromIndex; i < length; i += stride)
				{
					float num = data[i];
					double num2 = (double)num * this._a0 + this._z1;
					this._z1 = (double)num * this._a1 + this._z2 - this._b1 * num2;
					this._z2 = (double)num * this._a2 - this._b2 * num2;
					data[i] = (float)num2 * this._mix + data[i] * (1f - this._mix);
				}
				return;
			}
			for (int i = fromIndex; i < length; i += stride)
			{
				float num = data[i];
				double num2 = (double)num * this._a0 + this._z1;
				this._z1 = (double)num * this._a1 + this._z2 - this._b1 * num2;
				this._z2 = (double)num * this._a2 - this._b2 * num2;
				data[i] = (float)num2;
			}
		}

		// Token: 0x06002A3E RID: 10814 RVA: 0x000FF22C File Offset: 0x000FD42C
		public override bool ProcessChunk(float[] data, int fromIndex, int length, bool emptyData)
		{
			if (emptyData)
			{
				if (!this._inZeroState)
				{
					this.ResetFilter();
					this._inZeroState = true;
				}
				return false;
			}
			if (this._mix <= 0f)
			{
				return true;
			}
			length += fromIndex;
			if (this._mix < 1f)
			{
				for (int i = fromIndex; i < length; i++)
				{
					float num = data[i];
					double num2 = (double)num * this._a0 + this._z1;
					this._z1 = (double)num * this._a1 + this._z2 - this._b1 * num2;
					this._z2 = (double)num * this._a2 - this._b2 * num2;
					data[i] = (float)num2 * this._mix + data[i] * (1f - this._mix);
				}
			}
			else
			{
				for (int i = fromIndex; i < length; i++)
				{
					float num = data[i];
					double num2 = (double)num * this._a0 + this._z1;
					this._z1 = (double)num * this._a1 + this._z2 - this._b1 * num2;
					this._z2 = (double)num * this._a2 - this._b2 * num2;
					data[i] = (float)num2;
				}
			}
			if (this._inZeroState)
			{
				this._inZeroState = false;
			}
			return true;
		}

		// Token: 0x06002A3F RID: 10815 RVA: 0x000FF35C File Offset: 0x000FD55C
		public override void ResetFilter()
		{
			this._a0 = 0.0;
			this._a1 = 0.0;
			this._a2 = 0.0;
			this._b1 = 0.0;
			this._b2 = 0.0;
			this._z1 = 0.0;
			this._z2 = 0.0;
			this.CalcBiquad();
			this._inZeroState = true;
		}

		// Token: 0x06002A40 RID: 10816 RVA: 0x000FF3DF File Offset: 0x000FD5DF
		protected virtual void OnEnable()
		{
			this.SetParams(this._frequency, this._Q, this._peakGain);
		}

		// Token: 0x06002A41 RID: 10817 RVA: 0x000FF3F9 File Offset: 0x000FD5F9
		protected void UpdateK()
		{
			this._K = (double)Mathf.Tan(3.1415927f * this._fq);
			this._KSq = this._K * this._K;
		}

		// Token: 0x06002A42 RID: 10818
		protected abstract void CalcBiquad();

		// Token: 0x06002A43 RID: 10819 RVA: 0x000FF426 File Offset: 0x000FD626
		public override AGATMonoFilter GetMultiChannelWrapper<T>(int nbOfChannels)
		{
			GATMultiChannelBiquad gatmultiChannelBiquad = ScriptableObject.CreateInstance<GATMultiChannelBiquad>();
			gatmultiChannelBiquad.InitMultiChannelBiquad<T>(nbOfChannels, this as T);
			return gatmultiChannelBiquad;
		}

		// Token: 0x04001CEA RID: 7402
		[SerializeField]
		protected float _fq;

		// Token: 0x04001CEB RID: 7403
		[SerializeField]
		protected float _frequency = 440f;

		// Token: 0x04001CEC RID: 7404
		[SerializeField]
		protected float _peakGain = 5f;

		// Token: 0x04001CED RID: 7405
		protected double _a0;

		// Token: 0x04001CEE RID: 7406
		protected double _a1;

		// Token: 0x04001CEF RID: 7407
		protected double _a2;

		// Token: 0x04001CF0 RID: 7408
		protected double _b1;

		// Token: 0x04001CF1 RID: 7409
		protected double _b2;

		// Token: 0x04001CF2 RID: 7410
		[SerializeField]
		protected double _Q = 0.76;

		// Token: 0x04001CF3 RID: 7411
		protected double _z1;

		// Token: 0x04001CF4 RID: 7412
		protected double _z2;

		// Token: 0x04001CF5 RID: 7413
		protected double _K;

		// Token: 0x04001CF6 RID: 7414
		protected double _KSq;

		// Token: 0x04001CF7 RID: 7415
		protected bool _inZeroState = true;

		// Token: 0x04001CF8 RID: 7416
		[SerializeField]
		protected float _mix = 1f;
	}
}
