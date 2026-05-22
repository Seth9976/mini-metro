using System;

// Token: 0x02000137 RID: 311
public struct AStarCost
{
	// Token: 0x06000D4B RID: 3403 RVA: 0x0004F1F1 File Offset: 0x0004D3F1
	public AStarCost(float time = 0f, float penalty = 0f)
	{
		this.time = time;
		this.penalty = penalty;
	}

	// Token: 0x17000397 RID: 919
	// (get) Token: 0x06000D4C RID: 3404 RVA: 0x0004F201 File Offset: 0x0004D401
	public bool IsInfinite
	{
		get
		{
			return this.time < 0f;
		}
	}

	// Token: 0x17000398 RID: 920
	// (get) Token: 0x06000D4D RID: 3405 RVA: 0x0004F210 File Offset: 0x0004D410
	public float Total
	{
		get
		{
			if (this.time == -1f)
			{
				return -1f;
			}
			return this.time + this.penalty;
		}
	}

	// Token: 0x06000D4E RID: 3406 RVA: 0x0004F232 File Offset: 0x0004D432
	public static bool operator <(AStarCost x, AStarCost y)
	{
		if (x.IsInfinite)
		{
			return !y.IsInfinite;
		}
		return y.IsInfinite || x.time + x.penalty < y.time + y.penalty;
	}

	// Token: 0x06000D4F RID: 3407 RVA: 0x0004F26F File Offset: 0x0004D46F
	public static bool operator >(AStarCost x, AStarCost y)
	{
		if (y.IsInfinite)
		{
			return !x.IsInfinite;
		}
		return !x.IsInfinite && x.time + x.penalty > y.time + y.penalty;
	}

	// Token: 0x04000706 RID: 1798
	public float time;

	// Token: 0x04000707 RID: 1799
	public float penalty;
}
