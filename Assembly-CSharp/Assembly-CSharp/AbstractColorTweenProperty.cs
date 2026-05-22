using System;
using UnityEngine;

// Token: 0x0200007A RID: 122
public abstract class AbstractColorTweenProperty : AbstractTweenProperty
{
	// Token: 0x060003CB RID: 971 RVA: 0x000110C0 File Offset: 0x0000F2C0
	public AbstractColorTweenProperty(Color endValue, bool isRelative)
		: base(isRelative)
	{
		this._originalEndValue = endValue;
	}

	// Token: 0x060003CC RID: 972 RVA: 0x000110D0 File Offset: 0x0000F2D0
	public override bool validateTarget(object target)
	{
		return target is Material || target is GameObject || target is Transform || target is Renderer;
	}

	// Token: 0x060003CD RID: 973 RVA: 0x000110F8 File Offset: 0x0000F2F8
	public override void init(GoTween owner)
	{
		if (owner.target is Material)
		{
			this._target = (Material)owner.target;
		}
		else if (owner.target is GameObject)
		{
			this._target = ((GameObject)owner.target).GetComponent<Renderer>().material;
		}
		else if (owner.target is Transform)
		{
			this._target = ((Transform)owner.target).GetComponent<Renderer>().material;
		}
		else if (owner.target is Renderer)
		{
			this._target = ((Renderer)owner.target).material;
		}
		base.init(owner);
	}

	// Token: 0x060003CE RID: 974 RVA: 0x000111A3 File Offset: 0x0000F3A3
	public override void prepareForUse()
	{
		if (this._isRelative && !this._ownerTween.isFrom)
		{
			this._diffValue = this._endValue;
			return;
		}
		this._diffValue = this._endValue - this._startValue;
	}

	// Token: 0x04000227 RID: 551
	protected Material _target;

	// Token: 0x04000228 RID: 552
	protected Color _originalEndValue;

	// Token: 0x04000229 RID: 553
	protected Color _startValue;

	// Token: 0x0400022A RID: 554
	protected Color _endValue;

	// Token: 0x0400022B RID: 555
	protected Color _diffValue;
}
