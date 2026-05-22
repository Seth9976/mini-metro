using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000170 RID: 368
public class DevViewGraph : FContainer
{
	// Token: 0x060010CA RID: 4298 RVA: 0x000610DC File Offset: 0x0005F2DC
	public DevViewGraph(int partitionId, float width, float height)
	{
		this.partitionId = partitionId;
		this.width = width;
		this.height = height;
		FPath fpath = new FPath(3, false);
		fpath.SetPoint(0, new Vector2(width * -0.5f, height * 0.5f));
		fpath.SetPoint(1, new Vector2(width * -0.5f, height * -0.5f));
		fpath.SetPoint(2, new Vector2(width * 0.5f, height * -0.5f));
		this.AddChild(new FGeoSprite(fpath.Stroke(new FSolidBrush(2f, -1f, -1f), FStrokePosition.OUTER, true, 0f, null, FStrokeAlphaFringeGeneration.All), this.partitionId, 1, null, -1, null)
		{
			color = Color.blue
		});
	}

	// Token: 0x060010CB RID: 4299 RVA: 0x000611AA File Offset: 0x0005F3AA
	public void Clear()
	{
		if (this.sprite != null)
		{
			this.sprite.RemoveFromContainer();
			this.sprite = null;
		}
	}

	// Token: 0x060010CC RID: 4300 RVA: 0x000611C8 File Offset: 0x0005F3C8
	public void SetData(List<float> data, int maxPoints, float min = -1f, float max = -1f)
	{
		this.Clear();
		int count = data.Count;
		int num = Mathf.Max(0, data.Count - maxPoints);
		if (count - num < 2)
		{
			return;
		}
		if (min == -1f)
		{
			min = data[num];
			for (int i = num + 1; i < count; i++)
			{
				min = Mathf.Min(min, data[i]);
			}
		}
		if (max == -1f)
		{
			max = data[num];
			for (int j = num + 1; j < count; j++)
			{
				max = Mathf.Max(max, data[j]);
			}
		}
		float num2 = this.width * -0.5f;
		float num3 = this.width / (float)(maxPoints - 1);
		FPath fpath = new FPath(false);
		for (int k = num; k < count; k++)
		{
			float num4 = 0f;
			if (min < max)
			{
				num4 = Mathf.Clamp((data[k] - min) / (max - min) - 0.5f, -0.5f, 0.5f);
			}
			fpath.AddPoint(new Vector2(num2 + num3 * (float)(k - num), num4 * this.height));
		}
		FGeo fgeo = fpath.Stroke(new FSolidBrush(2f, -1f, -1f), FStrokePosition.CENTER, true, 0f, null, FStrokeAlphaFringeGeneration.All);
		this.sprite = new FGeoSprite(fgeo, this.partitionId, 1, null, -1, null);
		this.sprite.color = Color.red;
		this.AddChild(this.sprite);
	}

	// Token: 0x0400099B RID: 2459
	private int partitionId;

	// Token: 0x0400099C RID: 2460
	private float width;

	// Token: 0x0400099D RID: 2461
	private float height;

	// Token: 0x0400099E RID: 2462
	private FGeoSprite sprite;
}
