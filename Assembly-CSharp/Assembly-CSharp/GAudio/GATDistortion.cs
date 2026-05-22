using System;
using UnityEngine;

namespace GAudio
{
	// Token: 0x0200041B RID: 1051
	public class GATDistortion : AGATMonoFilter, IGATDistortion
	{
		// Token: 0x17000A51 RID: 2641
		// (get) Token: 0x06002A8E RID: 10894 RVA: 0x0010027E File Offset: 0x000FE47E
		public override Type ControlInterfaceType
		{
			get
			{
				return typeof(IGATDistortion);
			}
		}

		// Token: 0x17000A52 RID: 2642
		// (get) Token: 0x06002A8F RID: 10895 RVA: 0x0010028A File Offset: 0x000FE48A
		// (set) Token: 0x06002A90 RID: 10896 RVA: 0x00100292 File Offset: 0x000FE492
		public float Threshold
		{
			get
			{
				return this._threshold;
			}
			set
			{
				if (value <= 0f)
				{
					this._threshold = 0.001f;
					return;
				}
				this._threshold = value;
			}
		}

		// Token: 0x17000A53 RID: 2643
		// (get) Token: 0x06002A91 RID: 10897 RVA: 0x001002AF File Offset: 0x000FE4AF
		// (set) Token: 0x06002A92 RID: 10898 RVA: 0x001002B7 File Offset: 0x000FE4B7
		public float Mix
		{
			get
			{
				return this._mix;
			}
			set
			{
				this._mix = value;
			}
		}

		// Token: 0x17000A54 RID: 2644
		// (get) Token: 0x06002A93 RID: 10899 RVA: 0x000FE5DB File Offset: 0x000FC7DB
		public override int NbOfFilterableChannels
		{
			get
			{
				return 999;
			}
		}

		// Token: 0x06002A94 RID: 10900 RVA: 0x001002C0 File Offset: 0x000FE4C0
		public override bool ProcessChunk(float[] data, int fromIndex, int length, bool emptyData)
		{
			if (emptyData)
			{
				return false;
			}
			length += fromIndex;
			for (int i = fromIndex; i < length; i++)
			{
				float num = data[i];
				if (num > this.Threshold || num < -this.Threshold)
				{
					data[i] = num * (1f - this._mix) + this._mix * (Mathf.Abs(Mathf.Abs((num - this.Threshold) % (this.Threshold * 4f)) - this.Threshold * 2f) - this.Threshold);
				}
			}
			return true;
		}

		// Token: 0x06002A95 RID: 10901 RVA: 0x00100348 File Offset: 0x000FE548
		public override void ProcessChunk(float[] data, int fromIndex, int length, int stride)
		{
			length += fromIndex;
			for (int i = fromIndex; i < length; i += stride)
			{
				float num = data[i];
				if (num > this.Threshold || num < -this.Threshold)
				{
					data[i] = num * (1f - this._mix) + this._mix * (Mathf.Abs(Mathf.Abs((num - this.Threshold) % (this.Threshold * 4f)) - this.Threshold * 2f) - this.Threshold);
				}
			}
		}

		// Token: 0x06002A96 RID: 10902 RVA: 0x00004B87 File Offset: 0x00002D87
		public override void ResetFilter()
		{
		}

		// Token: 0x06002A97 RID: 10903 RVA: 0x000FE6B4 File Offset: 0x000FC8B4
		public override AGATMonoFilter GetMultiChannelWrapper<T>(int nbOfChannels)
		{
			throw new GATException("Distortion does not need multi channel wrappers - it can be applied safely to interlaced audio data");
		}

		// Token: 0x06002A98 RID: 10904 RVA: 0x001003CA File Offset: 0x000FE5CA
		static GATDistortion()
		{
			AGATMonoFilter.RegisterMonoFilter("Distortion", typeof(GATDistortion));
		}

		// Token: 0x04001D05 RID: 7429
		[SerializeField]
		private float _threshold = 0.1f;

		// Token: 0x04001D06 RID: 7430
		[SerializeField]
		private float _mix = 1f;
	}
}
