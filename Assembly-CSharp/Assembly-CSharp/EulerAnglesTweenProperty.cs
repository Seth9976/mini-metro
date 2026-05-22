using System;
using UnityEngine;

// Token: 0x0200008E RID: 142
public class EulerAnglesTweenProperty : AbstractVector3TweenProperty
{
	// Token: 0x170000A5 RID: 165
	// (get) Token: 0x0600043E RID: 1086 RVA: 0x00012850 File Offset: 0x00010A50
	public bool useLocalEulers
	{
		get
		{
			return this._useLocalEulers;
		}
	}

	// Token: 0x0600043F RID: 1087 RVA: 0x00012858 File Offset: 0x00010A58
	public EulerAnglesTweenProperty(Vector3 endValue, bool isRelative = false, bool useLocalEulers = false)
		: base(endValue, isRelative)
	{
		this._useLocalEulers = useLocalEulers;
	}

	// Token: 0x06000440 RID: 1088 RVA: 0x00012869 File Offset: 0x00010A69
	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	// Token: 0x06000441 RID: 1089 RVA: 0x00012874 File Offset: 0x00010A74
	public override bool Equals(object obj)
	{
		if (base.Equals(obj))
		{
			return this._useLocalEulers == ((EulerAnglesTweenProperty)obj)._useLocalEulers;
		}
		RotationTweenProperty rotationTweenProperty = obj as RotationTweenProperty;
		return rotationTweenProperty != null && this._useLocalEulers == rotationTweenProperty.useLocalRotation;
	}

	// Token: 0x06000442 RID: 1090 RVA: 0x000128B8 File Offset: 0x00010AB8
	public override void prepareForUse()
	{
		this._target = this._ownerTween.target as Transform;
		this._endValue = this._originalEndValue;
		if (this._ownerTween.isFrom)
		{
			this._startValue = this._endValue;
			if (this._useLocalEulers)
			{
				this._endValue = this._target.localEulerAngles;
			}
			else
			{
				this._endValue = this._target.eulerAngles;
			}
		}
		else if (this._useLocalEulers)
		{
			this._startValue = this._target.localEulerAngles;
		}
		else
		{
			this._startValue = this._target.eulerAngles;
		}
		base.prepareForUse();
	}

	// Token: 0x06000443 RID: 1091 RVA: 0x00012960 File Offset: 0x00010B60
	public override void tick(float totalElapsedTime)
	{
		float num = this._easeFunction(totalElapsedTime, 0f, 1f, this._ownerTween.duration);
		Vector3 vector = GoTweenUtils.unclampedVector3Lerp(this._startValue, this._diffValue, num);
		if (this._useLocalEulers)
		{
			this._target.localEulerAngles = vector;
			return;
		}
		this._target.eulerAngles = vector;
	}

	// Token: 0x04000276 RID: 630
	private bool _useLocalEulers;
}
