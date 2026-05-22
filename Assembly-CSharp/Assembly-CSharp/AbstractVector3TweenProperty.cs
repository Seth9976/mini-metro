using System;
using UnityEngine;

// Token: 0x0200007D RID: 125
public abstract class AbstractVector3TweenProperty : AbstractTweenProperty
{
	// Token: 0x060003DD RID: 989 RVA: 0x000111DE File Offset: 0x0000F3DE
	public AbstractVector3TweenProperty()
		: base(false)
	{
	}

	// Token: 0x060003DE RID: 990 RVA: 0x000112FE File Offset: 0x0000F4FE
	public AbstractVector3TweenProperty(Vector3 endValue, bool isRelative = false)
		: base(isRelative)
	{
		this._originalEndValue = endValue;
	}

	// Token: 0x060003DF RID: 991 RVA: 0x000111F7 File Offset: 0x0000F3F7
	public override bool validateTarget(object target)
	{
		return target is Transform;
	}

	// Token: 0x060003E0 RID: 992 RVA: 0x0001130E File Offset: 0x0000F50E
	public override void prepareForUse()
	{
		if (this._isRelative && !this._ownerTween.isFrom)
		{
			this._diffValue = this._endValue;
			return;
		}
		this._diffValue = this._endValue - this._startValue;
	}

	// Token: 0x060003E1 RID: 993 RVA: 0x00011349 File Offset: 0x0000F549
	public void resetWithNewEndValue(Vector3 endValue)
	{
		this._originalEndValue = endValue;
		this.prepareForUse();
	}

	// Token: 0x04000234 RID: 564
	protected Transform _target;

	// Token: 0x04000235 RID: 565
	protected Vector3 _originalEndValue;

	// Token: 0x04000236 RID: 566
	protected Vector3 _startValue;

	// Token: 0x04000237 RID: 567
	protected Vector3 _endValue;

	// Token: 0x04000238 RID: 568
	protected Vector3 _diffValue;
}
