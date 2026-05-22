using System;

// Token: 0x02000338 RID: 824
public class UnitBezier
{
	// Token: 0x060022B7 RID: 8887 RVA: 0x000DD5B3 File Offset: 0x000DB7B3
	public static float SolveEpsilon(float duration)
	{
		return 1f / (200f * duration);
	}

	// Token: 0x060022B8 RID: 8888 RVA: 0x000DD5C2 File Offset: 0x000DB7C2
	public float Solve(float x, float epsilon)
	{
		return this.SampleCurveY(this.SolveCurveX(x, epsilon));
	}

	// Token: 0x060022B9 RID: 8889 RVA: 0x000DD5D4 File Offset: 0x000DB7D4
	public UnitBezier(float p1x, float p1y, float p2x, float p2y)
	{
		this._cx = 3f * p1x;
		this._bx = 3f * (p2x - p1x) - this._cx;
		this._ax = 1f - this._cx - this._bx;
		this._cy = 3f * p1y;
		this._by = 3f * (p2y - p1y) - this._cy;
		this._ay = 1f - this._cy - this._by;
	}

	// Token: 0x060022BA RID: 8890 RVA: 0x000DD660 File Offset: 0x000DB860
	private float SampleCurveX(float t)
	{
		return ((this._ax * t + this._bx) * t + this._cx) * t;
	}

	// Token: 0x060022BB RID: 8891 RVA: 0x000DD67C File Offset: 0x000DB87C
	private float SampleCurveY(float t)
	{
		return ((this._ay * t + this._by) * t + this._cy) * t;
	}

	// Token: 0x060022BC RID: 8892 RVA: 0x000DD698 File Offset: 0x000DB898
	private float SampleCurveDerivativeX(float t)
	{
		return (3f * this._ax * t + 2f * this._bx) * t + this._cx;
	}

	// Token: 0x060022BD RID: 8893 RVA: 0x000DD6C0 File Offset: 0x000DB8C0
	private float SolveCurveX(float x, float epsilon)
	{
		float num = x;
		for (int i = 0; i < 8; i++)
		{
			float num2 = this.SampleCurveX(num) - x;
			if (Math.Abs(num2) < epsilon)
			{
				return num;
			}
			float num3 = this.SampleCurveDerivativeX(num);
			if ((double)Math.Abs(num3) < 1E-06)
			{
				break;
			}
			num -= num2 / num3;
		}
		float num4 = 0f;
		float num5 = 1f;
		num = x;
		if (num < num4)
		{
			return num4;
		}
		if (num > num5)
		{
			return num5;
		}
		while (num4 < num5)
		{
			float num2 = this.SampleCurveX(num);
			if (Math.Abs(num2 - x) < epsilon)
			{
				return num;
			}
			if (x > num2)
			{
				num4 = num;
			}
			else
			{
				num5 = num;
			}
			num = (num5 - num4) * 0.5f + num4;
		}
		return num;
	}

	// Token: 0x040017B6 RID: 6070
	private readonly float _cx;

	// Token: 0x040017B7 RID: 6071
	private readonly float _bx;

	// Token: 0x040017B8 RID: 6072
	private readonly float _ax;

	// Token: 0x040017B9 RID: 6073
	private readonly float _cy;

	// Token: 0x040017BA RID: 6074
	private readonly float _by;

	// Token: 0x040017BB RID: 6075
	private readonly float _ay;
}
