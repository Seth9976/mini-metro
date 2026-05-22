using System;
using UnityEngine;

namespace GAudio
{
	// Token: 0x02000402 RID: 1026
	public class GATEnvelope
	{
		// Token: 0x17000A0E RID: 2574
		// (get) Token: 0x060029BD RID: 10685 RVA: 0x000FDBD3 File Offset: 0x000FBDD3
		// (set) Token: 0x060029BE RID: 10686 RVA: 0x000FDBDB File Offset: 0x000FBDDB
		public int Length
		{
			get
			{
				return this._length;
			}
			set
			{
				if (value < 64)
				{
					value = 64;
				}
				this._length = value;
				this.LastLengthChangeTime = AudioSettings.dspTime;
				this.LastChangeTime = this.LastLengthChangeTime;
			}
		}

		// Token: 0x17000A0F RID: 2575
		// (get) Token: 0x060029BF RID: 10687 RVA: 0x000FDC04 File Offset: 0x000FBE04
		// (set) Token: 0x060029C0 RID: 10688 RVA: 0x000FDC0C File Offset: 0x000FBE0C
		public int FadeInSamples
		{
			get
			{
				return this._fadeInSamples;
			}
			set
			{
				if (value < 0)
				{
					value = 0;
				}
				this._fadeInSamples = value;
				this.LastChangeTime = AudioSettings.dspTime;
			}
		}

		// Token: 0x17000A10 RID: 2576
		// (get) Token: 0x060029C1 RID: 10689 RVA: 0x000FDC27 File Offset: 0x000FBE27
		// (set) Token: 0x060029C2 RID: 10690 RVA: 0x000FDC2F File Offset: 0x000FBE2F
		public int FadeOutSamples
		{
			get
			{
				return this._fadeOutSamples;
			}
			set
			{
				if (value < 0)
				{
					value = 0;
				}
				this._fadeOutSamples = value;
				this.LastChangeTime = AudioSettings.dspTime;
			}
		}

		// Token: 0x17000A11 RID: 2577
		// (get) Token: 0x060029C3 RID: 10691 RVA: 0x000FDC4A File Offset: 0x000FBE4A
		// (set) Token: 0x060029C4 RID: 10692 RVA: 0x000FDC52 File Offset: 0x000FBE52
		public int Offset
		{
			get
			{
				return this._offset;
			}
			set
			{
				if (value < 0)
				{
					value = 0;
				}
				this._offset = value;
				this.LastChangeTime = AudioSettings.dspTime;
			}
		}

		// Token: 0x17000A12 RID: 2578
		// (get) Token: 0x060029C5 RID: 10693 RVA: 0x000FDC6D File Offset: 0x000FBE6D
		// (set) Token: 0x060029C6 RID: 10694 RVA: 0x000FDC75 File Offset: 0x000FBE75
		public bool Normalize
		{
			get
			{
				return this._normalize;
			}
			set
			{
				this._normalize = value;
				this.LastChangeTime = AudioSettings.dspTime;
			}
		}

		// Token: 0x17000A13 RID: 2579
		// (get) Token: 0x060029C7 RID: 10695 RVA: 0x000FDC89 File Offset: 0x000FBE89
		// (set) Token: 0x060029C8 RID: 10696 RVA: 0x000FDC91 File Offset: 0x000FBE91
		public float NormalizeValue
		{
			get
			{
				return this._normalizeValue;
			}
			set
			{
				if (value < 0f)
				{
					value = 0f;
				}
				this._normalizeValue = value;
				if (this._normalize)
				{
					this.LastChangeTime = AudioSettings.dspTime;
				}
			}
		}

		// Token: 0x17000A14 RID: 2580
		// (get) Token: 0x060029C9 RID: 10697 RVA: 0x000FDCBC File Offset: 0x000FBEBC
		// (set) Token: 0x060029CA RID: 10698 RVA: 0x000FDCC4 File Offset: 0x000FBEC4
		public bool Reverse
		{
			get
			{
				return this._reverse;
			}
			set
			{
				this._reverse = value;
				this.LastChangeTime = AudioSettings.dspTime;
			}
		}

		// Token: 0x17000A15 RID: 2581
		// (get) Token: 0x060029CB RID: 10699 RVA: 0x000FDCD8 File Offset: 0x000FBED8
		// (set) Token: 0x060029CC RID: 10700 RVA: 0x000FDCE0 File Offset: 0x000FBEE0
		public double LastChangeTime { get; protected set; }

		// Token: 0x17000A16 RID: 2582
		// (get) Token: 0x060029CD RID: 10701 RVA: 0x000FDCE9 File Offset: 0x000FBEE9
		// (set) Token: 0x060029CE RID: 10702 RVA: 0x000FDCF1 File Offset: 0x000FBEF1
		public double LastLengthChangeTime { get; protected set; }

		// Token: 0x060029CF RID: 10703 RVA: 0x000FDCFC File Offset: 0x000FBEFC
		public GATEnvelope(int length, int fadeInSamples, int fadeOutSamples, int offset, bool doNormalize = true, float normalizeValue = 0.3f)
		{
			this._length = length;
			this._fadeInSamples = fadeInSamples;
			this._fadeOutSamples = fadeOutSamples;
			this._offset = offset;
			this._normalizeValue = normalizeValue;
			this._normalize = doNormalize;
			this.LastLengthChangeTime = AudioSettings.dspTime;
			this.LastChangeTime = this.LastLengthChangeTime;
		}

		// Token: 0x060029D0 RID: 10704 RVA: 0x000FDD54 File Offset: 0x000FBF54
		public virtual void ProcessSample(GATData sample)
		{
			if (this._normalize)
			{
				sample.Normalize(this._normalizeValue);
			}
			if (this._reverse)
			{
				sample.Reverse();
			}
			if (this._fadeInSamples > 0)
			{
				sample.FadeIn(this._fadeInSamples);
			}
			if (this._fadeOutSamples > 0)
			{
				sample.FadeOut(this._fadeOutSamples);
			}
		}

		// Token: 0x060029D1 RID: 10705 RVA: 0x000FDDAD File Offset: 0x000FBFAD
		public void SetParams(int length, int fadeIn, int fadeOut)
		{
			this._length = length;
			this._fadeInSamples = fadeIn;
			this._fadeOutSamples = fadeOut;
			this.LastLengthChangeTime = AudioSettings.dspTime;
			this.LastChangeTime = this.LastLengthChangeTime;
		}

		// Token: 0x060029D2 RID: 10706 RVA: 0x000020F2 File Offset: 0x000002F2
		protected GATEnvelope()
		{
		}

		// Token: 0x04001CB5 RID: 7349
		protected int _length;

		// Token: 0x04001CB6 RID: 7350
		protected int _fadeInSamples;

		// Token: 0x04001CB7 RID: 7351
		protected int _fadeOutSamples;

		// Token: 0x04001CB8 RID: 7352
		protected int _offset;

		// Token: 0x04001CB9 RID: 7353
		protected bool _normalize;

		// Token: 0x04001CBA RID: 7354
		protected bool _reverse;

		// Token: 0x04001CBB RID: 7355
		protected float _normalizeValue;

		// Token: 0x04001CBC RID: 7356
		public static readonly GATEnvelope.NullEnvelope nullEnvelope = new GATEnvelope.NullEnvelope();

		// Token: 0x02000403 RID: 1027
		public class NullEnvelope : GATEnvelope
		{
			// Token: 0x060029D4 RID: 10708 RVA: 0x00004B87 File Offset: 0x00002D87
			public override void ProcessSample(GATData sample)
			{
			}
		}
	}
}
