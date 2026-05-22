using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200018A RID: 394
public class FDashedBorderBrush : FBrush
{
	// Token: 0x06001189 RID: 4489 RVA: 0x00064373 File Offset: 0x00062573
	public FDashedBorderBrush(float width, float borderWidth, float dashLength, float gapLength, float startFade = -1f, float fadeLength = -1f)
	{
		this.width = width;
		this.borderWidth = borderWidth;
		this.dashLength = dashLength;
		this.gapLength = gapLength;
		this.startFade = startFade;
		this.fadeLength = fadeLength;
	}

	// Token: 0x0600118A RID: 4490 RVA: 0x000643A8 File Offset: 0x000625A8
	public FGeo Stroke(FPath path, FStrokePosition strokePosition, FStrokeAlphaFringeGeneration alphaFringeGeneration, bool indexGeo, float previouslyStrokedLength = 0f)
	{
		float num = 0f;
		float num2 = 0f;
		switch (strokePosition)
		{
		case FStrokePosition.INNER:
			num = -this.width;
			num2 = 0f;
			break;
		case FStrokePosition.OUTER:
			num = 0f;
			num2 = this.width;
			break;
		case FStrokePosition.CENTER:
			num = -this.width * 0.5f;
			num2 = this.width * 0.5f;
			break;
		}
		float num3 = -1f;
		List<int> list = null;
		if (this.startFade >= 0f && !path.isLooping)
		{
			num3 = this.startFade + this.fadeLength - previouslyStrokedLength;
			if (num3 <= 0f)
			{
				return null;
			}
			list = new List<int>();
		}
		int num4 = 0;
		FPath.EdgeList edges = path.GetEdges(num3, this.startFade - previouslyStrokedLength);
		LineSegment lineSegment = edges[num4];
		float num5 = 0f;
		bool flag = false;
		float num6 = this.gapLength;
		while (num6 > 0f && !lineSegment.IsNull)
		{
			if (lineSegment.Length <= num6)
			{
				num6 -= lineSegment.Length;
				num4++;
				if (num4 >= edges.Length)
				{
					flag = true;
					lineSegment = LineSegment.Null;
				}
				else
				{
					lineSegment = edges[num4];
				}
			}
			else
			{
				num5 = num6;
				num6 = 0f;
			}
		}
		List<Vector2> list2 = new List<Vector2>();
		List<int> list3 = new List<int>();
		float num7 = previouslyStrokedLength;
		while (!lineSegment.IsNull)
		{
			this.AddStrokedPoints(list2, edges, path.isLooping, num4, num5, num, num2, false);
			if (list != null)
			{
				list.Add((int)((1f - Mathf.Clamp01((num7 - this.startFade) / this.fadeLength)) * 255f));
			}
			int num8 = 1;
			float num9 = this.dashLength;
			while (num9 > 0f || this.gapLength <= 0f)
			{
				float num10 = lineSegment.Length - num5;
				if (num9 >= num10 || this.gapLength <= 0f)
				{
					num9 -= num10;
					num7 += num10;
					if (num10 > 0.1f)
					{
						this.AddStrokedPoints(list2, edges, path.isLooping, num4, lineSegment.Length, num, num2, num8 >= 1);
						if (list != null)
						{
							list.Add((int)((1f - Mathf.Clamp01((num7 - this.startFade) / this.fadeLength)) * 255f));
						}
						num8++;
					}
					num4++;
					if (num4 >= edges.Length)
					{
						lineSegment = LineSegment.Null;
						break;
					}
					lineSegment = edges[num4];
					num5 = 0f;
				}
				else
				{
					num5 += num9;
					num7 += num9;
					num9 = 0f;
					if (num10 > 0.1f)
					{
						this.AddStrokedPoints(list2, edges, path.isLooping, num4, num5, num, num2, num8 >= 1);
						if (list != null)
						{
							list.Add((int)((1f - Mathf.Clamp01((num7 - this.startFade) / this.fadeLength)) * 255f));
						}
						num8++;
					}
				}
			}
			list3.Add(num8);
			if (lineSegment.IsNull)
			{
				break;
			}
			float num11 = this.gapLength;
			num7 += num11;
			while (num11 > 0f)
			{
				float num12 = lineSegment.Length - num5;
				if (num11 >= num12)
				{
					num11 -= num12;
					num4++;
					if (num4 >= edges.Length)
					{
						flag = true;
						lineSegment = LineSegment.Null;
						break;
					}
					lineSegment = edges[num4];
					num5 = 0f;
				}
				else
				{
					num5 += num11;
					num11 = 0f;
					if (lineSegment.Length - num5 <= 0.1f && num4 == edges.Length - 1)
					{
						flag = true;
						lineSegment = LineSegment.Null;
						break;
					}
				}
			}
		}
		int num13 = ((this.borderWidth < this.width) ? 4 : 2);
		FGeo fgeo = new FGeo(FFacetType.Triangle, indexGeo, FVertexType.POSITION | FVertexType.NORMAL | FVertexType.ALPHA);
		bool flag2 = false;
		int num14 = 0;
		for (int i = 0; i < list3.Count; i++)
		{
			for (int j = 0; j < list3[i] - 1; j++)
			{
				int num15 = 255;
				int num16 = 255;
				if (list != null)
				{
					num15 = list[num14 + j];
					num16 = list[num14 + j + 1];
					flag2 |= num15 < 255 || num16 < 255;
				}
				int num17 = fgeo.AddVertex(list2[(num14 + j) * num13], Vector2.zero, num15, true);
				fgeo.AddVertex(list2[(num14 + j) * num13 + 1], Vector2.zero, num15, true);
				int num18 = fgeo.AddVertex(list2[(num14 + j + 1) * num13 + 1], Vector2.zero, num16, true);
				fgeo.AddIndex(num17);
				fgeo.AddIndex(num18);
				fgeo.AddVertex(list2[(num14 + j + 1) * num13], Vector2.zero, num16, true);
				if (num13 == 4)
				{
					num17 = fgeo.AddVertex(list2[(num14 + j) * 4 + 2], Vector2.zero, num15, true);
					fgeo.AddVertex(list2[(num14 + j) * 4 + 3], Vector2.zero, num15, true);
					num18 = fgeo.AddVertex(list2[(num14 + j + 1) * 4 + 3], Vector2.zero, num16, true);
					fgeo.AddIndex(num17);
					fgeo.AddIndex(num18);
					fgeo.AddVertex(list2[(num14 + j + 1) * 4 + 2], Vector2.zero, num16, true);
				}
			}
			num14 += list3[i];
		}
		if (alphaFringeGeneration != FStrokeAlphaFringeGeneration.None)
		{
			for (int k = 0; k < num13 / 2; k++)
			{
				num14 = 0;
				for (int l = 0; l < list3.Count; l++)
				{
					bool flag3 = true;
					if (l == list3.Count - 1 && !flag && (alphaFringeGeneration & FStrokeAlphaFringeGeneration.End) != FStrokeAlphaFringeGeneration.End)
					{
						flag3 = false;
					}
					int num19 = list3[l];
					FPath fpath = new FPath(num19 * 2, flag3);
					for (int m = 0; m < num19; m++)
					{
						fpath.SetPoint(m, list2[(num14 + (num19 - 1) - m) * num13 + k * 2]);
						fpath.SetPoint(num19 + m, list2[(num14 + m) * num13 + 1 + k * 2]);
					}
					fgeo.AddAlphaFringe(fpath, flag2);
					num14 += list3[l];
				}
			}
		}
		return fgeo;
	}

