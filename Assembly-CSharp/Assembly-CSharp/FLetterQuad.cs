using System;
using UnityEngine;

// Token: 0x02000010 RID: 16
public struct FLetterQuad
{
	// Token: 0x06000073 RID: 115 RVA: 0x000048D4 File Offset: 0x00002AD4
	public void CalculateVectors()
	{
		this.topLeft.Set(this.rect.xMin, this.rect.yMax);
		this.topRight.Set(this.rect.xMax, this.rect.yMax);
		this.bottomRight.Set(this.rect.xMax, this.rect.yMin);
		this.bottomLeft.Set(this.rect.xMin, this.rect.yMin);
	}

	// Token: 0x06000074 RID: 116 RVA: 0x00004968 File Offset: 0x00002B68
	public void CalculateVectors(float offsetX, float offsetY)
	{
		this.topLeft.Set(this.rect.xMin + offsetX, this.rect.yMax + offsetY);
		this.topRight.Set(this.rect.xMax + offsetX, this.rect.yMax + offsetY);
		this.bottomRight.Set(this.rect.xMax + offsetX, this.rect.yMin + offsetY);
		this.bottomLeft.Set(this.rect.xMin + offsetX, this.rect.yMin + offsetY);
	}

	// Token: 0x06000075 RID: 117 RVA: 0x00004A0C File Offset: 0x00002C0C
	public void CalculateVectorsToWholePixels(float offsetX, float offsetY)
	{
		float displayScaleInverse = Futile.displayScaleInverse;
		float num = (this.rect.xMin + offsetX) % displayScaleInverse;
		float num2 = (this.rect.yMin + offsetY) % displayScaleInverse;
		offsetX -= num;
		offsetY -= num2;
		float num3 = this.rect.xMin + offsetX;
		float num4 = this.rect.xMax + offsetX;
		float num5 = this.rect.yMax + offsetY;
		float num6 = this.rect.yMin + offsetY;
		this.topLeft.x = num3;
		this.topLeft.y = num5;
		this.topRight.x = num4;
		this.topRight.y = num5;
		this.bottomRight.x = num4;
		this.bottomRight.y = num6;
		this.bottomLeft.x = num3;
		this.bottomLeft.y = num6;
	}

	// Token: 0x0400006D RID: 109
	public FCharInfo charInfo;

	// Token: 0x0400006E RID: 110
	public Rect rect;

	// Token: 0x0400006F RID: 111
	public Vector2 topLeft;

	// Token: 0x04000070 RID: 112
	public Vector2 topRight;

	// Token: 0x04000071 RID: 113
	public Vector2 bottomRight;

	// Token: 0x04000072 RID: 114
	public Vector2 bottomLeft;
}
