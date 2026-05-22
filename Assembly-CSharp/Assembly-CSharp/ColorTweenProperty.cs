using System;
using UnityEngine;

// Token: 0x0200007F RID: 127
public class ColorTweenProperty : AbstractColorTweenProperty, IGenericProperty
{
	// Token: 0x17000093 RID: 147
	// (get) Token: 0x060003E9 RID: 1001 RVA: 0x000115E6 File Offset: 0x0000F7E6
	// (set) Token: 0x060003EA RID: 1002 RVA: 0x000115EE File Offset: 0x0000F7EE
	public string propertyName { get; private set; }

	// Token: 0x060003EB RID: 1003 RVA: 0x000115F7 File Offset: 0x0000F7F7
	public ColorTweenProperty(string propertyName, Color endValue, bool isRelative = false)
		: base(endValue, isRelative)
	{
		this.propertyName = propertyName;
	}

	// Token: 0x060003EC RID: 1004 RVA: 0x00011608 File Offset: 0x0000F808
	public override bool validateTarget(object target)
	{
		this._setter = GoTweenUtils.setterForProperty<Action<Color>>(target, this.propertyName);
		return this._setter != null;
	}

	// Token: 0x060003ED RID: 1005 RVA: 0x00011628 File Offset: 0x0000F828
	public override void prepareForUse()
	{
		Func<Color> func = GoTweenUtils.getterForProperty<Func<Color>>(this._ownerTween.target, this.propertyName);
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
		base.prepareForUse();
	}

	// Token: 0x060003EE RID: 1006 RVA: 0x00011694 File Offset: 0x0000F894
	public override void tick(float totalElapsedTime)
	{
		float num = this._easeFunction(totalElapsedTime, 0f, 1f, this._ownerTween.duration);
		Color color = GoTweenUtils.unclampedColorLerp(this._startValue, this._diffValue, num);
		this._setter(color);
	}

	// Token: 0x04000241 RID: 577
	private Action<Color> _setter;
}