	// Token: 0x0600118B RID: 4491 RVA: 0x00064A28 File Offset: 0x00062C28
	private void CheckDirectionIsConsistent(List<Vector2> points, int stride, Vector2 direction)
	{
		for (int i = 0; i < stride; i++)
		{
			int num = points.Count - 1 - i;
			int num2 = points.Count - 1 - stride - i;
			Vector2 vector = points[num] - points[num2];
			if (Vector2.Dot(direction, vector) < 0f)
			{
				int num3 = num;
				int num4 = num2;
				Vector2 vector2 = points[num2];
				Vector2 vector3 = points[num];
				points[num3] = vector2;
				points[num4] = vector3;
			}
		}
	}

	// Token: 0x0600118C RID: 4492 RVA: 0x00064AB4 File Offset: 0x00062CB4
	private void AddStrokedPoints(List<Vector2> points, FPath.EdgeList edges, bool isLooping, int lineIndex, float linePosition, float innerWidth, float outerWidth, bool checkDirectionIsConsistent = false)
	{
		float num = innerWidth + this.borderWidth;
		float num2 = outerWidth - this.borderWidth;
		bool flag = this.borderWidth < this.width;
		int num3 = (flag ? 4 : 2);
		LineSegment lineSegment = edges[lineIndex];
		if (linePosition > 0f || linePosition < lineSegment.Length)
		{
			Vector2 position = lineSegment.GetPosition(linePosition);
			Vector2 normal = lineSegment.Normal;
			points.Add(position + normal * outerWidth);
			if (flag)
			{
				points.Add(position + normal * num2);
				points.Add(position + normal * num);
			}
			points.Add(position + normal * innerWidth);
			if (checkDirectionIsConsistent)
			{
				this.CheckDirectionIsConsistent(points, num3, lineSegment.Direction);
			}
			return;
		}
		if (linePosition >= lineSegment.Length)
		{
			lineIndex++;
		}
		LineSegment lineSegment2 = LineSegment.Null;
		if (lineIndex > 0)
		{
			lineSegment2 = edges[lineIndex - 1];
		}
		else if (isLooping)
		{
			lineSegment2 = edges[edges.Length - 1];
		}
		LineSegment lineSegment3 = LineSegment.Null;
		if (lineIndex < edges.Length)
		{
			lineSegment3 = edges[lineIndex];
		}
		points.Add(Geometry.GetExtrudedLineSegmentIntersection(lineSegment2, lineSegment3, outerWidth));
		if (flag)
		{
			points.Add(Geometry.GetExtrudedLineSegmentIntersection(lineSegment2, lineSegment3, num2));
			points.Add(Geometry.GetExtrudedLineSegmentIntersection(lineSegment2, lineSegment3, num));
		}
		points.Add(Geometry.GetExtrudedLineSegmentIntersection(lineSegment2, lineSegment3, innerWidth));
		if (checkDirectionIsConsistent)
		{
			this.CheckDirectionIsConsistent(points, num3, lineSegment.Direction);
		}
	}

	// Token: 0x04000A1B RID: 2587
	private float width;

	// Token: 0x04000A1C RID: 2588
	private float borderWidth;

	// Token: 0x04000A1D RID: 2589
	private float dashLength;

	// Token: 0x04000A1E RID: 2590
	private float gapLength;

	// Token: 0x04000A1F RID: 2591
	private float startFade;

	// Token: 0x04000A20 RID: 2592
	private float fadeLength;
}
