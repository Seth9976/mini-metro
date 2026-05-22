using System;
using UnityEngine;

namespace GAudio
{
	// Token: 0x02000420 RID: 1056
	public class GATLFO : AGATMonoFilter, IGATLFO
	{
		// Token: 0x17000A63 RID: 2659
		// (get) Token: 0x06002ABE RID: 10942 RVA: 0x00100769 File Offset: 0x000FE969
		public override Type ControlInterfaceType
		{
			get
			{
				return typeof(IGATLFO);
			}
		}

		// Token: 0x17000A64 RID: 2660
		// (get) Token: 0x06002ABF RID: 10943 RVA: 0x00100775 File Offset: 0x000FE975
		// (set) Token: 0x06002AC0 RID: 10944 RVA: 0x0010077D File Offset: 0x000FE97D
		public float Frequency
		{
			get
			{
				return this._frequency;
			}
			set
			{
				this._phaseIncrement = 6.2831855f * value / (float)GATInfo.OutputSampleRate;
				this._frequency = value;
			}
		}

		// Token: 0x17000A65 RID: 2661
		// (get) Token: 0x06002AC1 RID: 10945 RVA: 0x0010079A File Offset: 0x000FE99A
		// (set) Token: 0x06002AC2 RID: 10946 RVA: 0x001007A2 File Offset: 0x000FE9A2
		public float Strength
		{
			get
			{
				return this._strength;
			}
			set
			{
				this._strength = value;
			}
		}

		// Token: 0x17000A66 RID: 2662
		// (get) Token: 0x06002AC3 RID: 10947 RVA: 0x000FE5DB File Offset: 0x000FC7DB
		public override int NbOfFilterableChannels
		{
			get
			{
				return 999;
			}
		}

		// Token: 0x06002AC4 RID: 10948 RVA: 0x001007AB File Offset: 0x000FE9AB
		public void SetInitParams(float frequency, float strength)
		{
			this._strength = strength;
			this.Frequency = frequency;
		}

		// Token: 0x06002AC5 RID: 10949 RVA: 0x001007BB File Offset: 0x000FE9BB
		protected virtual void OnEnable()
		{
			this.SetInitParams(this._frequency, this._strength);
		}

		// Token: 0x06002AC6 RID: 10950 RVA: 0x001007D0 File Offset: 0x000FE9D0
		public override void ProcessChunk(float[] data, int sourceIndex, int length, int stride)
		{
			length += sourceIndex;
			for (int i = sourceIndex; i < length; i += stride)
			{
				float num = Mathf.Sin(this._phase);
				num = (num + 1f) / 2f;
				num = num * this._strength + (1f - this._strength);
				this._phase += this._phaseIncrement;
				if (this._phase > 6.2831855f)
				{
					this._phase -= 6.2831855f;
				}
				data[i] *= num;
			}
		}

		// Token: 0x06002AC7 RID: 10951 RVA: 0x00100860 File Offset: 0x000FEA60
		public override bool ProcessChunk(float[] data, int sourceIndex, int length, bool emptyData)
		{
			if (emptyData)
			{
				return false;
			}
			length += sourceIndex;
			for (int i = sourceIndex; i < length; i++)
			{
				float num = Mathf.Sin(this._phase);
				num = (num + 1f) / 2f;
				num = num * this._strength + (1f - this._strength);
				this._phase += this._phaseIncrement;
				if (this._phase > 6.2831855f)
				{
					this._phase -= 6.2831855f;
				}
				data[i] *= num;
			}
			return true;
		}

		// Token: 0x06002AC8 RID: 10952 RVA: 0x001008F3 File Offset: 0x000FEAF3
		public override void ResetFilter()
		{
			this._phase = 0f;
		}

		// Token: 0x06002AC9 RID: 10953 RVA: 0x00100900 File Offset: 0x000FEB00
		public override AGATMonoFilter GetMultiChannelWrapper<T>(int nbOfChannels)
		{
			throw new GATException("Not implemented yet");
		}

		// Token: 0x06002ACA RID: 10954 RVA: 0x0010090C File Offset: 0x000FEB0C
		static GATLFO()
		{
			AGATMonoFilter.RegisterMonoFilter("LFO", typeof(GATLFO));
		}

		// Token: 0x04001D0F RID: 7439
		[SerializeField]
		private float _frequency = 4f;

		// Token: 0x04001D10 RID: 7440
		private float _phase;

		// Token: 0x04001D11 RID: 7441
		[SerializeField]
		private float _strength = 0.5f;

		// Token: 0x04001D12 RID: 7442
		private float _phaseIncrement;
	}
}
