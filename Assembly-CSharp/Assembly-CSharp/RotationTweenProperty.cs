using System;
using UnityEngine;

// Token: 0x02000093 RID: 147
public class RotationTweenProperty : AbstractVector3TweenProperty
{
	// Token: 0x170000A9 RID: 169
	// (get) Token: 0x0600045B RID: 1115 RVA: 0x00012FF3 File Offset: 0x000111F3
	public bool useLocalRotation
	{
		get
		{
			return this._useLocalRotation;
		}
	}

	// Token: 0x0600045C RID: 1116 RVA: 0x00012FFB File Offset: 0x000111FB
	public RotationTweenProperty(Vector3 endValue, bool isRelative = false, bool useLocalRotation = false)
		: base(endValue, isRelative)
	{
		this._useLocalRotation = useLocalRotation;
	}

	// Token: 0x0600045D RID: 1117 RVA: 0x00012869 File Offset: 0x00010A69
	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	// Token: 0x0600045E RID: 1118 RVA: 0x0001300C File Offset: 0x0001120C
	public override bool Equals(object obj)
	{
		if (base.Equals(obj))
		{
			return this._useLocalRotation == ((RotationTweenProperty)obj)._useLocalRotation;
		}
		EulerAnglesTweenProperty eulerAnglesTweenProperty = obj as EulerAnglesTweenProperty;
		return eulerAnglesTweenProperty != null && this._useLocalRotation == eulerAnglesTweenProperty.useLocalEulers;
	}

	// Token: 0x0600045F RID: 1119 RVA: 0x00013050 File Offset: 0x00011250
	public override void prepareForUse()
	{
		this._target = this._ownerTween.target as Transform;
		this._endValue = this._originalEndValue;
		if (this._ownerTween.isFrom)
		{
			this._startValue = this._endValue;
			if (this._useLocalRotation)
			{
				this._endValue = this._target.localRotation.eulerAngles;
			}
			else
			{
				this._endValue = this._target.rotation.eulerAngles;
			}
		}
		else if (this._useLocalRotation)
		{
			this._startValue = this._target.localRotation.eulerAngles;
		}
		else
		{
			this._startValue = this._target.rotation.eulerAngles;
		}
		if (this._isRelative && !this._ownerTween.isFrom)
		{
			this._diffValue = this._startValue + this._endValue;
			return;
		}
		this._diffValue = new Vector3(Mathf.DeltaAngle(this._startValue.x, this._endValue.x), Mathf.DeltaAngle(this._startValue.y, this._endValue.y), Mathf.DeltaAngle(this._startValue.z, this._endValue.z));
	}

	// Token: 0x06000460 RID: 1120 RVA: 0x0001319C File Offset: 0x0001139C
	public override void tick(float totalElapsedTime)
	{
		float num = this._easeFunction(totalElapsedTime, 0f, 1f, this._ownerTween.duration);
		Vector3 vector = GoTweenUtils.unclampedVector3Lerp(this._startValue, this._diffValue, num);
		if (this._useLocalRotation)
		{
			this._target.localRotation = Quaternion.Euler(vector);
			return;
		}
		this._target.rotation = Quaternion.Euler(vector);
	}

	// Token: 0x04000281 RID: 641
	private bool _useLocalRotation;
}
