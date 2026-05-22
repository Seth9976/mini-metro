using System;
using UnityEngine;

namespace GAudio
{
	// Token: 0x02000401 RID: 1025
	[ExecuteInEditMode]
	public class EnvelopeModule : MonoBehaviour
	{
		// Token: 0x17000A03 RID: 2563
		// (get) Token: 0x060029A1 RID: 10657 RVA: 0x000FD73E File Offset: 0x000FB93E
		// (set) Token: 0x060029A2 RID: 10658 RVA: 0x000FD746 File Offset: 0x000FB946
		public int Length
		{
			get
			{
				return this._length;
			}
			set
			{
				if (this._length == value)
				{
					return;
				}
				this.Envelope.Length = value;
				this._length = value;
			}
		}

		// Token: 0x17000A04 RID: 2564
		// (get) Token: 0x060029A3 RID: 10659 RVA: 0x000FD765 File Offset: 0x000FB965
		// (set) Token: 0x060029A4 RID: 10660 RVA: 0x000FD76D File Offset: 0x000FB96D
		public int FadeIn
		{
			get
			{
				return this._fadeIn;
			}
			set
			{
				if (this._fadeIn == value)
				{
					return;
				}
				this.Envelope.FadeInSamples = value;
				this._fadeIn = value;
			}
		}

		// Token: 0x17000A05 RID: 2565
		// (get) Token: 0x060029A5 RID: 10661 RVA: 0x000FD78C File Offset: 0x000FB98C
		// (set) Token: 0x060029A6 RID: 10662 RVA: 0x000FD794 File Offset: 0x000FB994
		public int FadeOut
		{
			get
			{
				return this._fadeOut;
			}
			set
			{
				if (this._fadeOut == value)
				{
					return;
				}
				this.Envelope.FadeOutSamples = value;
				this._fadeOut = value;
			}
		}

		// Token: 0x17000A06 RID: 2566
		// (get) Token: 0x060029A7 RID: 10663 RVA: 0x000FD7B3 File Offset: 0x000FB9B3
		// (set) Token: 0x060029A8 RID: 10664 RVA: 0x000FD7BB File Offset: 0x000FB9BB
		public int Offset
		{
			get
			{
				return this._offset;
			}
			set
			{
				if (this._offset == value)
				{
					return;
				}
				this.Envelope.Offset = value;
				this._offset = value;
			}
		}

		// Token: 0x17000A07 RID: 2567
		// (get) Token: 0x060029A9 RID: 10665 RVA: 0x000FD7DA File Offset: 0x000FB9DA
		// (set) Token: 0x060029AA RID: 10666 RVA: 0x000FD7E2 File Offset: 0x000FB9E2
		public bool Normalize
		{
			get
			{
				return this._normalize;
			}
			set
			{
				if (this._normalize == value)
				{
					return;
				}
				this.Envelope.Normalize = value;
				this._normalize = value;
			}
		}

		// Token: 0x17000A08 RID: 2568
		// (get) Token: 0x060029AB RID: 10667 RVA: 0x000FD801 File Offset: 0x000FBA01
		// (set) Token: 0x060029AC RID: 10668 RVA: 0x000FD809 File Offset: 0x000FBA09
		public float NormalizeValue
		{
			get
			{
				return this._normalizeValue;
			}
			set
			{
				if (this._normalizeValue == value)
				{
					return;
				}
				this.Envelope.NormalizeValue = value;
				this._normalizeValue = value;
			}
		}

		// Token: 0x17000A09 RID: 2569
		// (get) Token: 0x060029AD RID: 10669 RVA: 0x000FD828 File Offset: 0x000FBA28
		// (set) Token: 0x060029AE RID: 10670 RVA: 0x000FD830 File Offset: 0x000FBA30
		public bool Reverse
		{
			get
			{
				return this._reverse;
			}
			set
			{
				if (this._reverse == value)
				{
					return;
				}
				this.Envelope.Reverse = value;
				this._reverse = value;
			}
		}

		// Token: 0x17000A0A RID: 2570
		// (get) Token: 0x060029AF RID: 10671 RVA: 0x000FD84F File Offset: 0x000FBA4F
		// (set) Token: 0x060029B0 RID: 10672 RVA: 0x000FD858 File Offset: 0x000FBA58
		public PulseModule Pulse
		{
			get
			{
				return this._pulse;
			}
			set
			{
				if (this._pulse == value)
				{
					return;
				}
				if (this._mapLengthToPulse)
				{
					if (this._pulse != null)
					{
						PulseModule pulse = this._pulse;
						pulse.onWillPulse = (PulseModule.OnPulseHandler)Delegate.Remove(pulse.onWillPulse, new PulseModule.OnPulseHandler(this.OnWillPulse));
					}
					if (value != null)
					{
						value.onWillPulse = (PulseModule.OnPulseHandler)Delegate.Combine(value.onWillPulse, new PulseModule.OnPulseHandler(this.OnWillPulse));
					}
				}
				this._pulse = value;
			}
		}

