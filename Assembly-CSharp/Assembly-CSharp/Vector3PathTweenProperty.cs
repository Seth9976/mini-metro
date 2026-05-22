using System;
using UnityEngine;

// Token: 0x02000084 RID: 132
public class Vector3PathTweenProperty : AbstractTweenProperty, IGenericProperty
{
	// Token: 0x17000098 RID: 152
	// (get) Token: 0x06000402 RID: 1026 RVA: 0x00011A52 File Offset: 0x0000FC52
	// (set) Token: 0x06000403 RID: 1027 RVA: 0x00011A5A File Offset: 0x0000FC5A
	public string propertyName { get; private set; }

	// Token: 0x06000404 RID: 1028 RVA: 0x00011A63 File Offset: 0x0000FC63
	public Vector3PathTweenProperty(string propertyName, GoSpline path, bool isRelative = false)
		: base(isRelative)
	{
		this.propertyName = propertyName;
		this._path = path;
	}

	// Token: 0x06000405 RID: 1029 RVA: 0x00011A7A File Offset: 0x0000FC7A
	public override bool validateTarget(object target)
	{
		this._setter = GoTweenUtils.setterForProperty<Action<Vector3>>(target, this.propertyName);
		return this._setter != null;
	}

	// Token: 0x06000406 RID: 1030 RVA: 0x00011A98 File Offset: 0x0000FC98
	public override void prepareForUse()
	{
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
		Func<Vector3> func = GoTweenUtils.getterForProperty<Func<Vector3>>(this._ownerTween.target, this.propertyName);
		this._startValue = func();
	}

	// Token: 0x06000407 RID: 1031 RVA: 0x00011B18 File Offset: 0x0000FD18
	public override void tick(float totalElapsedTime)
	{
		float num = this._easeFunction(totalElapsedTime, 0f, 1f, this._ownerTween.duration);
		Vector3 vector = this._path.getPointOnPath(num);
		if (this._isRelative)
		{
			vector += this._startValue;
		}
		this._setter(vector);
	}

	// Token: 0x04000255 RID: 597
	private Action<Vector3> _setter;

	// Token: 0x04000256 RID: 598
	private GoSpline _path;

	// Token: 0x04000257 RID: 599
	private Vector3 _startValue;
}
