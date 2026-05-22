using System;

// Token: 0x02000082 RID: 130
public class IntTweenProperty : AbstractTweenProperty, IGenericProperty
{
	// Token: 0x17000096 RID: 150
	// (get) Token: 0x060003F6 RID: 1014 RVA: 0x000117FD File Offset: 0x0000F9FD
	// (set) Token: 0x060003F7 RID: 1015 RVA: 0x00011805 File Offset: 0x0000FA05
	public string propertyName { get; private set; }

	// Token: 0x060003F8 RID: 1016 RVA: 0x0001180E File Offset: 0x0000FA0E
	public IntTweenProperty(string propertyName, int endValue, bool isRelative = false)
		: base(isRelative)
	{
		this.propertyName = propertyName;
		this._originalEndValue = endValue;
	}

	// Token: 0x060003F9 RID: 1017 RVA: 0x00011825 File Offset: 0x0000FA25
	public override bool validateTarget(object target)
	{
		this._setter = GoTweenUtils.setterForProperty<Action<int>>(target, this.propertyName);
		return this._setter != null;
	}

	// Token: 0x060003FA RID: 1018 RVA: 0x00011844 File Offset: 0x0000FA44
	public override void prepareForUse()
	{
		Func<int> func = GoTweenUtils.getterForProperty<Func<int>>(this._ownerTween.target, this.propertyName);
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

	// Token: 0x060003FB RID: 1019 RVA: 0x000118DC File Offset: 0x0000FADC
	public override void tick(float totalElapsedTime)
	{
		float num = this._easeFunction(totalElapsedTime, (float)this._startValue, (float)this._diffValue, this._ownerTween.duration);
		this._setter((int)Math.Round((double)num));
	}

	// Token: 0x04000249 RID: 585
	private Action<int> _setter;

	// Token: 0x0400024A RID: 586
	protected int _originalEndValue;

	// Token: 0x0400024B RID: 587
	protected int _startValue;

	// Token: 0x0400024C RID: 588
	protected int _endValue;

	// Token: 0x0400024D RID: 589
	protected int _diffValue;
}
