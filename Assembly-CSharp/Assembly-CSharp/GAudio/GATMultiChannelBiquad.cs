using System;
using UnityEngine;

namespace GAudio
{
	// Token: 0x02000415 RID: 1045
	public class GATMultiChannelBiquad : AGATMonoFilter, IGATBiQuadFilterPeak
	{
		// Token: 0x17000A43 RID: 2627
		// (get) Token: 0x06002A61 RID: 10849 RVA: 0x000FFB00 File Offset: 0x000FDD00
		// (set) Token: 0x06002A62 RID: 10850 RVA: 0x000FFB10 File Offset: 0x000FDD10
		public float Freq
		{
			get
			{
				return this._biquads[0].Freq;
			}
			set
			{
				for (int i = 0; i < this._biquads.Length; i++)
				{
					this._biquads[i].Freq = value;
				}
			}
		}

		// Token: 0x17000A44 RID: 2628
		// (get) Token: 0x06002A63 RID: 10851 RVA: 0x000FFB3E File Offset: 0x000FDD3E
		// (set) Token: 0x06002A64 RID: 10852 RVA: 0x000FFB50 File Offset: 0x000FDD50
		public double Q
		{
			get
			{
				return this._biquads[0].Q;
			}
			set
			{
				for (int i = 0; i < this._biquads.Length; i++)
				{
					this._biquads[i].Q = value;
				}
			}
		}

		// Token: 0x17000A45 RID: 2629
		// (get) Token: 0x06002A65 RID: 10853 RVA: 0x000FFB7E File Offset: 0x000FDD7E
		// (set) Token: 0x06002A66 RID: 10854 RVA: 0x000FFB90 File Offset: 0x000FDD90
		public float PeakGain
		{
			get
			{
				return this._biquads[0].PeakGain;
			}
			set
			{
				for (int i = 0; i < this._biquads.Length; i++)
				{
					this._biquads[i].PeakGain = value;
				}
			}
		}

		// Token: 0x17000A46 RID: 2630
		// (get) Token: 0x06002A67 RID: 10855 RVA: 0x000FFBBE File Offset: 0x000FDDBE
		// (set) Token: 0x06002A68 RID: 10856 RVA: 0x000FFBD0 File Offset: 0x000FDDD0
		public float Mix
		{
			get
			{
				return this._biquads[0].Mix;
			}
			set
			{
				for (int i = 0; i < this._biquads.Length; i++)
				{
					this._biquads[i].Mix = value;
				}
			}
		}

		// Token: 0x06002A69 RID: 10857 RVA: 0x000FFC00 File Offset: 0x000FDE00
		public void InitMultiChannelBiquad<T>(int nbOfChannels, T filterInstance) where T : AGATMonoFilter
		{
			this._nbOfChannels = nbOfChannels;
			this._biquads = new AGATBiQuad[nbOfChannels];
			this._biquads[0] = filterInstance as AGATBiQuad;
			for (int i = 1; i < nbOfChannels; i++)
			{
				this._biquads[i] = ScriptableObject.CreateInstance<T>() as AGATBiQuad;
			}
		}

		// Token: 0x06002A6A RID: 10858 RVA: 0x000FFC58 File Offset: 0x000FDE58
		public void SetParams(float frequency, double q, float peakGain)
		{
			for (int i = 0; i < this._nbOfChannels; i++)
			{
				this._biquads[i].SetParams(frequency, q, peakGain);
			}
		}

		// Token: 0x06002A6B RID: 10859 RVA: 0x000FFC88 File Offset: 0x000FDE88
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
			for (int i = 0; i < this._nbOfChannels; i++)
			{
				this._biquads[i].ProcessChunk(data, fromIndex + i, length, this._nbOfChannels);
			}
			return true;
		}

		// Token: 0x06002A6C RID: 10860 RVA: 0x000FFCDA File Offset: 0x000FDEDA
		public override void ProcessChunk(float[] data, int fromIndex, int length, int stride)
		{
			throw new GATException("stride should not be specified when dealing with wrapped filters. Use ProcessChunk( data, index, length ) instead.");
		}

		// Token: 0x06002A6D RID: 10861 RVA: 0x000FFCE8 File Offset: 0x000FDEE8
		private void OnDestroy()
		{
			if (Application.isPlaying)
			{
				for (int i = 0; i < this._biquads.Length; i++)
				{
					global::UnityEngine.Object.Destroy(this._biquads[i]);
				}
				return;
			}
			for (int i = 0; i < this._biquads.Length; i++)
			{
				global::UnityEngine.Object.DestroyImmediate(this._biquads[i]);
			}
		}

		// Token: 0x06002A6E RID: 10862 RVA: 0x000FFD3D File Offset: 0x000FDF3D
		public override AGATMonoFilter GetMultiChannelWrapper<T>(int nbOfChannels)
		{
			throw new GATException("already a multichannel wrapper! ");
		}

		// Token: 0x06002A6F RID: 10863 RVA: 0x000FFD4C File Offset: 0x000FDF4C
		public override void ResetFilter()
		{
			for (int i = 0; i < this._biquads.Length; i++)
			{
				this._biquads[i].ResetFilter();
			}
		}

		// Token: 0x17000A47 RID: 2631
		// (get) Token: 0x06002A70 RID: 10864 RVA: 0x000FF47E File Offset: 0x000FD67E
		public override Type ControlInterfaceType
		{
			get
			{
				return typeof(IGATBiQuadFilterPeak);
			}
		}

		// Token: 0x17000A48 RID: 2632
		// (get) Token: 0x06002A71 RID: 10865 RVA: 0x000FE5DB File Offset: 0x000FC7DB
		public override int NbOfFilterableChannels
		{
			get
			{
				return 999;
			}
		}

		// Token: 0x04001CFC RID: 7420
		[SerializeField]
		private AGATBiQuad[] _biquads;

		// Token: 0x04001CFD RID: 7421
		[SerializeField]
		private int _nbOfChannels;

		// Token: 0x04001CFE RID: 7422
		protected bool _inZeroState = true;
	}
}
