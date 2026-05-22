using System;

namespace UnityEngine.Rendering
{
	// Token: 0x02000255 RID: 597
	public enum BuiltinRenderTextureType
	{
		// Token: 0x04000652 RID: 1618
		PropertyName = -4,
		// Token: 0x04000653 RID: 1619
		BufferPtr,
		// Token: 0x04000654 RID: 1620
		RenderTexture,
		// Token: 0x04000655 RID: 1621
		BindableTexture,
		// Token: 0x04000656 RID: 1622
		None,
		// Token: 0x04000657 RID: 1623
		CurrentActive,
		// Token: 0x04000658 RID: 1624
		CameraTarget,
		// Token: 0x04000659 RID: 1625
		Depth,
		// Token: 0x0400065A RID: 1626
		DepthNormals,
		// Token: 0x0400065B RID: 1627
		ResolvedDepth,
		// Token: 0x0400065C RID: 1628
		[Obsolete("Deferred Lighting has been removed, so PrepassNormalsSpec built-in render texture type is never used now.", false)]
		PrepassNormalsSpec = 7,
		// Token: 0x0400065D RID: 1629
		[Obsolete("Deferred Lighting has been removed, so PrepassLight built-in render texture type is never used now.", false)]
		PrepassLight,
		// Token: 0x0400065E RID: 1630
		[Obsolete("Deferred Lighting has been removed, so PrepassLightSpec built-in render texture type is never used now.", false)]
		PrepassLightSpec,
		// Token: 0x0400065F RID: 1631
		GBuffer0,
		// Token: 0x04000660 RID: 1632
		GBuffer1,
		// Token: 0x04000661 RID: 1633
		GBuffer2,
		// Token: 0x04000662 RID: 1634
		GBuffer3,
		// Token: 0x04000663 RID: 1635
		Reflections,
		// Token: 0x04000664 RID: 1636
		MotionVectors,
		// Token: 0x04000665 RID: 1637
		GBuffer4,
		// Token: 0x04000666 RID: 1638
		GBuffer5,
		// Token: 0x04000667 RID: 1639
		GBuffer6,
		// Token: 0x04000668 RID: 1640
		GBuffer7
	}
}
