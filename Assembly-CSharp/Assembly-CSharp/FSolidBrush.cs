using System;
using UnityEngine;

// Token: 0x02000198 RID: 408
public class FSolidBrush : FBrush
{
	// Token: 0x06001207 RID: 4615 RVA: 0x00067CD8 File Offset: 0x00065ED8
	public FSolidBrush(float width, float startFade = -1f, float fadeLength = -1f)
	{
		this.width = width;
		this.startFade = startFade;
		this.fadeLength = fadeLength;
	}

	// Token: 0x06001208 RID: 4616 RVA: 0x00067CF8 File Offset: 0x00065EF8
	public FGeo Stroke(FPath path, FStrokePosition position, FStrokeAlphaFringeGeneration alphaFringeGeneration, bool indexGeo, float previouslyStrokedLength = 0f)
	{
		float num = 0f;
		float num2 = 0f;
		switch (position)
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
		if (this.startFade >= 0f && !path.isLooping)
		{
			num3 = this.startFade + this.fadeLength - previouslyStrokedLength;
			if (num3 <= 0f)
			{
				return null;
			}
		}
		FPath.EdgeList edges = path.GetEdges(num3, this.startFade - previouslyStrokedLength);
		if (edges.Length == 0)
		{
			return null;
		}
		int num4 = (path.isLooping ? path.count : (edges.Length + 1));
		Vector2[] array = new Vector2[num4 * 2];
		for (int i = 0; i < num4; i++)
		{
			LineSegment lineSegment = LineSegment.Null;
			if (i > 0)
			{
				lineSegment = edges[i - 1];
			}
			else if (path.isLooping)
			{
				lineSegment = edges[edges.Length - 1];
			}
			LineSegment lineSegment2 = LineSegment.Null;
			if (i < edges.Length)
			{
				lineSegment2 = edges[i];
			}
			array[i * 2 + 1] = Geometry.GetExtrudedLineSegmentIntersection(lineSegment, lineSegment2, num);
			array[i * 2] = Geometry.GetExtrudedLineSegmentIntersection(lineSegment, lineSegment2, num2);
		}
		int length = edges.Length;
		FGeo fgeo = new FGeo(FFacetType.Triangle, indexGeo, FVertexType.POSITION | FVertexType.NORMAL | FVertexType.ALPHA);
		bool flag = false;
		float num5 = previouslyStrokedLength;
		for (int j = 0; j < length; j++)
		{
			int num6 = 255;
			int num7 = 255;
			if (this.startFade >= 0f && !path.isLooping)
			{
				num6 = (int)((1f - Mathf.Clamp01((num5 - this.startFade) / this.fadeLength)) * 255f);
				num5 += edges[j].Length;
				num7 = (int)((1f - Mathf.Clamp01((num5 - this.startFade) / this.fadeLength)) * 255f);
				flag |= num6 < 255 || num7 < 255;
			}
			int num8 = ((j == num4 - 1) ? 0 : ((j + 1) * 2));
			int num9 = fgeo.AddVertex(array[j * 2], Vector2.zero, num6, true);
			int num10 = fgeo.AddVertex(array[num8 + 1], Vector2.zero, num7, true);
			fgeo.AddVertex(array[j * 2 + 1], Vector2.zero, num6, true);
			fgeo.AddIndex(num9);
			fgeo.AddVertex(array[num8], Vector2.zero, num7, true);
			fgeo.AddIndex(num10);
		}
		if (alphaFringeGeneration != FStrokeAlphaFringeGeneration.None)
		{
			if (path.isLooping)
			{
				FPath fpath = new FPath(path.count, true);
				for (int k = 0; k < path.count; k++)
				{
					fpath.SetPoint(path.count - 1 - k, array[k * 2 + 1]);
				}
				fgeo.AddAlphaFringe(fpath, false);
				for (int l = 0; l < path.count; l++)
				{
					fpath.SetPoint(l, array[l * 2]);
				}
				fgeo.AddAlphaFringe(fpath, false);
			}
			else if (alphaFringeGeneration == FStrokeAlphaFringeGeneration.Sides)
			{
				FPath fpath2 = new FPath(edges.Length + 1, false);
				for (int m = 0; m < edges.Length + 1; m++)
				{
					fpath2.SetPoint(m, array[m * 2]);
				}
				fgeo.AddAlphaFringe(fpath2, flag);
				for (int n = 0; n < edges.Length + 1; n++)
				{
					fpath2.SetPoint(n, array[(edges.Length - n) * 2 + 1]);
				}
				fgeo.AddAlphaFringe(fpath2, flag);
			}
			else
			{
				FPath fpath3 = new FPath((edges.Length + 1) * 2, true);
				for (int num11 = 0; num11 < edges.Length + 1; num11++)
				{
					fpath3.SetPoint((edges.Length + 1) * 2 - 1 - num11, array[(edges.Length - num11) * 2]);
					fpath3.SetPoint((edges.Length + 1) * 2 - 1 - (edges.Length + 1 + num11), array[num11 * 2 + 1]);
				}
				fgeo.AddAlphaFringe(fpath3, flag);
			}
		}
		return fgeo;
	}

	// Token: 0x04000A6E RID: 2670
	private float width;

	// Token: 0x04000A6F RID: 2671
	private float startFade;

	// Token: 0x04000A70 RID: 2672
	private float fadeLength;
}
