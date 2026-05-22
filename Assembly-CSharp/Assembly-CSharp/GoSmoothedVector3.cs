using System;
using UnityEngine;

// Token: 0x0200008C RID: 140
public struct GoSmoothedVector3
{
	// Token: 0x06000434 RID: 1076 RVA: 0x000126F5 File Offset: 0x000108F5
	public GoSmoothedVector3(Vector3 vector)
	{
		this._currentValue = vector;
		this._start = vector;
		this._target = vector;
		this._startTime = Time.time;
		this.duration = 0.2f;
		this.smoothingType = GoSmoothingType.Lerp;
	}

	// Token: 0x170000A1 RID: 161
	// (get) Token: 0x06000435 RID: 1077 RVA: 0x0001272C File Offset: 0x0001092C
	// (set) Token: 0x06000436 RID: 1078 RVA: 0x00012795 File Offset: 0x00010995
	public Vector3 smoothValue
	{
		get
		{
			float num = (Time.time - this._startTime) / this.duration;
			GoSmoothingType goSmoothingType = this.smoothingType;
			if (goSmoothingType != GoSmoothingType.Lerp)
			{
				if (goSmoothingType == GoSmoothingType.Slerp)
				{
					this._currentValue = Vector3.Slerp(this._start, this._target, num);
				}
			}
			else
			{
				this._currentValue = Vector3.Lerp(this._start, this._target, num);
			}
			return this._currentValue;
		}
		private set
		{
			this._start = this.smoothValue;
			this._startTime = Time.time;
			this._target = value;
		}
	}

	// Token: 0x170000A2 RID: 162
	// (get) Token: 0x06000437 RID: 1079 RVA: 0x000127B5 File Offset: 0x000109B5
	// (set) Token: 0x06000438 RID: 1080 RVA: 0x000127C2 File Offset: 0x000109C2
	public float x
	{
		get
		{
			return this._currentValue.x;
		}
		set
		{
			this.smoothValue = new Vector3(value, this._target.y, this._target.z);
		}
	}

	// Token: 0x170000A3 RID: 163
	// (get) Token: 0x06000439 RID: 1081 RVA: 0x000127E6 File Offset: 0x000109E6
	// (set) Token: 0x0600043A RID: 1082 RVA: 0x000127F3 File Offset: 0x000109F3
	public float y
	{
		get
		{
			return this._currentValue.y;
		}
		set
		{
			this.smoothValue = new Vector3(this._target.x, value, this._target.y);
		}
	}

	// Token: 0x170000A4 RID: 164
	// (get) Token: 0x0600043B RID: 1083 RVA: 0x00012817 File Offset: 0x00010A17
	// (set) Token: 0x0600043C RID: 1084 RVA: 0x00012824 File Offset: 0x00010A24
	public float z
	{
		get
		{
			return this._currentValue.z;
		}
		set
		{
			this.smoothValue = new Vector3(this._target.x, this._target.y, value);
		}
	}

	// Token: 0x0600043D RID: 1085 RVA: 0x00012848 File Offset: 0x00010A48
	public static implicit operator GoSmoothedVector3(Vector3 v)
	{
		return new GoSmoothedVector3(v);
	}

	// Token: 0x0400026D RID: 621
	public GoSmoothingType smoothingType;

	// Token: 0x0400026E RID: 622
	public float duration;

	// Token: 0x0400026F RID: 623
	private Vector3 _currentValue;

	// Token: 0x04000270 RID: 624
	private Vector3 _target;

	// Token: 0x04000271 RID: 625
	private Vector3 _start;

	// Token: 0x04000272 RID: 626
	private float _startTime;
}
