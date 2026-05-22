using System;
using UnityEngine;

// Token: 0x02000086 RID: 134
public class Vector3XTweenProperty : AbstractVector3TweenProperty, IGenericProperty
{
	// Token: 0x1700009A RID: 154
	// (get) Token: 0x0600040E RID: 1038 RVA: 0x00011C6E File Offset: 0x0000FE6E
	// (set) Token: 0x0600040F RID: 1039 RVA: 0x00011C76 File Offset: 0x0000FE76
	public string propertyName { get; private set; }

	// Token: 0x06000410 RID: 1040 RVA: 0x00011C7F File Offset: 0x0000FE7F
	public Vector3XTweenProperty(string propertyName, float endValue, bool isRelative = false)
	{
		this.propertyName = propertyName;
		this._isRelative = isRelative;
		this._originalEndValue = endValue;
	}

	// Token: 0x06000411 RID: 1041 RVA: 0x00011C9C File Offset: 0x0000FE9C
	public override bool validateTarget(object target)
	{
		this._setter = GoTweenUtils.setterForProperty<Action<Vector3>>(target, this.propertyName);
		return this._setter != null;
	}

	// Token: 0x06000412 RID: 1042 RVA: 0x00011CBC File Offset: 0x0000FEBC
	public override void prepareForUse()
	{
		this._getter = GoTweenUtils.getterForProperty<Func<Vector3>>(this._ownerTween.target, this.propertyName);
		this._endValue = this._originalEndValue;
		if (this._ownerTween.isFrom)
		{
			this._startValue = this._endValue;
			this._endValue = this._getter().x;
		}
		else
		{
			this._startValue = this._getter().x;
		}
		if (this._isRelative && !this._ownerTween.isFrom)
		{
			this._diffValue = this._endValue;
			return;
		}
		this._diffValue = this._endValue - this._startValue;
	}

	// Token: 0x06000413 RID: 1043 RVA: 0x00011D70 File Offset: 0x0000FF70
	public override void tick(float totalElapsedTime)
	{
		Vector3 vector = this._getter();
		vector.x = this._easeFunction(totalElapsedTime, this._startValue, this._diffValue, this._ownerTween.duration);
		this._setter(vector);
	}

	// Token: 0x0400025B RID: 603
	protected Action<Vector3> _setter;

	// Token: 0x0400025C RID: 604
	protected Func<Vector3> _getter;

	// Token: 0x0400025D RID: 605
	protected new float _originalEndValue;

	// Token: 0x0400025E RID: 606
	protected new float _startValue;

	// Token: 0x0400025F RID: 607
	protected new float _endValue;

	// Token: 0x04000260 RID: 608
	protected new float _diffValue;
}
