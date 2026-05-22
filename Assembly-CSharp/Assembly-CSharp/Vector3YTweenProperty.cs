using System;
using UnityEngine;

// Token: 0x02000087 RID: 135
public class Vector3YTweenProperty : Vector3XTweenProperty
{
	// Token: 0x06000414 RID: 1044 RVA: 0x00011DBF File Offset: 0x0000FFBF
	public Vector3YTweenProperty(string propertyName, float endValue, bool isRelative = false)
		: base(propertyName, endValue, isRelative)
	{
	}

	// Token: 0x06000415 RID: 1045 RVA: 0x00011DCC File Offset: 0x0000FFCC
	public override void prepareForUse()
	{
		this._getter = GoTweenUtils.getterForProperty<Func<Vector3>>(this._ownerTween.target, base.propertyName);
		this._endValue = this._originalEndValue;
		if (this._ownerTween.isFrom)
		{
			this._startValue = this._endValue;
			this._endValue = this._getter().y;
		}
		else
		{
			this._startValue = this._getter().y;
		}
		if (this._isRelative && !this._ownerTween.isFrom)
		{
			this._diffValue = this._endValue;
			return;
		}
		this._diffValue = this._endValue - this._startValue;
	}

	// Token: 0x06000416 RID: 1046 RVA: 0x00011E80 File Offset: 0x00010080
	public override void tick(float totalElapsedTime)
	{
		Vector3 vector = this._getter();
		vector.y = this._easeFunction(totalElapsedTime, this._startValue, this._diffValue, this._ownerTween.duration);
		this._setter(vector);
	}
}
