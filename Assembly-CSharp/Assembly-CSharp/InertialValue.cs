using System;
using UnityEngine;

// Token: 0x02000236 RID: 566
public class InertialValue
{
	// Token: 0x170006B5 RID: 1717
	// (get) Token: 0x060018D2 RID: 6354 RVA: 0x000A84FC File Offset: 0x000A66FC
	// (set) Token: 0x060018D3 RID: 6355 RVA: 0x000A8504 File Offset: 0x000A6704
	public float AverageVelocity { get; private set; }

	// Token: 0x170006B6 RID: 1718
	// (get) Token: 0x060018D4 RID: 6356 RVA: 0x000A850D File Offset: 0x000A670D
	// (set) Token: 0x060018D5 RID: 6357 RVA: 0x000A8515 File Offset: 0x000A6715
	public float SpringTargetAbsolute { get; set; }

	// Token: 0x170006B7 RID: 1719
	// (get) Token: 0x060018D6 RID: 6358 RVA: 0x000A851E File Offset: 0x000A671E
	// (set) Token: 0x060018D7 RID: 6359 RVA: 0x000A8526 File Offset: 0x000A6726
	public float Min
	{
		get
		{
			return this.min;
		}
		set
		{
			this.min = value;
		}
	}

	// Token: 0x170006B8 RID: 1720
	// (get) Token: 0x060018D8 RID: 6360 RVA: 0x000A852F File Offset: 0x000A672F
	// (set) Token: 0x060018D9 RID: 6361 RVA: 0x000A8537 File Offset: 0x000A6737
	public float Max
	{
		get
		{
			return this.max;
		}
		set
		{
			this.max = value;
		}
	}

	// Token: 0x170006B9 RID: 1721
	// (get) Token: 0x060018DA RID: 6362 RVA: 0x000A8540 File Offset: 0x000A6740
	// (set) Token: 0x060018DB RID: 6363 RVA: 0x000A8563 File Offset: 0x000A6763
	public float Range
	{
		get
		{
			if (this.range >= 0f)
			{
				return this.range;
			}
			return this.max - this.min;
		}
		set
		{
			this.range = value;
		}
	}

	// Token: 0x170006BA RID: 1722
	// (get) Token: 0x060018DC RID: 6364 RVA: 0x000A856C File Offset: 0x000A676C
	// (set) Token: 0x060018DD RID: 6365 RVA: 0x000A8574 File Offset: 0x000A6774
	public float RawValue
	{
		get
		{
			return this.rawValue;
		}
		set
		{
			this.rawValue = value;
		}
	}

	// Token: 0x170006BB RID: 1723
	// (get) Token: 0x060018DE RID: 6366 RVA: 0x000A8580 File Offset: 0x000A6780
	public float ConstrainedValue
	{
		get
		{
			if (this.rawValue >= this.min && this.rawValue <= this.max)
			{
				return this.rawValue;
			}
			float num;
			if (this.rawValue < this.min)
			{
				num = this.min - this.rawValue;
			}
			else
			{
				num = this.rawValue - this.max;
			}
			float num2 = num * 0.55f / this.Range;
			num2 += 1f;
			num2 = 1f / num2;
			num2 = 1f - num2;
			num2 *= this.Range;
			if (this.rawValue < this.min)
			{
				return this.min - num2;
			}
			return this.max + num2;
		}
	}

	// Token: 0x060018DF RID: 6367 RVA: 0x000A862B File Offset: 0x000A682B
	public InertialValue(float min = 0f, float max = 1f, float range = -1f)
	{
		this.Min = min;
		this.Max = max;
		this.Range = range;
	}

