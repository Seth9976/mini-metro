using System;
using UnityEngine;

namespace GAudio
{
	// Token: 0x02000419 RID: 1049
	public class GATDelay : AGATMonoFilter, IGATDelay
	{
		// Token: 0x17000A4B RID: 2635
		// (get) Token: 0x06002A7D RID: 10877 RVA: 0x00100056 File Offset: 0x000FE256
		public override Type ControlInterfaceType
		{
			get
			{
				return typeof(IGATDelay);
			}
		}

		// Token: 0x17000A4C RID: 2636
		// (get) Token: 0x06002A7E RID: 10878 RVA: 0x00100062 File Offset: 0x000FE262
		// (set) Token: 0x06002A7F RID: 10879 RVA: 0x0010006A File Offset: 0x000FE26A
		public float Delay
		{
			get
			{
				return this._delay;
			}
			set
			{
				if (value <= 0f)
				{
					this._delay = 0.001f;
				}
				else
				{
					this._delay = value;
				}
				this._delaySamples = (double)this._delay * (double)GATInfo.OutputSampleRate;
			}
		}

		// Token: 0x17000A4D RID: 2637
		// (get) Token: 0x06002A80 RID: 10880 RVA: 0x0010009C File Offset: 0x000FE29C
		// (set) Token: 0x06002A81 RID: 10881 RVA: 0x001000A4 File Offset: 0x000FE2A4
		public float Feedback
		{
			get
			{
				return this._feedback;
			}
			set
			{
				this._feedback = value;
			}
		}

		// Token: 0x06002A82 RID: 10882 RVA: 0x001000AD File Offset: 0x000FE2AD
		protected virtual void OnEnable()
		{
			Debug.Log("Delay OnEnable");
			if (GATDelay.MAX_DELAY_SAMPLES == 0)
			{
				GATDelay.MAX_DELAY_SAMPLES = GATInfo.OutputSampleRate;
			}
			this._buffer = new float[GATDelay.MAX_DELAY_SAMPLES];
			this.Delay = this._delay;
		}

		// Token: 0x17000A4E RID: 2638
		// (get) Token: 0x06002A83 RID: 10883 RVA: 0x000FE5DB File Offset: 0x000FC7DB
		public override int NbOfFilterableChannels
		{
			get
			{
				return 999;
			}
		}

		// Token: 0x06002A84 RID: 10884 RVA: 0x001000E8 File Offset: 0x000FE2E8
		public override bool ProcessChunk(float[] data, int fromIndex, int length, bool emptyData)
		{
			int num = this._counter;
			double delaySamples = this._delaySamples;
			length += fromIndex;
			for (int i = fromIndex; i < length; i++)
			{
				double num2 = (double)num - delaySamples;
				if (num2 < 0.0)
				{
					num2 = (double)GATDelay.MAX_DELAY_SAMPLES + num2;
				}
				int num3 = (int)num2;
				int num4 = num3 - 1;
				int num5 = num3 + 1;
				int num6 = num3 + 2;
				if (num4 < 0)
				{
					num4 = GATDelay.MAX_DELAY_SAMPLES - 1;
				}
				if (num5 >= GATDelay.MAX_DELAY_SAMPLES)
				{
					num5 = 0;
				}
				if (num6 >= GATDelay.MAX_DELAY_SAMPLES)
				{
					num6 = 0;
				}
				float num7 = this._buffer[num4];
				float num8 = this._buffer[num3];
				float num9 = this._buffer[num5];
				float num10 = this._buffer[num6];
				float num11 = (float)num2 - (float)num3;
				float num12 = num8;
				float num13 = 0.5f * (num9 - num7);
				float num14 = num7 - 2.5f * num8 + 2f * num9 - 0.5f * num10;
				float num15 = (((0.5f * (num10 - num7) + 1.5f * (num8 - num9)) * num11 + num14) * num11 + num13) * num11 + num12;
				this._buffer[num] = data[i] + num15 * this._feedback;
				num++;
				if (num >= GATDelay.MAX_DELAY_SAMPLES)
				{
					num = 0;
				}
				data[i] = num15;
			}
			this._counter = num;
			return true;
		}

		// Token: 0x06002A85 RID: 10885 RVA: 0x00004B87 File Offset: 0x00002D87
		public override void ProcessChunk(float[] data, int fromIndex, int length, int stride)
		{
		}

		// Token: 0x06002A86 RID: 10886 RVA: 0x0010022D File Offset: 0x000FE42D
		public override void ResetFilter()
		{
			Array.Clear(this._buffer, 0, this._buffer.Length);
			this._counter = 0;
		}

		// Token: 0x06002A87 RID: 10887 RVA: 0x000FE6B4 File Offset: 0x000FC8B4
		public override AGATMonoFilter GetMultiChannelWrapper<T>(int nbOfChannels)
		{
			throw new GATException("Distortion does not need multi channel wrappers - it can be applied safely to interlaced audio data");
		}

		// Token: 0x06002A88 RID: 10888 RVA: 0x0010024A File Offset: 0x000FE44A
		static GATDelay()
		{
			AGATMonoFilter.RegisterMonoFilter("Delay", typeof(GATDelay));
		}

		// Token: 0x04001CFF RID: 7423
		[SerializeField]
		private float _delay = 1f;

		// Token: 0x04001D00 RID: 7424
		private double _delaySamples;

		// Token: 0x04001D01 RID: 7425
		[SerializeField]
		private float _feedback = 0.5f;

		// Token: 0x04001D02 RID: 7426
		private int _counter;

		// Token: 0x04001D03 RID: 7427
		private float[] _buffer;

		// Token: 0x04001D04 RID: 7428
		private static int MAX_DELAY_SAMPLES;
	}
}
