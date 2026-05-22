using System;
using UnityEngine;

// Token: 0x02000091 RID: 145
public class PositionTweenProperty : AbstractVector3TweenProperty
{
	// Token: 0x170000A7 RID: 167
	// (get) Token: 0x0600044F RID: 1103 RVA: 0x00012CE9 File Offset: 0x00010EE9
	public bool useLocalPosition
	{
		get
		{
			return this._useLocalPosition;
		}
	}

	// Token: 0x06000450 RID: 1104 RVA: 0x00012CF1 File Offset: 0x00010EF1
	public PositionTweenProperty(Vector3 endValue, bool isRelative = false, bool useLocalPosition = false)
		: base(endValue, isRelative)
	{
		this._useLocalPosition = useLocalPosition;
	}

	// Token: 0x06000451 RID: 1105 RVA: 0x00012869 File Offset: 0x00010A69
	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	// Token: 0x06000452 RID: 1106 RVA: 0x00012D04 File Offset: 0x00010F04
	public override bool Equals(object obj)
	{
		if (base.Equals(obj))
		{
			return this._useLocalPosition == ((PositionTweenProperty)obj)._useLocalPosition;
		}
		PositionPathTweenProperty positionPathTweenProperty = obj as PositionPathTweenProperty;
		return positionPathTweenProperty != null && this._useLocalPosition == positionPathTweenProperty.useLocalPosition;
	}

	// Token: 0x06000453 RID: 1107 RVA: 0x00012D48 File Offset: 0x00010F48
	public override void prepareForUse()
	{
		this._target = this._ownerTween.target as Transform;
		this._endValue = this._originalEndValue;
		if (this._ownerTween.isFrom)
		{
			if (this._useLocalPosition)
			{
				if (this._isRelative)
				{
					this._startValue = this._target.localPosition + this._endValue;
				}
				else
				{
					this._startValue = this._endValue;
				}
				this._endValue = this._target.localPosition;
			}
			else
			{
				if (this._isRelative)
				{
					this._startValue = this._target.position + this._endValue;
				}
				else
				{
					this._startValue = this._endValue;
				}
				this._endValue = this._target.position;
			}
		}
		else if (this._useLocalPosition)
		{
			this._startValue = this._target.localPosition;
		}
		else
		{
			this._startValue = this._target.position;
		}
		base.prepareForUse();
	}

	// Token: 0x06000454 RID: 1108 RVA: 0x00012E4C File Offset: 0x0001104C
	public override void tick(float totalElapsedTime)
	{
		float num = this._easeFunction(totalElapsedTime, 0f, 1f, this._ownerTween.duration);
		Vector3 vector = GoTweenUtils.unclampedVector3Lerp(this._startValue, this._diffValue, num);
		if (this._useLocalPosition)
		{
			this._target.localPosition = vector;
			return;
		}
		this._target.position = vector;
	}

	// Token: 0x0400027F RID: 639
	protected bool _useLocalPosition;
}
