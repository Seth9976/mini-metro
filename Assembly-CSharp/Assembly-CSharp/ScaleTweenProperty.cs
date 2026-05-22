using System;
using UnityEngine;

// Token: 0x02000095 RID: 149
public class ScaleTweenProperty : AbstractVector3TweenProperty
{
	// Token: 0x06000466 RID: 1126 RVA: 0x0001331D File Offset: 0x0001151D
	public ScaleTweenProperty(Vector3 endValue, bool isRelative = false)
		: base(endValue, isRelative)
	{
	}

	// Token: 0x06000467 RID: 1127 RVA: 0x00012869 File Offset: 0x00010A69
	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	// Token: 0x06000468 RID: 1128 RVA: 0x00013327 File Offset: 0x00011527
	public override bool Equals(object obj)
	{
		return base.Equals(obj) || obj.GetType() == typeof(ScalePathTweenProperty);
	}

	// Token: 0x06000469 RID: 1129 RVA: 0x0001334C File Offset: 0x0001154C
	public override void prepareForUse()
	{
		this._target = this._ownerTween.target as Transform;
		this._endValue = this._originalEndValue;
		if (this._ownerTween.isFrom)
		{
			this._startValue = this._endValue;
			this._endValue = this._target.localScale;
		}
		else
		{
			this._startValue = this._target.localScale;
		}
		base.prepareForUse();
	}

	// Token: 0x0600046A RID: 1130 RVA: 0x000133C0 File Offset: 0x000115C0
	public override void tick(float totalElapsedTime)
	{
		float num = this._easeFunction(totalElapsedTime, 0f, 1f, this._ownerTween.duration);
		this._target.localScale = GoTweenUtils.unclampedVector3Lerp(this._startValue, this._diffValue, num);
	}
}
