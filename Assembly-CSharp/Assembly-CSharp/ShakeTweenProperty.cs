using System;
using UnityEngine;

// Token: 0x02000096 RID: 150
public class ShakeTweenProperty : AbstractTweenProperty
{
	// Token: 0x170000AA RID: 170
	// (get) Token: 0x0600046B RID: 1131 RVA: 0x0001340C File Offset: 0x0001160C
	public bool useLocalProperties
	{
		get
		{
			return this._useLocalProperties;
		}
	}

	// Token: 0x0600046C RID: 1132 RVA: 0x00013414 File Offset: 0x00011614
	public ShakeTweenProperty(Vector3 shakeMagnitude, GoShakeType shakeType, int frameMod = 1, bool useLocalProperties = false)
		: base(true)
	{
		this._shakeMagnitude = shakeMagnitude;
		this._shakeType = shakeType;
		this._frameMod = frameMod;
		this._useLocalProperties = useLocalProperties;
	}

	// Token: 0x0600046D RID: 1133 RVA: 0x00012869 File Offset: 0x00010A69
	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	// Token: 0x0600046E RID: 1134 RVA: 0x0001343A File Offset: 0x0001163A
	public override bool Equals(object obj)
	{
		return base.Equals(obj) && this._shakeType == ((ShakeTweenProperty)obj)._shakeType;
	}

	// Token: 0x0600046F RID: 1135 RVA: 0x000111F7 File Offset: 0x0000F3F7
	public override bool validateTarget(object target)
	{
		return target is Transform;
	}

	// Token: 0x06000470 RID: 1136 RVA: 0x0001345C File Offset: 0x0001165C
	public override void prepareForUse()
	{
		this._target = this._ownerTween.target as Transform;
		this._frameCount = 0;
		if ((this._shakeType & GoShakeType.Position) != (GoShakeType)0)
		{
			if (this._useLocalProperties)
			{
				this._startPosition = this._target.localPosition;
			}
			else
			{
				this._startPosition = this._target.position;
			}
		}
		if ((this._shakeType & GoShakeType.Eulers) != (GoShakeType)0)
		{
			if (this._useLocalProperties)
			{
				this._startEulers = this._target.eulerAngles;
			}
			else
			{
				this._startEulers = this._target.eulerAngles;
			}
		}
		if ((this._shakeType & GoShakeType.Scale) != (GoShakeType)0)
		{
			this._startScale = this._target.localScale;
		}
	}

	// Token: 0x06000471 RID: 1137 RVA: 0x00013510 File Offset: 0x00011710
	private Vector3 randomDiminishingTarget(float falloffValue)
	{
		return new Vector3(global::UnityEngine.Random.Range(-this._shakeMagnitude.x, this._shakeMagnitude.x) * falloffValue, global::UnityEngine.Random.Range(-this._shakeMagnitude.y, this._shakeMagnitude.y) * falloffValue, global::UnityEngine.Random.Range(-this._shakeMagnitude.z, this._shakeMagnitude.z) * falloffValue);
	}

	// Token: 0x06000472 RID: 1138 RVA: 0x0001357C File Offset: 0x0001177C
	public override void tick(float totalElapsedTime)
	{
		if (this._frameMod > 1)
		{
			int num = this._frameCount + 1;
			this._frameCount = num;
			if (num % this._frameMod != 0)
			{
				return;
			}
		}
		float num2 = 1f - this._easeFunction(totalElapsedTime, 0f, 1f, this._ownerTween.duration);
		if ((this._shakeType & GoShakeType.Position) != (GoShakeType)0)
		{
			Vector3 vector = this._startPosition + this.randomDiminishingTarget(num2);
			if (this._useLocalProperties)
			{
				this._target.localPosition = vector;
			}
			else
			{
				this._target.position = vector;
			}
		}
		if ((this._shakeType & GoShakeType.Eulers) != (GoShakeType)0)
		{
			Vector3 vector2 = this._startEulers + this.randomDiminishingTarget(num2);
			if (this._useLocalProperties)
			{
				this._target.localEulerAngles = vector2;
			}
			else
			{
				this._target.eulerAngles = vector2;
			}
		}
		if ((this._shakeType & GoShakeType.Scale) != (GoShakeType)0)
		{
			this._target.localScale = this._startScale + this.randomDiminishingTarget(num2);
		}
	}

	// Token: 0x04000285 RID: 645
	private Transform _target;

	// Token: 0x04000286 RID: 646
	private Vector3 _shakeMagnitude;

	// Token: 0x04000287 RID: 647
	private Vector3 _originalEndValue;

	// Token: 0x04000288 RID: 648
	private Vector3 _startPosition;

	// Token: 0x04000289 RID: 649
	private Vector3 _startScale;

	// Token: 0x0400028A RID: 650
	private Vector3 _startEulers;

	// Token: 0x0400028B RID: 651
	private GoShakeType _shakeType;

	// Token: 0x0400028C RID: 652
	private int _frameCount;

	// Token: 0x0400028D RID: 653
	private int _frameMod;

	// Token: 0x0400028E RID: 654
	private bool _useLocalProperties;
}