	// Token: 0x060018E0 RID: 6368 RVA: 0x000A865C File Offset: 0x000A685C
	public void Update(TimeInterval time)
	{
		if (this.springTime > 0f)
		{
			this.springTime -= time.UnsyncedDelta;
			float springTargetAbsolute = this.RawValue;
			if (this.springTarget == InertialValue.SpringTarget.Min)
			{
				springTargetAbsolute = this.Min;
			}
			else if (this.springTarget == InertialValue.SpringTarget.Max)
			{
				springTargetAbsolute = this.Max;
			}
			else if (this.springTarget == InertialValue.SpringTarget.Absolute)
			{
				springTargetAbsolute = this.SpringTargetAbsolute;
			}
			if (this.springTime <= 0f)
			{
				this.springTime = -1f;
				this.RawValue = springTargetAbsolute;
			}
			else
			{
				this.RawValue = GoEaseQuartic.EaseOut(0.45f - this.springTime, this.springOrigin, springTargetAbsolute - this.springOrigin, 0.45f);
			}
		}
		if (!this.resetVelocity)
		{
			float num = this.RawValue - this.previousRawValue;
			float num2 = 1f - Mathf.Exp(-time.UnsyncedDelta / 0.3f);
			this.AverageVelocity = num2 * num + (1f - num2) * this.AverageVelocity;
		}
		else
		{
			this.resetVelocity = false;
		}
		this.previousRawValue = this.RawValue;
	}

	// Token: 0x060018E1 RID: 6369 RVA: 0x000A8770 File Offset: 0x000A6970
	public void SpringBackToExtents()
	{
		if (this.RawValue > this.Max)
		{
			this.springTarget = InertialValue.SpringTarget.Max;
		}
		else
		{
			if (this.RawValue >= this.Min)
			{
				return;
			}
			this.springTarget = InertialValue.SpringTarget.Min;
		}
		this.springTime = 0.45f;
		this.springOrigin = this.RawValue;
	}

	// Token: 0x060018E2 RID: 6370 RVA: 0x000A87C3 File Offset: 0x000A69C3
	public void SpringToMin()
	{
		this.springTarget = InertialValue.SpringTarget.Min;
		this.springTime = 0.45f;
		this.springOrigin = this.RawValue;
	}

	// Token: 0x060018E3 RID: 6371 RVA: 0x000A87E3 File Offset: 0x000A69E3
	public void SpringTo(float target)
	{
		this.springTarget = InertialValue.SpringTarget.Absolute;
		this.SpringTargetAbsolute = target;
		this.springTime = 0.45f;
		this.springOrigin = this.RawValue;
	}

	// Token: 0x060018E4 RID: 6372 RVA: 0x000A880A File Offset: 0x000A6A0A
	public void Hold()
	{
		this.springTarget = InertialValue.SpringTarget.None;
		this.springTime = -1f;
		this.resetVelocity = true;
		this.AverageVelocity = 0f;
	}

	// Token: 0x170006BC RID: 1724
	// (get) Token: 0x060018E5 RID: 6373 RVA: 0x000A8830 File Offset: 0x000A6A30
	public bool IsWithinConstraints
	{
		get
		{
			return this.rawValue >= this.min && this.rawValue <= this.max;
		}
	}

	// Token: 0x170006BD RID: 1725
	// (get) Token: 0x060018E6 RID: 6374 RVA: 0x000A8853 File Offset: 0x000A6A53
	public bool IsSpringing
	{
		get
		{
			return this.springTime >= 0f;
		}
	}

	// Token: 0x04000ED8 RID: 3800
	private float min;

	// Token: 0x04000ED9 RID: 3801
	private float max;

	// Token: 0x04000EDA RID: 3802
	private float range;

	// Token: 0x04000EDB RID: 3803
	private float rawValue;

	// Token: 0x04000EDD RID: 3805
	private bool resetVelocity = true;

	// Token: 0x04000EDE RID: 3806
	private float previousRawValue;

	// Token: 0x04000EDF RID: 3807
	private InertialValue.SpringTarget springTarget;

	// Token: 0x04000EE1 RID: 3809
	private float springTime = -1f;

	// Token: 0x04000EE2 RID: 3810
	private float springOrigin;

	// Token: 0x04000EE3 RID: 3811
	private const float Inertia = 0.55f;

	// Token: 0x04000EE4 RID: 3812
	private const float SpringDuration = 0.45f;

	// Token: 0x02000237 RID: 567
	private enum SpringTarget
	{
		// Token: 0x04000EE6 RID: 3814
		None,
		// Token: 0x04000EE7 RID: 3815
		Min,
		// Token: 0x04000EE8 RID: 3816
		Max,
		// Token: 0x04000EE9 RID: 3817
		Absolute
	}
}
