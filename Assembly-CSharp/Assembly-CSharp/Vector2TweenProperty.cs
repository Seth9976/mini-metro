using System;
using UnityEngine;

// Token: 0x02000083 RID: 131
public class Vector2TweenProperty : AbstractTweenProperty, IGenericProperty
{
	// Token: 0x17000097 RID: 151
	// (get) Token: 0x060003FC RID: 1020 RVA: 0x00011922 File Offset: 0x0000FB22
	// (set) Token: 0x060003FD RID: 1021 RVA: 0x0001192A File Offset: 0x0000FB2A
	public string propertyName { get; private set; }

	// Token: 0x060003FE RID: 1022 RVA: 0x00011933 File Offset: 0x0000FB33
	public Vector2TweenProperty(string propertyName, Vector2 endValue, bool isRelative = false)
		: base(isRelative)
	{
		this.propertyName = propertyName;
		this._originalEndValue = endValue;
	}

	// Token: 0x060003FF RID: 1023 RVA: 0x0001194A File Offset: 0x0000FB4A
	public override bool validateTarget(object target)
	{
		this._setter = GoTweenUtils.setterForProperty<Action<Vector2>>(target, this.propertyName);
		return this._setter != null;
	}

	// Token: 0x06000400 RID: 1024 RVA: 0x00011968 File Offset: 0x0000FB68
	public override void prepareForUse()
	{
		Func<Vector2> func = GoTweenUtils.getterForProperty<Func<Vector2>>(this._ownerTween.target, this.propertyName);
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
		if (this._isRelative && !this._ownerTween.isFrom)
		{
			this._diffValue = this._endValue;
			return;
		}
		this._diffValue = this._endValue - this._startValue;
	}

	// Token: 0x06000401 RID: 1025 RVA: 0x00011A04 File Offset: 0x0000FC04
	public override void tick(float totalElapsedTime)
	{
		float num = this._easeFunction(totalElapsedTime, 0f, 1f, this._ownerTween.duration);
		Vector2 vector = GoTweenUtils.unclampedVector2Lerp(this._startValue, this._diffValue, num);
		this._setter(vector);
	}

	// Token: 0x0400024F RID: 591
	private Action<Vector2> _setter;

	// Token: 0x04000250 RID: 592
	protected Vector2 _originalEndValue;

	// Token: 0x04000251 RID: 593
	protected Vector2 _startValue;

	// Token: 0x04000252 RID: 594
	protected Vector2 _endValue;

	// Token: 0x04000253 RID: 595
	protected Vector2 _diffValue;
}
