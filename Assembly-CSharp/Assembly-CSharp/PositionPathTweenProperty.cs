using System;
using UnityEngine;

// Token: 0x02000090 RID: 144
public class PositionPathTweenProperty : AbstractTweenProperty
{
	// Token: 0x170000A6 RID: 166
	// (get) Token: 0x06000449 RID: 1097 RVA: 0x00012AB4 File Offset: 0x00010CB4
	public bool useLocalPosition
	{
		get
		{
			return this._useLocalPosition;
		}
	}

	// Token: 0x0600044A RID: 1098 RVA: 0x00012ABC File Offset: 0x00010CBC
	public PositionPathTweenProperty(GoSpline path, bool isRelative = false, bool useLocalPosition = false, GoLookAtType lookAtType = GoLookAtType.None, Transform lookTarget = null)
		: base(isRelative)
	{
		this._path = path;
		this._useLocalPosition = useLocalPosition;
		this._lookAtType = lookAtType;
		this._lookTarget = lookTarget;
	}

	// Token: 0x0600044B RID: 1099 RVA: 0x00012869 File Offset: 0x00010A69
	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	// Token: 0x0600044C RID: 1100 RVA: 0x00012AE4 File Offset: 0x00010CE4
	public override bool Equals(object obj)
	{
		if (base.Equals(obj))
		{
			return this._useLocalPosition == ((PositionPathTweenProperty)obj)._useLocalPosition;
		}
		PositionTweenProperty positionTweenProperty = obj as PositionTweenProperty;
		return positionTweenProperty != null && this._useLocalPosition == positionTweenProperty.useLocalPosition;
	}

	// Token: 0x0600044D RID: 1101 RVA: 0x00012B28 File Offset: 0x00010D28
	public override void prepareForUse()
	{
		this._target = this._ownerTween.target as Transform;
		if (this._ownerTween.isFrom)
		{
			this._path.reverseNodes();
		}
		else
		{
			this._path.unreverseNodes();
		}
		this._path.buildPath();
		if (this._ownerTween.isFrom)
		{
			this._startValue = this._path.getLastNode();
		}
		else if (this._useLocalPosition)
		{
			this._startValue = this._target.localPosition;
		}
		else
		{
			this._startValue = this._target.position;
		}
		if (this._lookAtType == GoLookAtType.TargetTransform && this._lookTarget == null)
		{
			this._lookAtType = GoLookAtType.None;
		}
		this._smoothedRotation = this._target.rotation;
	}

	// Token: 0x0600044E RID: 1102 RVA: 0x00012BFC File Offset: 0x00010DFC
	public override void tick(float totalElapsedTime)
	{
		float num = this._easeFunction(totalElapsedTime, 0f, 1f, this._ownerTween.duration);
		Vector3 vector = this._path.getPointOnPath(num);
		if (this._isRelative)
		{
			vector += this._startValue;
		}
		GoLookAtType lookAtType = this._lookAtType;
		if (lookAtType != GoLookAtType.NextPathNode)
		{
			if (lookAtType == GoLookAtType.TargetTransform)
			{
				this._target.LookAt(this._lookTarget, Vector3.up);
			}
		}
		else
		{
			this._smoothedRotation.smoothValue = (vector.Equals(this._target.position) ? Quaternion.identity : Quaternion.LookRotation(vector - this._target.position));
			this._target.rotation = this._smoothedRotation.smoothValue;
		}
		if (this._useLocalPosition)
		{
			this._target.localPosition = vector;
			return;
		}
		this._target.position = vector;
	}

	// Token: 0x04000278 RID: 632
	protected bool _useLocalPosition;

	// Token: 0x04000279 RID: 633
	protected Transform _target;

	// Token: 0x0400027A RID: 634
	protected Vector3 _startValue;

	// Token: 0x0400027B RID: 635
	private GoSpline _path;

	// Token: 0x0400027C RID: 636
	private GoLookAtType _lookAtType;

	// Token: 0x0400027D RID: 637
	private Transform _lookTarget;

	// Token: 0x0400027E RID: 638
	private GoSmoothedQuaternion _smoothedRotation;
}
