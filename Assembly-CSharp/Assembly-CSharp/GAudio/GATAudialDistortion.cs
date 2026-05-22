using System;
using UnityEngine;

namespace GAudio
{
	// Token: 0x02000407 RID: 1031
	public class GATAudialDistortion : AGATMonoFilter, IGATAudialDistortion
	{
		// Token: 0x17000A1C RID: 2588
		// (get) Token: 0x060029E7 RID: 10727 RVA: 0x000FE527 File Offset: 0x000FC727
		public override Type ControlInterfaceType
		{
			get
			{
				return typeof(IGATAudialDistortion);
			}
		}

		// Token: 0x17000A1D RID: 2589
		// (get) Token: 0x060029E8 RID: 10728 RVA: 0x000FE533 File Offset: 0x000FC733
		// (set) Token: 0x060029E9 RID: 10729 RVA: 0x000FE53B File Offset: 0x000FC73B
		public float InGain
		{
			get
			{
				return this._inputGain;
			}
			set
			{
				if (this._inputGain == value)
				{
					return;
				}
				this._inputGain = Mathf.Clamp(value, 0f, 3f);
			}
		}

		// Token: 0x17000A1E RID: 2590
		// (get) Token: 0x060029EA RID: 10730 RVA: 0x000FE55D File Offset: 0x000FC75D
		// (set) Token: 0x060029EB RID: 10731 RVA: 0x000FE565 File Offset: 0x000FC765
		public float Thresh
		{
			get
			{
				return this._threshold;
			}
			set
			{
				if (this._threshold == value)
				{
					return;
				}
				this._threshold = Mathf.Clamp(value, 1E-05f, 1f);
			}
		}

		// Token: 0x17000A1F RID: 2591
		// (get) Token: 0x060029EC RID: 10732 RVA: 0x000FE587 File Offset: 0x000FC787
		// (set) Token: 0x060029ED RID: 10733 RVA: 0x000FE58F File Offset: 0x000FC78F
		public float DryWet
		{
			get
			{
				return this._dryWet;
			}
			set
			{
				if (this._dryWet == value)
				{
					return;
				}
				this._dryWet = Mathf.Clamp(value, 0f, 1f);
			}
		}

		// Token: 0x17000A20 RID: 2592
		// (get) Token: 0x060029EE RID: 10734 RVA: 0x000FE5B1 File Offset: 0x000FC7B1
		// (set) Token: 0x060029EF RID: 10735 RVA: 0x000FE5B9 File Offset: 0x000FC7B9
		public float OutGain
		{
			get
			{
				return this._outputGain;
			}
			set
			{
				if (this._outputGain == value)
				{
					return;
				}
				this._outputGain = Mathf.Clamp(value, 0f, 5f);
			}
		}

		// Token: 0x17000A21 RID: 2593
		// (get) Token: 0x060029F0 RID: 10736 RVA: 0x000FE5DB File Offset: 0x000FC7DB
		public override int NbOfFilterableChannels
		{
			get
			{
				return 999;
			}
		}

		// Token: 0x060029F1 RID: 10737 RVA: 0x000FE5E4 File Offset: 0x000FC7E4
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
				num *= this.InGain;
				float num2 = num;
				if (Mathf.Abs(num2) > this.Thresh)
				{
					num2 = Mathf.Sign(num2);
				}
				data[i] = ((1f - this.DryWet) * num + this.DryWet * num2) * this.OutGain;
			}
			return true;
		}

		// Token: 0x060029F2 RID: 10738 RVA: 0x000FE650 File Offset: 0x000FC850
		public override void ProcessChunk(float[] data, int fromIndex, int length, int stride)
		{
			length += fromIndex;
			for (int i = fromIndex; i < length; i += stride)
			{
				float num = data[i];
				num *= this.InGain;
				float num2 = num;
				if (Mathf.Abs(num2) > this.Thresh)
				{
					num2 = Mathf.Sign(num2);
				}
				data[i] = ((1f - this.DryWet) * num + this.DryWet * num2) * this.OutGain;
			}
		}

		// Token: 0x060029F3 RID: 10739 RVA: 0x00004B87 File Offset: 0x00002D87
		public override void ResetFilter()
		{
		}

		// Token: 0x060029F4 RID: 10740 RVA: 0x000FE6B4 File Offset: 0x000FC8B4
		public override AGATMonoFilter GetMultiChannelWrapper<T>(int nbOfChannels)
		{
			throw new GATException("Distortion does not need multi channel wrappers - it can be applied safely to interlaced audio data");
		}

		// Token: 0x060029F5 RID: 10741 RVA: 0x000FE6C0 File Offset: 0x000FC8C0
		static GATAudialDistortion()
		{
			AGATMonoFilter.RegisterMonoFilter("Audial > Distortion", typeof(GATAudialDistortion));
		}

		// Token: 0x04001CD5 RID: 7381
		[SerializeField]
		private float _inputGain = 1f;

		// Token: 0x04001CD6 RID: 7382
		[SerializeField]
		private float _threshold = 0.036f;

		// Token: 0x04001CD7 RID: 7383
		[SerializeField]
		private float _dryWet = 0.258f;

		// Token: 0x04001CD8 RID: 7384
		[SerializeField]
		private float _outputGain = 1f;
	}
}
