using System;
using UnityEngine;

// Token: 0x02000085 RID: 133
public class Vector3TweenProperty : AbstractVector3TweenProperty, IGenericProperty
{
	// Token: 0x17000099 RID: 153
	// (get) Token: 0x06000408 RID: 1032 RVA: 0x00011B75 File Offset: 0x0000FD75
	// (set) Token: 0x06000409 RID: 1033 RVA: 0x00011B7D File Offset: 0x0000FD7D
	public string propertyName { get; private set; }

	// Token: 0x0600040A RID: 1034 RVA: 0x00011B86 File Offset: 0x0000FD86
	public Vector3TweenProperty(string propertyName, Vector3 endValue, bool isRelative = false)
		: base(endValue, isRelative)
	{
		this.propertyName = propertyName;
	}

	// Token: 0x0600040B RID: 1035 RVA: 0x00011B97 File Offset: 0x0000FD97
	public override bool validateTarget(object target)
	{
		this._setter = GoTweenUtils.setterForProperty<Action<Vector3>>(target, this.propertyName);
		return this._setter != null;
	}

	// Token: 0x0600040C RID: 1036 RVA: 0x00011BB4 File Offset: 0x0000FDB4
	public override void prepareForUse()
	{
		Func<Vector3> func = GoTweenUtils.getterForProperty<Func<Vector3>>(this._ownerTween.target, this.propertyName);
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

	// Token: 0x0600040D RID: 1037 RVA: 0x00011C20 File Offset: 0x0000FE20
	public override void tick(float totalElapsedTime)
	{
		float num = this._easeFunction(totalElapsedTime, 0f, 1f, this._ownerTween.duration);
		Vector3 vector = GoTweenUtils.unclampedVector3Lerp(this._startValue, this._diffValue, num);
		this._setter(vector);
	}

	// Token: 0x04000259 RID: 601
	private Action<Vector3> _setter;
}
