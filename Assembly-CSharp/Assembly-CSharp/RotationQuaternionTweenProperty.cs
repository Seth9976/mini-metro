using System;
using UnityEngine;

// Token: 0x02000092 RID: 146
public class RotationQuaternionTweenProperty : AbstractQuaternionTweenProperty
{
	// Token: 0x170000A8 RID: 168
	// (get) Token: 0x06000455 RID: 1109 RVA: 0x00012EAF File Offset: 0x000110AF
	public bool useLocalRotation
	{
		get
		{
			return this._useLocalRotation;
		}
	}

	// Token: 0x06000456 RID: 1110 RVA: 0x00012EB7 File Offset: 0x000110B7
	public RotationQuaternionTweenProperty(Quaternion endValue, bool isRelative = false, bool useLocalRotation = false)
		: base(endValue, isRelative)
	{
		this._useLocalRotation = useLocalRotation;
	}

	// Token: 0x06000457 RID: 1111 RVA: 0x00012869 File Offset: 0x00010A69
	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	// Token: 0x06000458 RID: 1112 RVA: 0x00012EC8 File Offset: 0x000110C8
	public override bool Equals(object obj)
	{
		return base.Equals(obj) && this._useLocalRotation == ((RotationQuaternionTweenProperty)obj)._useLocalRotation;
	}

	// Token: 0x06000459 RID: 1113 RVA: 0x00012EE8 File Offset: 0x000110E8
	public override void prepareForUse()
	{
		this._target = this._ownerTween.target as Transform;
		this._endValue = this._originalEndValue;
		if (this._ownerTween.isFrom)
		{
			this._startValue = this._endValue;
			if (this._useLocalRotation)
			{
				this._endValue = this._target.localRotation;
			}
			else
			{
				this._endValue = this._target.rotation;
			}
		}
		else if (this._useLocalRotation)
		{
			this._startValue = this._target.localRotation;
		}
		else
		{
			this._startValue = this._target.rotation;
		}
		base.prepareForUse();
	}

	// Token: 0x0600045A RID: 1114 RVA: 0x00012F90 File Offset: 0x00011190
	public override void tick(float totalElapsedTime)
	{
		float num = this._easeFunction(totalElapsedTime, 0f, 1f, this._ownerTween.duration);
		Quaternion quaternion = Quaternion.Slerp(this._startValue, this._endValue, num);
		if (this._useLocalRotation)
		{
			this._target.localRotation = quaternion;
			return;
		}
		this._target.rotation = quaternion;
	}

	// Token: 0x04000280 RID: 640
	private bool _useLocalRotation;
}
