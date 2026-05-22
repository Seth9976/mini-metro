using System;
using Metro;
using UnityEngine;

// Token: 0x0200022A RID: 554
public struct LineSegment
{
	// Token: 0x06001877 RID: 6263 RVA: 0x000A70DF File Offset: 0x000A52DF
	public LineSegment(Vector2 start, Vector2 end)
	{
		this.start = start;
		this.end = end;
		this.direction = Vector2.zero;
		this.length = 0f;
		this.dirty = true;
		this.Update();
	}

	// Token: 0x170006A0 RID: 1696
	// (get) Token: 0x06001878 RID: 6264 RVA: 0x000A7112 File Offset: 0x000A5312
	public static LineSegment Null
	{
		get
		{
			return LineSegment.nullLineSegment;
		}
	}

	// Token: 0x170006A1 RID: 1697
	// (get) Token: 0x06001879 RID: 6265 RVA: 0x000A711C File Offset: 0x000A531C
	public bool IsNull
	{
		get
		{
			return this.start.x == 0f && this.start.y == 0f && this.end.x == 0f && this.end.y == 0f;
		}
	}

	// Token: 0x0600187A RID: 6266 RVA: 0x000A7173 File Offset: 0x000A5373
	public Vector2 GetPosition(float t)
	{
		return this.Start + this.Direction * t;
	}

	// Token: 0x0600187B RID: 6267 RVA: 0x000A718C File Offset: 0x000A538C
	public float GetParametricCoordinate(Vector2 point)
	{
		if (!Mathf.Approximately(this.start.x, this.end.x))
		{
			return (point.x - this.start.x) / (this.end.x - this.start.x);
		}
		if (!Mathf.Approximately(this.start.y, this.end.y))
		{
			return (point.y - this.start.y) / (this.end.y - this.start.y);
		}
		return 0f;
	}

	// Token: 0x170006A2 RID: 1698
	// (get) Token: 0x0600187C RID: 6268 RVA: 0x000A722E File Offset: 0x000A542E
	// (set) Token: 0x0600187D RID: 6269 RVA: 0x000A7236 File Offset: 0x000A5436
	public Vector2 Start
	{
		get
		{
			return this.start;
		}
		set
		{
			this.start = value;
			this.dirty = true;
		}
	}

	// Token: 0x170006A3 RID: 1699
	// (get) Token: 0x0600187E RID: 6270 RVA: 0x000A7246 File Offset: 0x000A5446
	// (set) Token: 0x0600187F RID: 6271 RVA: 0x000A724E File Offset: 0x000A544E
	public Vector2 End
	{
		get
		{
			return this.end;
		}
		set
		{
			this.end = value;
			this.dirty = true;
		}
	}

	// Token: 0x170006A4 RID: 1700
	// (get) Token: 0x06001880 RID: 6272 RVA: 0x000A725E File Offset: 0x000A545E
	public Vector2 Direction
	{
		get
		{
			if (this.dirty)
			{
				this.Update();
			}
			return this.direction;
		}
	}

	// Token: 0x170006A5 RID: 1701
	// (get) Token: 0x06001881 RID: 6273 RVA: 0x000A7274 File Offset: 0x000A5474
	public Vector2 Normal
	{
		get
		{
			if (this.dirty)
			{
				this.Update();
			}
			return this.direction.GetTangent();
		}
	}

	// Token: 0x170006A6 RID: 1702
	// (get) Token: 0x06001882 RID: 6274 RVA: 0x000A728F File Offset: 0x000A548F
	public float Length
	{
		get
		{
			if (this.dirty)
			{
				this.Update();
			}
			return this.length;
		}
	}

	// Token: 0x06001883 RID: 6275 RVA: 0x000A72A5 File Offset: 0x000A54A5
	public override string ToString()
	{
		return string.Format("[LineSegment: Start={0}, End={1}]", this.start, this.end);
	}

	// Token: 0x06001884 RID: 6276 RVA: 0x000A72C8 File Offset: 0x000A54C8
	private void Update()
	{
		if (!this.IsNull)
		{
			this.direction = this.End - this.Start;
			this.length = this.direction.magnitude;
			global::Metro.Debug.Assert(this.length > 0f);
			this.direction /= this.length;
			this.dirty = false;
		}
	}

	// Token: 0x04000EA1 RID: 3745
	private Vector2 start;

	// Token: 0x04000EA2 RID: 3746
	private Vector2 end;

	// Token: 0x04000EA3 RID: 3747
	private Vector2 direction;

	// Token: 0x04000EA4 RID: 3748
	private float length;

	// Token: 0x04000EA5 RID: 3749
	private bool dirty;

	// Token: 0x04000EA6 RID: 3750
	private static LineSegment nullLineSegment = new LineSegment(Vector2.zero, Vector2.zero);
}
