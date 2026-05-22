using System;
using UnityEngine;

// Token: 0x02000088 RID: 136
public class Vector3ZTweenProperty : Vector3XTweenProperty
{
	// Token: 0x06000417 RID: 1047 RVA: 0x00011DBF File Offset: 0x0000FFBF
	public Vector3ZTweenProperty(string propertyName, float endValue, bool isRelative = false)
		: base(propertyName, endValue, isRelative)
	{
	}

	// Token: 0x06000418 RID: 1048 RVA: 0x00011ED0 File Offset: 0x000100D0
	public override void prepareForUse()
	{
		this._getter = GoTweenUtils.getterForProperty<Func<Vector3>>(this._ownerTween.target, base.propertyName);
		this._endValue = this._originalEndValue;
		if (this._ownerTween.isFrom)
		{
			this._startValue = this._endValue;
			this._endValue = this._getter().z;
		}
		else
		{
			this._startValue = this._getter().z;
		}
		if (this._isRelative && !this._ownerTween.isFrom)
		{
			this._diffValue = this._endValue;
			return;
		}
		this._diffValue = this._endValue - this._startValue;
	}

	// Token: 0x06000419 RID: 1049 RVA: 0x00011F84 File Offset: 0x00010184
	public override void tick(float totalElapsedTime)
	{
		Vector3 vector = this._getter();
		vector.z = this._easeFunction(totalElapsedTime, this._startValue, this._diffValue, this._ownerTween.duration);
		this._setter(vector);
	}
}
