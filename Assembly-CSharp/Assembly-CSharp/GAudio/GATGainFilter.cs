using System;
using UnityEngine;

namespace GAudio
{
	// Token: 0x0200041E RID: 1054
	public class GATGainFilter : AGATMonoFilter, IGATGainFilter
	{
		// Token: 0x06002AA9 RID: 10921 RVA: 0x001005FF File Offset: 0x000FE7FF
		static GATGainFilter()
		{
			AGATMonoFilter.RegisterMonoFilter("Gain and Clip", typeof(GATGainFilter));
		}

		// Token: 0x17000A5B RID: 2651
		// (get) Token: 0x06002AAA RID: 10922 RVA: 0x00100615 File Offset: 0x000FE815
		// (set) Token: 0x06002AAB RID: 10923 RVA: 0x0010061D File Offset: 0x000FE81D
		public float Gain
		{
			get
			{
				return this._gain;
			}
			set
			{
				this._gain = value;
			}
		}

		// Token: 0x17000A5C RID: 2652
		// (get) Token: 0x06002AAC RID: 10924 RVA: 0x00100626 File Offset: 0x000FE826
		// (set) Token: 0x06002AAD RID: 10925 RVA: 0x0010062E File Offset: 0x000FE82E
		public bool Clip
		{
			get
			{
				return this._clip;
			}
			set
			{
				if (value == this._clip)
				{
					return;
				}
				this._clip = value;
				if (!value)
				{
					this._nbOfClippedSamples = 0;
				}
			}
		}

		// Token: 0x17000A5D RID: 2653
		// (get) Token: 0x06002AAE RID: 10926 RVA: 0x0010064B File Offset: 0x000FE84B
		// (set) Token: 0x06002AAF RID: 10927 RVA: 0x00100653 File Offset: 0x000FE853
		public float Threshold
		{
			get
			{
				return this._clipThreshold;
			}
			set
			{
				if (value == this._clipThreshold)
				{
					return;
				}
				this._clipThreshold = value;
				this._negThreshold = -value;
			}
		}

		// Token: 0x17000A5E RID: 2654
		// (get) Token: 0x06002AB0 RID: 10928 RVA: 0x0010066E File Offset: 0x000FE86E
		public int NbOfClippedSamples
		{
			get
			{
				return this._nbOfClippedSamples;
			}
		}

		// Token: 0x17000A5F RID: 2655
		// (get) Token: 0x06002AB1 RID: 10929 RVA: 0x00100676 File Offset: 0x000FE876
		public override Type ControlInterfaceType
		{
			get
			{
				return typeof(IGATGainFilter);
			}
		}

		// Token: 0x06002AB2 RID: 10930 RVA: 0x00100682 File Offset: 0x000FE882
		public override void ResetFilter()
		{
			this._nbOfClippedSamples = 0;
		}

		// Token: 0x06002AB3 RID: 10931 RVA: 0x0010068C File Offset: 0x000FE88C
		public override bool ProcessChunk(float[] data, int fromIndex, int length, bool emptyData)
		{
			if (emptyData)
			{
				return false;
			}
			int num = 0;
			if (this._gain != 1f)
			{
				for (int i = fromIndex; i < data.Length; i++)
				{
					data[i] *= this._gain;
				}
			}
			if (this._clip)
			{
				for (int i = fromIndex; i < data.Length; i++)
				{
					if (data[i] > this._clipThreshold)
					{
						data[i] = this._clipThreshold;
						num++;
					}
					else if (data[i] < this._negThreshold)
					{
						data[i] = this._negThreshold;
						num++;
					}
				}
				this._nbOfClippedSamples = num;
			}
			return true;
		}

		// Token: 0x06002AB4 RID: 10932 RVA: 0x0010071D File Offset: 0x000FE91D
		public override void ProcessChunk(float[] data, int fromIndex, int length, int stride)
		{
			throw new GATException("Not implemented");
		}

		// Token: 0x06002AB5 RID: 10933 RVA: 0x00100729 File Offset: 0x000FE929
		public override AGATMonoFilter GetMultiChannelWrapper<T>(int nbOfChannels)
		{
			throw new GATException("Not implemented and not needed");
		}

		// Token: 0x06002AB6 RID: 10934 RVA: 0x00100735 File Offset: 0x000FE935
		protected virtual void OnEnable()
		{
			this._negThreshold = -this._clipThreshold;
		}

		// Token: 0x17000A60 RID: 2656
		// (get) Token: 0x06002AB7 RID: 10935 RVA: 0x00100744 File Offset: 0x000FE944
		public override int NbOfFilterableChannels
		{
			get
			{
				return 1000;
			}
		}

		// Token: 0x04001D0A RID: 7434
		[SerializeField]
		protected float _gain = 1f;

		// Token: 0x04001D0B RID: 7435
		[SerializeField]
		protected bool _clip;

		// Token: 0x04001D0C RID: 7436
		[SerializeField]
		protected float _clipThreshold = 1f;

		// Token: 0x04001D0D RID: 7437
		protected int _nbOfClippedSamples;

		// Token: 0x04001D0E RID: 7438
		protected float _negThreshold;
	}
}
