using System;
using UnityEngine;

namespace GAudio
{
	// Token: 0x02000409 RID: 1033
	public class GATAudialSaturator : AGATMonoFilter, IGATAudialSaturator
	{
		// Token: 0x17000A25 RID: 2597
		// (get) Token: 0x060029FD RID: 10749 RVA: 0x000FE70A File Offset: 0x000FC90A
		public override Type ControlInterfaceType
		{
			get
			{
				return typeof(IGATAudialSaturator);
			}
		}

		// Token: 0x17000A26 RID: 2598
		// (get) Token: 0x060029FE RID: 10750 RVA: 0x000FE716 File Offset: 0x000FC916
		// (set) Token: 0x060029FF RID: 10751 RVA: 0x000FE71E File Offset: 0x000FC91E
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

		// Token: 0x17000A27 RID: 2599
		// (get) Token: 0x06002A00 RID: 10752 RVA: 0x000FE740 File Offset: 0x000FC940
		// (set) Token: 0x06002A01 RID: 10753 RVA: 0x000FE748 File Offset: 0x000FC948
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
				this._threshold = Mathf.Clamp(value, 0f, 1f);
			}
		}

		// Token: 0x17000A28 RID: 2600
		// (get) Token: 0x06002A02 RID: 10754 RVA: 0x000FE76A File Offset: 0x000FC96A
		// (set) Token: 0x06002A03 RID: 10755 RVA: 0x000FE772 File Offset: 0x000FC972
		public float Amount
		{
			get
			{
				return this._amount;
			}
			set
			{
				if (this._amount == value)
				{
					return;
				}
				this._amount = Mathf.Clamp(value, 0f, 1f);
			}
		}

		// Token: 0x17000A29 RID: 2601
		// (get) Token: 0x06002A04 RID: 10756 RVA: 0x000FE5DB File Offset: 0x000FC7DB
		public override int NbOfFilterableChannels
		{
			get
			{
				return 999;
			}
		}

		// Token: 0x06002A05 RID: 10757 RVA: 0x000FE794 File Offset: 0x000FC994
		public override bool ProcessChunk(float[] data, int fromIndex, int length, bool emptyData)
		{
			if (emptyData)
			{
				return false;
			}
			length += fromIndex;
			for (int i = fromIndex; i < length; i++)
			{
				float num = data[i] * this.InGain;
				float num2 = Mathf.Abs(num);
				float num3 = Mathf.Sign(num);
				if (num2 > 1f)
				{
					num = (this.Thresh + 1f) / 2f * num3;
				}
				else if (num2 > this.Thresh)
				{
					num = (this.Thresh + (num2 - this.Thresh) / (1f + Mathf.Pow((num2 - this.Thresh) / (1f - this.Amount), 2f))) * num3;
				}
				data[i] = num;
			}
			return true;
		}

		// Token: 0x06002A06 RID: 10758 RVA: 0x000FE83C File Offset: 0x000FCA3C
		public override void ProcessChunk(float[] data, int fromIndex, int length, int stride)
		{
			length += fromIndex;
			for (int i = fromIndex; i < length; i += stride)
			{
				float num = data[i] * this.InGain;
				float num2 = Mathf.Abs(num);
				float num3 = Mathf.Sign(num);
				if (num2 > 1f)
				{
					num = (this.Thresh + 1f) / 2f * num3;
				}
				else if (num2 > this.Thresh)
				{
					num = (this.Thresh + (num2 - this.Thresh) / (1f + Mathf.Pow((num2 - this.Thresh) / (1f - this.Amount), 2f))) * num3;
				}
				data[i] = num;
			}
		}

		// Token: 0x06002A07 RID: 10759 RVA: 0x00004B87 File Offset: 0x00002D87
		public override void ResetFilter()
		{
		}

		// Token: 0x06002A08 RID: 10760 RVA: 0x000FE8DE File Offset: 0x000FCADE
		public override AGATMonoFilter GetMultiChannelWrapper<T>(int nbOfChannels)
		{
			throw new GATException("Saturator does not need multi channel wrappers - it can be applied safely to interlaced audio data");
		}

		// Token: 0x06002A09 RID: 10761 RVA: 0x000FE8EA File Offset: 0x000FCAEA
		static GATAudialSaturator()
		{
			AGATMonoFilter.RegisterMonoFilter("Audial > Saturator", typeof(GATAudialSaturator));
		}

		// Token: 0x04001CD9 RID: 7385
		[SerializeField]
		private float _inputGain = 1f;

		// Token: 0x04001CDA RID: 7386
		[SerializeField]
		private float _threshold = 0.247f;

		// Token: 0x04001CDB RID: 7387
		[SerializeField]
		public float _amount = 0.5f;
	}
}
