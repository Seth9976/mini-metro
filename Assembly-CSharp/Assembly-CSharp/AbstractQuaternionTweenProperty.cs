using System;
using UnityEngine;

// Token: 0x0200007B RID: 123
public abstract class AbstractQuaternionTweenProperty : AbstractTweenProperty
{
	// Token: 0x060003CF RID: 975 RVA: 0x000111DE File Offset: 0x0000F3DE
	public AbstractQuaternionTweenProperty()
		: base(false)
	{
	}

	// Token: 0x060003D0 RID: 976 RVA: 0x000111E7 File Offset: 0x0000F3E7
	public AbstractQuaternionTweenProperty(Quaternion endValue, bool isRelative = false)
		: base(isRelative)
	{
		this._originalEndValue = endValue;
	}

	// Token: 0x060003D1 RID: 977 RVA: 0x000111F7 File Offset: 0x0000F3F7
	public override bool validateTarget(object target)
	{
		return target is Transform;
	}

	// Token: 0x060003D2 RID: 978 RVA: 0x00011202 File Offset: 0x0000F402
	public override void prepareForUse()
	{
		if (this._isRelative && !this._ownerTween.isFrom)
		{
			this._endValue = this._startValue * this._endValue;
		}
	}

	// Token: 0x0400022C RID: 556
	protected Transform _target;

	// Token: 0x0400022D RID: 557
	protected Quaternion _originalEndValue;

	// Token: 0x0400022E RID: 558
	protected Quaternion _startValue;

	// Token: 0x0400022F RID: 559
	protected Quaternion _endValue;
}
