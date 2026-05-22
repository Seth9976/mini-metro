using System;
using UnityEngine;

// Token: 0x02000089 RID: 137
public class Vector4TweenProperty : AbstractTweenProperty, IGenericProperty
{
	// Token: 0x1700009B RID: 155
	// (get) Token: 0x0600041A RID: 1050 RVA: 0x00011FD3 File Offset: 0x000101D3
	// (set) Token: 0x0600041B RID: 1051 RVA: 0x00011FDB File Offset: 0x000101DB
	public string propertyName { get; private set; }

	// Token: 0x0600041C RID: 1052 RVA: 0x00011FE4 File Offset: 0x000101E4
	public Vector4TweenProperty(string propertyName, Vector4 endValue, bool isRelative = false)
		: base(isRelative)
	{
		this.propertyName = propertyName;
		this._originalEndValue = endValue;
	}

	// Token: 0x0600041D RID: 1053 RVA: 0x00011FFB File Offset: 0x000101FB
	public override bool validateTarget(object target)
	{
		this._setter = GoTweenUtils.setterForProperty<Action<Vector4>>(target, this.propertyName);
		return this._setter != null;
	}

	// Token: 0x0600041E RID: 1054 RVA: 0x00012018 File Offset: 0x00010218
	public override void prepareForUse()
	{
		Func<Vector4> func = GoTweenUtils.getterForProperty<Func<Vector4>>(this._ownerTween.target, this.propertyName);
		this._endValue = this._originalEndValue;
		if (this._ownerTween.isFrom)
		{
			this._endValue = this._startValue;
			this._endValue = func();
		}
		else
		{
			this._startValue = func();
		}
		if (this._isRelative && !this._ownerTween.isFrom)
		{
			this._diffValue = this._endValue;
			return;
		}
		this._diffValue = this._endValue - this._startValue;
	}

	// Token: 0x0600041F RID: 1055 RVA: 0x000120B4 File Offset: 0x000102B4
	public override void tick(float totalElapsedTime)
	{
		float num = this._easeFunction(totalElapsedTime, 0f, 1f, this._ownerTween.duration);
		Vector4 vector = GoTweenUtils.unclampedVector4Lerp(this._startValue, this._diffValue, num);
		this._setter(vector);
	}

	// Token: 0x04000262 RID: 610
	private Action<Vector4> _setter;

	// Token: 0x04000263 RID: 611
	protected Vector4 _originalEndValue;

	// Token: 0x04000264 RID: 612
	protected Vector4 _startValue;

	// Token: 0x04000265 RID: 613
	protected Vector4 _endValue;

	// Token: 0x04000266 RID: 614
	protected Vector4 _diffValue;
}
