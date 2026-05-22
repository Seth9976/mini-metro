using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200022B RID: 555
public class Spline
{
	// Token: 0x06001886 RID: 6278 RVA: 0x000A734B File Offset: 0x000A554B
	public Spline(Spline.Type splineType = Spline.Type.Casteljau, bool looping = false)
	{
		this.splineType = splineType;
		this.looping = looping;
	}

	// Token: 0x06001887 RID: 6279 RVA: 0x000A736C File Offset: 0x000A556C
	public void AddControlPoint(Vector2 controlPoint)
	{
		if (this.IsCatmullRom && this.ControlPointCount > 0)
		{
			Vector2 vector = this.controlPoints[this.ControlPointCount - 1];
			this.totalLength += Vector2.Distance(vector, controlPoint);
		}
		this.controlPoints.Add(controlPoint);
	}

	// Token: 0x06001888 RID: 6280 RVA: 0x000A73BE File Offset: 0x000A55BE
	public Vector2 GetControlPoint(int index)
	{
		return this.controlPoints[index];
	}

	// Token: 0x06001889 RID: 6281 RVA: 0x000A73CC File Offset: 0x000A55CC
	public void SetControlPoint(int index, Vector2 controlPoint)
	{
		if (this.IsCatmullRom && this.ControlPointCount > 0)
		{
			this.RecalculateTotalLength();
		}
		this.controlPoints[index] = controlPoint;
	}

	// Token: 0x170006A7 RID: 1703
	// (get) Token: 0x0600188A RID: 6282 RVA: 0x000A73F2 File Offset: 0x000A55F2
	public int ControlPointCount
	{
		get
		{
			return this.controlPoints.Count;
		}
	}

	// Token: 0x0600188B RID: 6283 RVA: 0x000A73FF File Offset: 0x000A55FF
	public Vector2 GetPointAt(float t)
	{
		if (this.splineType == Spline.Type.Casteljau)
		{
			return this.CastelJauGetPointAt(t);
		}
		if (this.splineType == Spline.Type.CatmullRom)
		{
			return this.CatmullRomGetPointAt(t);
		}
		throw new ArgumentException("Unspecified type!");
	}

	// Token: 0x0600188C RID: 6284 RVA: 0x000A742C File Offset: 0x000A562C
	private Vector2 CastelJauGetPointAt(float t)
	{
		Vector2[] array = new Vector2[this.ControlPointCount];
		this.controlPoints.CopyTo(array);
		for (int i = 0; i < this.ControlPointCount - 1; i++)
		{
			for (int j = 0; j < this.ControlPointCount - i - 1; j++)
			{
				array[j] = array[j + 1] * t + array[j] * (1f - t);
			}
		}
		return array[0];
	}

	// Token: 0x0600188D RID: 6285 RVA: 0x000A74B0 File Offset: 0x000A56B0
	private Vector2 CatmullRomGetPointAt(float t)
	{
		int num = 0;
		float num2 = 0f;
		float num3 = 0f;
		for (int i = 0; i < this.ControlPointCount - 1; i++)
		{
			Vector2 vector = this.controlPoints[i];
			Vector2 vector2 = this.controlPoints[i + 1];
			float num4 = Vector2.Distance(vector, vector2);
			if (num4 != 0f)
			{
				if (num3 + num4 > t * this.totalLength)
				{
					num2 = num4;
					num = i;
					break;
				}
				num3 += num4;
			}
		}
		Vector2 vector3;
		if (num == 0 && !this.looping)
		{
			vector3 = this.controlPoints[0];
		}
		else
		{
			int num5 = ((num - 1 < 0) ? (this.ControlPointCount - 1) : (num - 1));
			vector3 = this.controlPoints[num5];
		}
		Vector2 vector4 = this.controlPoints[num];
		Vector2 vector5 = this.controlPoints[(num + 1) % this.ControlPointCount];
		Vector2 vector6;
		if (num + 1 >= this.ControlPointCount - 1 && !this.looping)
		{
			vector6 = vector5 - vector4 + vector4;
		}
		else
		{
			vector6 = this.controlPoints[(num + 2) % this.ControlPointCount];
		}
		float num6 = (t * this.totalLength - num3) / num2;
		return this.CatmullRom(vector3, vector4, vector5, vector6, num6);
	}

	// Token: 0x0600188E RID: 6286 RVA: 0x000A75EC File Offset: 0x000A57EC
	public int IndexOfPointAtDistance(float distance)
	{
		if (distance > this.totalLength)
		{
			return 0;
		}
		float num = this.totalLength;
		for (int i = 0; i < this.ControlPointCount - 1; i++)
		{
			Vector2 vector = this.controlPoints[i];
			Vector2 vector2 = this.controlPoints[i + 1];
			float num2 = Vector2.Distance(vector, vector2);
			if (num < num2)
			{
				return i;
			}
			num -= num2;
		}
		return 0;
	}

	// Token: 0x0600188F RID: 6287 RVA: 0x000A764C File Offset: 0x000A584C
	public Vector2 CatmullRom(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t)
	{
		return (2f * p1 + (-p0 + p2) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t * t + (-p0 + 3f * p1 - 3f * p2 + p3) * t * t * t) * 0.5f;
	}

	// Token: 0x06001890 RID: 6288 RVA: 0x000A7714 File Offset: 0x000A5914
	public List<Vector2> GetPoints(int resolution)
	{
		List<Vector2> list = new List<Vector2>(resolution);
		list.Add(this.GetControlPoint(0));
		for (int i = 1; i < resolution - 1; i++)
		{
			float num = (float)i / (float)(resolution - 1);
			list.Add(this.GetPointAt(num));
		}
		list.Add(this.GetControlPoint(this.ControlPointCount - 1));
		return list;
	}

	// Token: 0x06001891 RID: 6289 RVA: 0x000A7770 File Offset: 0x000A5970
	public override string ToString()
	{
		string text = "";
		for (int i = 0; i < this.controlPoints.Count; i++)
		{
			text += this.controlPoints[i].ToString();
			if (i < this.controlPoints.Count - 1)
			{
				text += ", ";
			}
		}
		return string.Format("[Spline: Points={0}]", text);
	}

	// Token: 0x06001892 RID: 6290 RVA: 0x000A77E4 File Offset: 0x000A59E4
	private void RecalculateTotalLength()
	{
		this.totalLength = 0f;
		for (int i = 1; i < this.ControlPointCount; i++)
		{
			Vector2 vector = this.controlPoints[i];
			Vector2 vector2 = this.controlPoints[i - 1];
			this.totalLength += Vector2.Distance(vector, vector2);
		}
	}

	// Token: 0x170006A8 RID: 1704
	// (get) Token: 0x06001893 RID: 6291 RVA: 0x000A783D File Offset: 0x000A5A3D
	private bool IsCatmullRom
	{
		get
		{
			return this.splineType == Spline.Type.CatmullRom;
		}
	}

	// Token: 0x04000EA7 RID: 3751
	private List<Vector2> controlPoints = new List<Vector2>();

	// Token: 0x04000EA8 RID: 3752
	private float totalLength;

	// Token: 0x04000EA9 RID: 3753
	private Spline.Type splineType;

	// Token: 0x04000EAA RID: 3754
	private bool looping;

	// Token: 0x0200022C RID: 556
	public enum Type
	{
		// Token: 0x04000EAC RID: 3756
		Casteljau,
		// Token: 0x04000EAD RID: 3757
		CatmullRom
	}
}
