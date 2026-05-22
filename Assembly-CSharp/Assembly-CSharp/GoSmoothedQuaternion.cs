using System;
using UnityEngine;

// Token: 0x0200008B RID: 139
public struct GoSmoothedQuaternion
{
	// Token: 0x06000428 RID: 1064 RVA: 0x0001253E File Offset: 0x0001073E
	public GoSmoothedQuaternion(Quaternion quat)
	{
		this._currentValue = quat;
		this._start = quat;
		this._target = quat;
		this._startTime = Time.time;
		this.duration = 0.2f;
		this.smoothingType = GoSmoothingType.Lerp;
	}

	// Token: 0x1700009C RID: 156
	// (get) Token: 0x06000429 RID: 1065 RVA: 0x00012574 File Offset: 0x00010774
	// (set) Token: 0x0600042A RID: 1066 RVA: 0x000125DD File Offset: 0x000107DD
	public Quaternion smoothValue
	{
		get
		{
			float num = (Time.time - this._startTime) / this.duration;
			GoSmoothingType goSmoothingType = this.smoothingType;
			if (goSmoothingType != GoSmoothingType.Lerp)
			{
				if (goSmoothingType == GoSmoothingType.Slerp)
				{
					this._currentValue = Quaternion.Slerp(this._start, this._target, num);
				}
			}
			else
			{
				this._currentValue = Quaternion.Lerp(this._start, this._target, num);
			}
			return this._currentValue;
		}
		set
		{
			this._start = this.smoothValue;
			this._startTime = Time.time;
			this._target = value;
		}
	}

	// Token: 0x1700009D RID: 157
	// (get) Token: 0x0600042B RID: 1067 RVA: 0x000125FD File Offset: 0x000107FD
	// (set) Token: 0x0600042C RID: 1068 RVA: 0x0001260A File Offset: 0x0001080A
	public float x
	{
		get
		{
			return this._currentValue.x;
		}
		set
		{
			this.smoothValue = new Quaternion(value, this._target.y, this._target.z, this._target.w);
		}
	}

	// Token: 0x1700009E RID: 158
	// (get) Token: 0x0600042D RID: 1069 RVA: 0x00012639 File Offset: 0x00010839
	// (set) Token: 0x0600042E RID: 1070 RVA: 0x00012646 File Offset: 0x00010846
	public float y
	{
		get
		{
			return this._currentValue.y;
		}
		set
		{
			this.smoothValue = new Quaternion(this._target.x, value, this._target.y, this._target.w);
		}
	}

	// Token: 0x1700009F RID: 159
	// (get) Token: 0x0600042F RID: 1071 RVA: 0x00012675 File Offset: 0x00010875
	// (set) Token: 0x06000430 RID: 1072 RVA: 0x00012682 File Offset: 0x00010882
	public float z
	{
		get
		{
			return this._currentValue.z;
		}
		set
		{
			this.smoothValue = new Quaternion(this._target.x, this._target.y, value, this._target.w);
		}
	}

	// Token: 0x170000A0 RID: 160
	// (get) Token: 0x06000431 RID: 1073 RVA: 0x000126B1 File Offset: 0x000108B1
	// (set) Token: 0x06000432 RID: 1074 RVA: 0x000126BE File Offset: 0x000108BE
	public float w
	{
		get
		{
			return this._currentValue.w;
		}
		set
		{
			this.smoothValue = new Quaternion(this._target.x, this._target.y, this._target.z, value);
		}
	}

	// Token: 0x06000433 RID: 1075 RVA: 0x000126ED File Offset: 0x000108ED
	public static implicit operator GoSmoothedQuaternion(Quaternion q)
	{
		return new GoSmoothedQuaternion(q);
	}

	// Token: 0x04000267 RID: 615
	public GoSmoothingType smoothingType;

	// Token: 0x04000268 RID: 616
	public float duration;

	// Token: 0x04000269 RID: 617
	private Quaternion _currentValue;

	// Token: 0x0400026A RID: 618
	private Quaternion _target;

	// Token: 0x0400026B RID: 619
	private Quaternion _start;

	// Token: 0x0400026C RID: 620
	private float _startTime;
}
