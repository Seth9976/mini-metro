using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine.UIElements
{
	// Token: 0x0200023C RID: 572
	[NativeHeader("ModuleOverrides/com.unity.ui/Core/Native/Renderer/UIRMeshBuilder.bindings.h")]
	internal static class MeshBuilderNative
	{
		// Token: 0x06000E2D RID: 3629 RVA: 0x00039820 File Offset: 0x00037A20
		public static MeshWriteDataInterface MakeBorder(MeshBuilderNative.NativeBorderParams borderParams, float posZ)
		{
			MeshWriteDataInterface meshWriteDataInterface;
			MeshBuilderNative.MakeBorder_Injected(ref borderParams, posZ, out meshWriteDataInterface);
			return meshWriteDataInterface;
		}

		// Token: 0x06000E2E RID: 3630 RVA: 0x00039838 File Offset: 0x00037A38
		public static MeshWriteDataInterface MakeSolidRect(MeshBuilderNative.NativeRectParams rectParams, float posZ)
		{
			MeshWriteDataInterface meshWriteDataInterface;
			MeshBuilderNative.MakeSolidRect_Injected(ref rectParams, posZ, out meshWriteDataInterface);
			return meshWriteDataInterface;
		}

		// Token: 0x06000E2F RID: 3631 RVA: 0x00039850 File Offset: 0x00037A50
		public static MeshWriteDataInterface MakeTexturedRect(MeshBuilderNative.NativeRectParams rectParams, float posZ)
		{
			MeshWriteDataInterface meshWriteDataInterface;
			MeshBuilderNative.MakeTexturedRect_Injected(ref rectParams, posZ, out meshWriteDataInterface);
			return meshWriteDataInterface;
		}

		// Token: 0x06000E30 RID: 3632 RVA: 0x00039868 File Offset: 0x00037A68
		public static MeshWriteDataInterface MakeVectorGraphicsStretchBackground(Vertex[] svgVertices, ushort[] svgIndices, float svgWidth, float svgHeight, Rect targetRect, Rect sourceUV, ScaleMode scaleMode, Color tint, MeshBuilderNative.NativeColorPage colorPage, int settingIndexOffset, ref int finalVertexCount, ref int finalIndexCount)
		{
			MeshWriteDataInterface meshWriteDataInterface;
			MeshBuilderNative.MakeVectorGraphicsStretchBackground_Injected(svgVertices, svgIndices, svgWidth, svgHeight, ref targetRect, ref sourceUV, scaleMode, ref tint, ref colorPage, settingIndexOffset, ref finalVertexCount, ref finalIndexCount, out meshWriteDataInterface);
			return meshWriteDataInterface;
		}

		// Token: 0x06000E31 RID: 3633 RVA: 0x00039894 File Offset: 0x00037A94
		public static MeshWriteDataInterface MakeVectorGraphics9SliceBackground(Vertex[] svgVertices, ushort[] svgIndices, float svgWidth, float svgHeight, Rect targetRect, Vector4 sliceLTRB, Color tint, MeshBuilderNative.NativeColorPage colorPage, int settingIndexOffset)
		{
			MeshWriteDataInterface meshWriteDataInterface;
			MeshBuilderNative.MakeVectorGraphics9SliceBackground_Injected(svgVertices, svgIndices, svgWidth, svgHeight, ref targetRect, ref sliceLTRB, ref tint, ref colorPage, settingIndexOffset, out meshWriteDataInterface);
			return meshWriteDataInterface;
		}

		// Token: 0x06000E32 RID: 3634
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void MakeBorder_Injected(ref MeshBuilderNative.NativeBorderParams borderParams, float posZ, out MeshWriteDataInterface ret);

		// Token: 0x06000E33 RID: 3635
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void MakeSolidRect_Injected(ref MeshBuilderNative.NativeRectParams rectParams, float posZ, out MeshWriteDataInterface ret);

		// Token: 0x06000E34 RID: 3636
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void MakeTexturedRect_Injected(ref MeshBuilderNative.NativeRectParams rectParams, float posZ, out MeshWriteDataInterface ret);

		// Token: 0x06000E35 RID: 3637
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void MakeVectorGraphicsStretchBackground_Injected(Vertex[] svgVertices, ushort[] svgIndices, float svgWidth, float svgHeight, ref Rect targetRect, ref Rect sourceUV, ScaleMode scaleMode, ref Color tint, ref MeshBuilderNative.NativeColorPage colorPage, int settingIndexOffset, ref int finalVertexCount, ref int finalIndexCount, out MeshWriteDataInterface ret);

		// Token: 0x06000E36 RID: 3638
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void MakeVectorGraphics9SliceBackground_Injected(Vertex[] svgVertices, ushort[] svgIndices, float svgWidth, float svgHeight, ref Rect targetRect, ref Vector4 sliceLTRB, ref Color tint, ref MeshBuilderNative.NativeColorPage colorPage, int settingIndexOffset, out MeshWriteDataInterface ret);

		// Token: 0x0200023D RID: 573
		public struct NativeColorPage
		{
			// Token: 0x04000716 RID: 1814
			public int isValid;

			// Token: 0x04000717 RID: 1815
			public Color32 pageAndID;
		}

		// Token: 0x0200023E RID: 574
		public struct NativeBorderParams
		{
			// Token: 0x04000718 RID: 1816
			public Rect rect;

			// Token: 0x04000719 RID: 1817
			public Color leftColor;

			// Token: 0x0400071A RID: 1818
			public Color topColor;

			// Token: 0x0400071B RID: 1819
			public Color rightColor;

			// Token: 0x0400071C RID: 1820
			public Color bottomColor;

			// Token: 0x0400071D RID: 1821
			public float leftWidth;

			// Token: 0x0400071E RID: 1822
			public float topWidth;

			// Token: 0x0400071F RID: 1823
			public float rightWidth;

			// Token: 0x04000720 RID: 1824
			public float bottomWidth;

			// Token: 0x04000721 RID: 1825
			public Vector2 topLeftRadius;

			// Token: 0x04000722 RID: 1826
			public Vector2 topRightRadius;

			// Token: 0x04000723 RID: 1827
			public Vector2 bottomRightRadius;

			// Token: 0x04000724 RID: 1828
			public Vector2 bottomLeftRadius;

			// Token: 0x04000725 RID: 1829
			internal MeshBuilderNative.NativeColorPage leftColorPage;

			// Token: 0x04000726 RID: 1830
			internal MeshBuilderNative.NativeColorPage topColorPage;

			// Token: 0x04000727 RID: 1831
			internal MeshBuilderNative.NativeColorPage rightColorPage;

			// Token: 0x04000728 RID: 1832
			internal MeshBuilderNative.NativeColorPage bottomColorPage;
		}

		// Token: 0x0200023F RID: 575
		public struct NativeRectParams
		{
			// Token: 0x04000729 RID: 1833
			public Rect rect;

			// Token: 0x0400072A RID: 1834
			public Rect subRect;

			// Token: 0x0400072B RID: 1835
			public Rect uv;

			// Token: 0x0400072C RID: 1836
			public Rect uvRegion;

			// Token: 0x0400072D RID: 1837
			public Color color;

			// Token: 0x0400072E RID: 1838
			public ScaleMode scaleMode;

			// Token: 0x0400072F RID: 1839
			public Vector2 topLeftRadius;

			// Token: 0x04000730 RID: 1840
			public Vector2 topRightRadius;

			// Token: 0x04000731 RID: 1841
			public Vector2 bottomRightRadius;

			// Token: 0x04000732 RID: 1842
			public Vector2 bottomLeftRadius;

			// Token: 0x04000733 RID: 1843
			public Rect backgroundRepeatRect;

			// Token: 0x04000734 RID: 1844
			public Vector2 contentSize;

			// Token: 0x04000735 RID: 1845
			public Vector2 textureSize;

			// Token: 0x04000736 RID: 1846
			public float texturePixelsPerPoint;

			// Token: 0x04000737 RID: 1847
			public int leftSlice;

			// Token: 0x04000738 RID: 1848
			public int topSlice;

			// Token: 0x04000739 RID: 1849
			public int rightSlice;

			// Token: 0x0400073A RID: 1850
			public int bottomSlice;

			// Token: 0x0400073B RID: 1851
			public float sliceScale;

			// Token: 0x0400073C RID: 1852
			public Vector4 rectInset;

			// Token: 0x0400073D RID: 1853
			public MeshBuilderNative.NativeColorPage colorPage;
		}
	}
}
