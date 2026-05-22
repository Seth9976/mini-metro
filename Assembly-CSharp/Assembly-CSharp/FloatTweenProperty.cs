using System;

// Token: 0x02000080 RID: 128
public class FloatTweenProperty : AbstractTweenProperty, IGenericProperty
{
	// Token: 0x17000094 RID: 148
	// (get) Token: 0x060003EF RID: 1007 RVA: 0x000116E2 File Offset: 0x0000F8E2
	// (set) Token: 0x060003F0 RID: 1008 RVA: 0x000116EA File Offset: 0x0000F8EA
	public string propertyName { get; private set; }

	// Token: 0x060003F1 RID: 1009 RVA: 0x000116F3 File Offset: 0x0000F8F3
	public FloatTweenProperty(string propertyName, float endValue, bool isRelative = false)
		: base(isRelative)
	{
		this.propertyName = propertyName;
		this._originalEndValue = endValue;
	}

	// Token: 0x060003F2 RID: 1010 RVA: 0x0001170A File Offset: 0x0000F90A
	public override bool validateTarget(object target)
	{
		this._setter = GoTweenUtils.setterForProperty<Action<float>>(target, this.propertyName);
		return this._setter != null;
	}

	// Token: 0x060003F3 RID: 1011 RVA: 0x00011728 File Offset: 0x0000F928
	public override void prepareForUse()
	{
		Func<float> func = GoTweenUtils.getterForProperty<Func<float>>(this._ownerTween.target, this.propertyName);
		this._endValue = this._originalEndValue;
		if (this._ownerTween.isFrom)
		{
			this._startValue = this._endValue;
			this._endValue = func();
		}
		else
		{
			this._startValue = func();
		}
		if (this._isRelative && !this._ownerTween.isFrom)
		{
			this._diffValue = this._endValue;
			return;
		}
		this._diffValue = this._endValue - this._startValue;
	}

	// Token: 0x060003F4 RID: 1012 RVA: 0x000117C0 File Offset: 0x0000F9C0
	public override void tick(float totalElapsedTime)
	{
		float num = this._easeFunction(totalElapsedTime, this._startValue, this._diffValue, this._ownerTween.duration);
		this._setter(num);
	}

	// Token: 0x04000243 RID: 579
	private Action<float> _setter;

	// Token: 0x04000244 RID: 580
	protected float _originalEndValue;

	// Token: 0x04000245 RID: 581
	protected float _startValue;

	// Token: 0x04000246 RID: 582
	protected float _endValue;

	// Token: 0x04000247 RID: 583
	protected float _diffValue;
}
