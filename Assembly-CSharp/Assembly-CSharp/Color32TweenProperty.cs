using System;
using UnityEngine;

// Token: 0x0200007E RID: 126
public class Color32TweenProperty : AbstractTweenProperty, IGenericProperty
{
	// Token: 0x17000092 RID: 146
	// (get) Token: 0x060003E2 RID: 994 RVA: 0x00011358 File Offset: 0x0000F558
	// (set) Token: 0x060003E3 RID: 995 RVA: 0x00011360 File Offset: 0x0000F560
	public string propertyName { get; private set; }

	// Token: 0x060003E4 RID: 996 RVA: 0x00011369 File Offset: 0x0000F569
	public Color32TweenProperty(string propertyName, Color32 endValue, bool isRelative = false)
		: base(isRelative)
	{
		this._originalEndValue = endValue;
		this.propertyName = propertyName;
	}

	// Token: 0x060003E5 RID: 997 RVA: 0x0001138C File Offset: 0x0000F58C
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

	// Token: 0x060003E6 RID: 998 RVA: 0x00011437 File Offset: 0x0000F637
	public override bool validateTarget(object target)
	{
		this._setter = GoTweenUtils.setterForProperty<Action<Color32>>(target, this.propertyName);
		return this._setter != null;
	}

	// Token: 0x060003E7 RID: 999 RVA: 0x00011454 File Offset: 0x0000F654
	public override void prepareForUse()
	{
		Func<Color32> func = GoTweenUtils.getterForProperty<Func<Color32>>(this._ownerTween.target, this.propertyName);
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
			this._diffValue[0] = (int)this._endValue.r;
			this._diffValue[1] = (int)this._endValue.g;
			this._diffValue[2] = (int)this._endValue.b;
			this._diffValue[3] = (int)this._endValue.a;
			return;
		}
		this._diffValue[0] = (int)(this._endValue.r - this._startValue.r);
		this._diffValue[1] = (int)(this._endValue.g - this._startValue.g);
		this._diffValue[2] = (int)(this._endValue.b - this._startValue.b);
		this._diffValue[3] = (int)(this._endValue.a - this._startValue.a);
	}

	// Token: 0x060003E8 RID: 1000 RVA: 0x00011598 File Offset: 0x0000F798
	public override void tick(float totalElapsedTime)
	{
		float num = this._easeFunction(totalElapsedTime, 0f, 1f, this._ownerTween.duration);
		Color32 color = GoTweenUtils.unclampedColor32Lerp(this._startValue, this._diffValue, num);
		this._setter(color);
	}

	// Token: 0x04000239 RID: 569
	protected Material _target;

	// Token: 0x0400023A RID: 570
	protected Color32 _originalEndValue;

	// Token: 0x0400023B RID: 571
	protected Color32 _startValue;

	// Token: 0x0400023C RID: 572
	protected Color32 _endValue;

	// Token: 0x0400023D RID: 573
	protected int[] _diffValue = new int[4];

	// Token: 0x0400023F RID: 575
	private Action<Color32> _setter;
}
