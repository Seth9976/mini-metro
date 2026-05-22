using System;
using UnityEngine;

// Token: 0x02000094 RID: 148
public class ScalePathTweenProperty : AbstractTweenProperty
{
	// Token: 0x06000461 RID: 1121 RVA: 0x00013209 File Offset: 0x00011409
	public ScalePathTweenProperty(GoSpline path, bool isRelative = false)
		: base(isRelative)
	{
		this._path = path;
	}

	// Token: 0x06000462 RID: 1122 RVA: 0x00012869 File Offset: 0x00010A69
	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	// Token: 0x06000463 RID: 1123 RVA: 0x00013219 File Offset: 0x00011419
	public override bool Equals(object obj)
	{
		return base.Equals(obj) || obj.GetType() == typeof(ScaleTweenProperty);
	}

	// Token: 0x06000464 RID: 1124 RVA: 0x0001323C File Offset: 0x0001143C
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
			return;
		}
		this._startValue = this._target.localScale;
	}

	// Token: 0x06000465 RID: 1125 RVA: 0x000132C0 File Offset: 0x000114C0
	public override void tick(float totalElapsedTime)
	{
		float num = this._easeFunction(totalElapsedTime, 0f, 1f, this._ownerTween.duration);
		Vector3 vector = this._path.getPointOnPath(num);
		if (this._isRelative)
		{
			vector += this._startValue;
		}
		this._target.localScale = vector;
	}

	// Token: 0x04000282 RID: 642
	protected Transform _target;

	// Token: 0x04000283 RID: 643
	protected Vector3 _startValue;

	// Token: 0x04000284 RID: 644
	private GoSpline _path;
}
