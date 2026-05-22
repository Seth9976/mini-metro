using System;
using UnityEngine;

// Token: 0x0200008F RID: 143
public class MaterialColorTweenProperty : AbstractColorTweenProperty
{
	// Token: 0x06000444 RID: 1092 RVA: 0x000129C3 File Offset: 0x00010BC3
	public MaterialColorTweenProperty(Color endValue, string colorName = "_Color", bool isRelative = false)
		: base(endValue, isRelative)
	{
		this._materialColorName = colorName;
	}

	// Token: 0x06000445 RID: 1093 RVA: 0x00012869 File Offset: 0x00010A69
	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	// Token: 0x06000446 RID: 1094 RVA: 0x000129D4 File Offset: 0x00010BD4
	public override bool Equals(object obj)
	{
		return base.Equals(obj) && this._materialColorName == ((MaterialColorTweenProperty)obj)._materialColorName;
	}

	// Token: 0x06000447 RID: 1095 RVA: 0x000129F8 File Offset: 0x00010BF8
	public override void prepareForUse()
	{
		this._endValue = this._originalEndValue;
		if (this._ownerTween.isFrom)
		{
			this._startValue = this._endValue;
			this._endValue = this._target.GetColor(this._materialColorName);
		}
		else
		{
			this._startValue = this._target.GetColor(this._materialColorName);
		}
		base.prepareForUse();
	}

	// Token: 0x06000448 RID: 1096 RVA: 0x00012A60 File Offset: 0x00010C60
	public override void tick(float totalElapsedTime)
	{
		float num = this._easeFunction(totalElapsedTime, 0f, 1f, this._ownerTween.duration);
		Color color = GoTweenUtils.unclampedColorLerp(this._startValue, this._diffValue, num);
		this._target.SetColor(this._materialColorName, color);
	}

	// Token: 0x04000277 RID: 631
	private string _materialColorName;
}
