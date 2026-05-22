using System;
using UnityEngine;

// Token: 0x0200004A RID: 74
public static class RXRectExtensions
{
	// Token: 0x06000291 RID: 657 RVA: 0x0000D8F4 File Offset: 0x0000BAF4
	public static Rect CloneWithExpansion(this Rect rect, float expansionAmount)
	{
		return new Rect(rect.x - expansionAmount, rect.y - expansionAmount, rect.width + expansionAmount * 2f, rect.height + expansionAmount * 2f);
	}

	// Token: 0x06000292 RID: 658 RVA: 0x0000D92C File Offset: 0x0000BB2C
	public static bool CheckIntersect(this Rect rect, Rect otherRect)
	{
		return rect.xMax >= otherRect.xMin && rect.xMin <= otherRect.xMax && rect.yMax >= otherRect.yMin && rect.yMin <= otherRect.yMax;
	}

	// Token: 0x06000293 RID: 659 RVA: 0x0000D980 File Offset: 0x0000BB80
	public static bool CheckIntersectComplex(this Rect rect, Rect otherRect)
	{
		float x = rect.x;
		float y = rect.y;
		float x2 = otherRect.x;
		float y2 = otherRect.y;
		return Mathf.Max(x, x + rect.width) >= Mathf.Min(x2, x2 + otherRect.width) && Mathf.Min(x, x + rect.width) <= Mathf.Max(x2, x2 + otherRect.width) && Mathf.Max(y, y + rect.height) >= Mathf.Max(y2, y2 + otherRect.height) && Mathf.Min(y, y + rect.height) <= Mathf.Min(y2, y2 + otherRect.height);
	}

	// Token: 0x06000294 RID: 660 RVA: 0x0000DA32 File Offset: 0x0000BC32
	public static Rect CloneAndMultiply(this Rect rect, float multiplier)
	{
		rect.x *= multiplier;
		rect.y *= multiplier;
		rect.width *= multiplier;
		rect.height *= multiplier;
		return rect;
	}

	// Token: 0x06000295 RID: 661 RVA: 0x0000DA71 File Offset: 0x0000BC71
	public static Rect CloneAndOffset(this Rect rect, float offsetX, float offsetY)
	{
		rect.x += offsetX;
		rect.y += offsetY;
		return rect;
	}

	// Token: 0x06000296 RID: 662 RVA: 0x0000DA94 File Offset: 0x0000BC94
	public static Rect CloneAndScaleThenOffset(this Rect rect, float scaleX, float scaleY, float offsetX, float offsetY)
	{
		rect.x = rect.x * scaleX + offsetX;
		rect.y = rect.y * scaleY + offsetY;
		rect.width *= scaleX;
		rect.height *= scaleY;
		return rect;
	}

	// Token: 0x06000297 RID: 663 RVA: 0x0000DAE8 File Offset: 0x0000BCE8
	public static Vector2 GetClosestInteriorPointAlongDeltaVector(this Rect rect, Vector2 targetPoint)
	{
		if (targetPoint.x >= rect.xMin && targetPoint.x <= rect.xMax && targetPoint.y >= rect.yMin && targetPoint.y <= rect.yMax)
		{
			return targetPoint;
		}
		targetPoint.Normalize();
		float num = Mathf.Abs(targetPoint.x);
		float num2 = Mathf.Abs(targetPoint.y);
		float num3 = rect.width * 0.5f;
		float num4 = rect.height * 0.5f;
		if (num3 * num2 <= num4 * num)
		{
			return targetPoint * num3 / num;
		}
		return targetPoint * num4 / num2;
	}

	// Token: 0x06000298 RID: 664 RVA: 0x0000DB91 File Offset: 0x0000BD91
	public static Vector2 GetClosestInteriorPoint(this Rect rect, Vector2 targetPoint)
	{
		return new Vector2(Mathf.Clamp(targetPoint.x, rect.xMin, rect.xMax), Mathf.Clamp(targetPoint.y, rect.yMin, rect.yMax));
	}

	// Token: 0x06000299 RID: 665 RVA: 0x0000DBCC File Offset: 0x0000BDCC
	public static bool CheckIntersectWithCircle(this Rect rect, RXCircle circle)
	{
		Vector2 closestInteriorPoint = rect.GetClosestInteriorPoint(circle.center);
		return (circle.center - closestInteriorPoint).sqrMagnitude <= circle.radiusSquared;
	}
}