		// Token: 0x17000A0B RID: 2571
		// (get) Token: 0x060029B1 RID: 10673 RVA: 0x000FD8E3 File Offset: 0x000FBAE3
		// (set) Token: 0x060029B2 RID: 10674 RVA: 0x000FD8EC File Offset: 0x000FBAEC
		public bool MapLengthToPulse
		{
			get
			{
				return this._mapLengthToPulse;
			}
			set
			{
				if (this._mapLengthToPulse == value)
				{
					return;
				}
				if (this._pulse != null)
				{
					if (value)
					{
						this._lengthToPulseRatio = (float)this._length / (float)GATInfo.OutputSampleRate / (float)this._pulse.PulseInfo.PulseDuration;
						PulseModule pulse = this._pulse;
						pulse.onWillPulse = (PulseModule.OnPulseHandler)Delegate.Combine(pulse.onWillPulse, new PulseModule.OnPulseHandler(this.OnWillPulse));
					}
					else
					{
						PulseModule pulse2 = this._pulse;
						pulse2.onWillPulse = (PulseModule.OnPulseHandler)Delegate.Remove(pulse2.onWillPulse, new PulseModule.OnPulseHandler(this.OnWillPulse));
					}
				}
				this._mapLengthToPulse = value;
			}
		}

		// Token: 0x17000A0C RID: 2572
		// (get) Token: 0x060029B3 RID: 10675 RVA: 0x000FD991 File Offset: 0x000FBB91
		// (set) Token: 0x060029B4 RID: 10676 RVA: 0x000FD999 File Offset: 0x000FBB99
		public float LengthToPulseRatio
		{
			get
			{
				return this._lengthToPulseRatio;
			}
			set
			{
				if (this._lengthToPulseRatio == value)
				{
					return;
				}
				this._lengthToPulseRatio = value;
				this._ratioDidChange = true;
			}
		}

		// Token: 0x17000A0D RID: 2573
		// (get) Token: 0x060029B5 RID: 10677 RVA: 0x000FD9B3 File Offset: 0x000FBBB3
		// (set) Token: 0x060029B6 RID: 10678 RVA: 0x000FD9BB File Offset: 0x000FBBBB
		public GATEnvelope Envelope { get; protected set; }

		// Token: 0x060029B7 RID: 10679 RVA: 0x000FD9C4 File Offset: 0x000FBBC4
		private void Awake()
		{
			this.Envelope = new GATEnvelope(this._length, this._fadeIn, this._fadeOut, this._offset, this._normalize, this._normalizeValue);
		}

		// Token: 0x060029B8 RID: 10680 RVA: 0x000FD9F8 File Offset: 0x000FBBF8
		private void OnEnable()
		{
			if (this._pulse != null && this._mapLengthToPulse)
			{
				PulseModule pulse = this._pulse;
				pulse.onWillPulse = (PulseModule.OnPulseHandler)Delegate.Combine(pulse.onWillPulse, new PulseModule.OnPulseHandler(this.OnWillPulse));
			}
			if (this.Envelope == null)
			{
				this.Envelope = new GATEnvelope(this._length, this._fadeIn, this._fadeOut, this._offset, this._normalize, this._normalizeValue);
			}
		}

		// Token: 0x060029B9 RID: 10681 RVA: 0x000FDA79 File Offset: 0x000FBC79
		private void OnDisable()
		{
			if (this._pulse != null)
			{
				PulseModule pulse = this._pulse;
				pulse.onWillPulse = (PulseModule.OnPulseHandler)Delegate.Remove(pulse.onWillPulse, new PulseModule.OnPulseHandler(this.OnWillPulse));
			}
		}

		// Token: 0x060029BA RID: 10682 RVA: 0x000FDAB0 File Offset: 0x000FBCB0
		public void OnWillPulse(IGATPulseInfo pulseInfo)
		{
			if ((pulseInfo.PulseDidChange || this._ratioDidChange) && this._mapLengthToPulse)
			{
				this.MapLength(pulseInfo.PulseDuration);
				this._ratioDidChange = false;
			}
		}

		// Token: 0x060029BB RID: 10683 RVA: 0x000FDAE0 File Offset: 0x000FBCE0
		private void MapLength(double pulseDuration)
		{
			int num = (int)(pulseDuration * (double)this._lengthToPulseRatio * (double)GATInfo.OutputSampleRate);
			if (this._fadeOut + this._fadeIn > num)
			{
				int num2 = (this._length - num) / 2 + 1;
				if (this._fadeIn - num2 < 0)
				{
					this._fadeIn = 8;
				}
				else
				{
					this._fadeIn -= num2;
				}
				if (this._fadeOut - num2 < 0)
				{
					this._fadeOut = 8;
				}
				else
				{
					this._fadeOut -= num2;
				}
				this._length = num;
				this.Envelope.SetParams(this._length, this._fadeIn, this._fadeOut);
				return;
			}
			this._length = num;
			this.Envelope.Length = num;
		}

		// Token: 0x04001CA8 RID: 7336
		[SerializeField]
		protected int _length = 44100;

		// Token: 0x04001CA9 RID: 7337
		[SerializeField]
		protected int _fadeIn;

		// Token: 0x04001CAA RID: 7338
		[SerializeField]
		protected int _fadeOut = 12000;

		// Token: 0x04001CAB RID: 7339
		[SerializeField]
		protected int _offset;

		// Token: 0x04001CAC RID: 7340
		[SerializeField]
		protected bool _normalize = true;

		// Token: 0x04001CAD RID: 7341
		[SerializeField]
		protected float _normalizeValue = 0.3f;

		// Token: 0x04001CAE RID: 7342
		[SerializeField]
		protected bool _reverse;

		// Token: 0x04001CAF RID: 7343
		[SerializeField]
		protected PulseModule _pulse;

		// Token: 0x04001CB0 RID: 7344
		[SerializeField]
		protected bool _mapLengthToPulse;

		// Token: 0x04001CB1 RID: 7345
		[SerializeField]
		protected float _lengthToPulseRatio = 1f;

		// Token: 0x04001CB2 RID: 7346
		protected bool _ratioDidChange;
	}
}
