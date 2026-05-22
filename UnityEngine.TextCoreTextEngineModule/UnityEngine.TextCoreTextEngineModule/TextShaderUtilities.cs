using System;
using UnityEngine.Internal;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x02000040 RID: 64
	[ExcludeFromDocs]
	public static class TextShaderUtilities
	{
		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060001BD RID: 445 RVA: 0x000212C4 File Offset: 0x0001F4C4
		internal static Shader ShaderRef_MobileSDF
		{
			get
			{
				bool flag = TextShaderUtilities.k_ShaderRef_MobileSDF == null;
				if (flag)
				{
					TextShaderUtilities.k_ShaderRef_MobileSDF = Shader.Find("TextMeshPro/Mobile/Distance Field SSD");
					bool flag2 = TextShaderUtilities.k_ShaderRef_MobileSDF == null;
					if (flag2)
					{
						TextShaderUtilities.k_ShaderRef_MobileSDF = Shader.Find("Text/Mobile/Distance Field SSD");
					}
					bool flag3 = TextShaderUtilities.k_ShaderRef_MobileSDF == null;
					if (flag3)
					{
						TextShaderUtilities.k_ShaderRef_MobileSDF = Shader.Find("Hidden/TextCore/Distance Field SSD");
					}
				}
				return TextShaderUtilities.k_ShaderRef_MobileSDF;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060001BE RID: 446 RVA: 0x00021338 File Offset: 0x0001F538
		internal static Shader ShaderRef_MobileBitmap
		{
			get
			{
				bool flag = TextShaderUtilities.k_ShaderRef_MobileBitmap == null;
				if (flag)
				{
					TextShaderUtilities.k_ShaderRef_MobileBitmap = Shader.Find("TextMeshPro/Mobile/Bitmap");
					bool flag2 = TextShaderUtilities.k_ShaderRef_MobileBitmap == null;
					if (flag2)
					{
						TextShaderUtilities.k_ShaderRef_MobileBitmap = Shader.Find("Text/Bitmap");
					}
					bool flag3 = TextShaderUtilities.k_ShaderRef_MobileBitmap == null;
					if (flag3)
					{
						TextShaderUtilities.k_ShaderRef_MobileBitmap = Shader.Find("Hidden/Internal-GUITextureClipText");
					}
				}
				return TextShaderUtilities.k_ShaderRef_MobileBitmap;
			}
		}

		// Token: 0x060001BF RID: 447 RVA: 0x000213AC File Offset: 0x0001F5AC
		static TextShaderUtilities()
		{
			TextShaderUtilities.GetShaderPropertyIDs();
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00021434 File Offset: 0x0001F634
		internal static void GetShaderPropertyIDs()
		{
			bool flag = !TextShaderUtilities.isInitialized;
			if (flag)
			{
				TextShaderUtilities.isInitialized = true;
				TextShaderUtilities.ID_MainTex = Shader.PropertyToID("_MainTex");
				TextShaderUtilities.ID_FaceTex = Shader.PropertyToID("_FaceTex");
				TextShaderUtilities.ID_FaceColor = Shader.PropertyToID("_FaceColor");
				TextShaderUtilities.ID_FaceDilate = Shader.PropertyToID("_FaceDilate");
				TextShaderUtilities.ID_Shininess = Shader.PropertyToID("_FaceShininess");
				TextShaderUtilities.ID_OutlineOffset1 = Shader.PropertyToID("_OutlineOffset1");
				TextShaderUtilities.ID_OutlineOffset2 = Shader.PropertyToID("_OutlineOffset2");
				TextShaderUtilities.ID_OutlineOffset3 = Shader.PropertyToID("_OutlineOffset3");
				TextShaderUtilities.ID_OutlineMode = Shader.PropertyToID("_OutlineMode");
				TextShaderUtilities.ID_IsoPerimeter = Shader.PropertyToID("_IsoPerimeter");
				TextShaderUtilities.ID_Softness = Shader.PropertyToID("_Softness");
				TextShaderUtilities.ID_UnderlayColor = Shader.PropertyToID("_UnderlayColor");
				TextShaderUtilities.ID_UnderlayOffsetX = Shader.PropertyToID("_UnderlayOffsetX");
				TextShaderUtilities.ID_UnderlayOffsetY = Shader.PropertyToID("_UnderlayOffsetY");
				TextShaderUtilities.ID_UnderlayDilate = Shader.PropertyToID("_UnderlayDilate");
				TextShaderUtilities.ID_UnderlaySoftness = Shader.PropertyToID("_UnderlaySoftness");
				TextShaderUtilities.ID_UnderlayOffset = Shader.PropertyToID("_UnderlayOffset");
				TextShaderUtilities.ID_UnderlayIsoPerimeter = Shader.PropertyToID("_UnderlayIsoPerimeter");
				TextShaderUtilities.ID_WeightNormal = Shader.PropertyToID("_WeightNormal");
				TextShaderUtilities.ID_WeightBold = Shader.PropertyToID("_WeightBold");
				TextShaderUtilities.ID_OutlineTex = Shader.PropertyToID("_OutlineTex");
				TextShaderUtilities.ID_OutlineWidth = Shader.PropertyToID("_OutlineWidth");
				TextShaderUtilities.ID_OutlineSoftness = Shader.PropertyToID("_OutlineSoftness");
				TextShaderUtilities.ID_OutlineColor = Shader.PropertyToID("_OutlineColor");
				TextShaderUtilities.ID_Outline2Color = Shader.PropertyToID("_Outline2Color");
				TextShaderUtilities.ID_Outline2Width = Shader.PropertyToID("_Outline2Width");
				TextShaderUtilities.ID_Padding = Shader.PropertyToID("_Padding");
				TextShaderUtilities.ID_GradientScale = Shader.PropertyToID("_GradientScale");
				TextShaderUtilities.ID_ScaleX = Shader.PropertyToID("_ScaleX");
				TextShaderUtilities.ID_ScaleY = Shader.PropertyToID("_ScaleY");
				TextShaderUtilities.ID_PerspectiveFilter = Shader.PropertyToID("_PerspectiveFilter");
				TextShaderUtilities.ID_Sharpness = Shader.PropertyToID("_Sharpness");
				TextShaderUtilities.ID_TextureWidth = Shader.PropertyToID("_TextureWidth");
				TextShaderUtilities.ID_TextureHeight = Shader.PropertyToID("_TextureHeight");
				TextShaderUtilities.ID_BevelAmount = Shader.PropertyToID("_Bevel");
				TextShaderUtilities.ID_LightAngle = Shader.PropertyToID("_LightAngle");
				TextShaderUtilities.ID_EnvMap = Shader.PropertyToID("_Cube");
				TextShaderUtilities.ID_EnvMatrix = Shader.PropertyToID("_EnvMatrix");
				TextShaderUtilities.ID_EnvMatrixRotation = Shader.PropertyToID("_EnvMatrixRotation");
				TextShaderUtilities.ID_GlowColor = Shader.PropertyToID("_GlowColor");
				TextShaderUtilities.ID_GlowOffset = Shader.PropertyToID("_GlowOffset");
				TextShaderUtilities.ID_GlowPower = Shader.PropertyToID("_GlowPower");
				TextShaderUtilities.ID_GlowOuter = Shader.PropertyToID("_GlowOuter");
				TextShaderUtilities.ID_GlowInner = Shader.PropertyToID("_GlowInner");
				TextShaderUtilities.ID_MaskCoord = Shader.PropertyToID("_MaskCoord");
				TextShaderUtilities.ID_ClipRect = Shader.PropertyToID("_ClipRect");
				TextShaderUtilities.ID_UseClipRect = Shader.PropertyToID("_UseClipRect");
				TextShaderUtilities.ID_MaskSoftnessX = Shader.PropertyToID("_MaskSoftnessX");
				TextShaderUtilities.ID_MaskSoftnessY = Shader.PropertyToID("_MaskSoftnessY");
				TextShaderUtilities.ID_VertexOffsetX = Shader.PropertyToID("_VertexOffsetX");
				TextShaderUtilities.ID_VertexOffsetY = Shader.PropertyToID("_VertexOffsetY");
				TextShaderUtilities.ID_StencilID = Shader.PropertyToID("_Stencil");
				TextShaderUtilities.ID_StencilOp = Shader.PropertyToID("_StencilOp");
				TextShaderUtilities.ID_StencilComp = Shader.PropertyToID("_StencilComp");
				TextShaderUtilities.ID_StencilReadMask = Shader.PropertyToID("_StencilReadMask");
				TextShaderUtilities.ID_StencilWriteMask = Shader.PropertyToID("_StencilWriteMask");
				TextShaderUtilities.ID_ShaderFlags = Shader.PropertyToID("_ShaderFlags");
				TextShaderUtilities.ID_ScaleRatio_A = Shader.PropertyToID("_ScaleRatioA");
				TextShaderUtilities.ID_ScaleRatio_B = Shader.PropertyToID("_ScaleRatioB");
				TextShaderUtilities.ID_ScaleRatio_C = Shader.PropertyToID("_ScaleRatioC");
			}
		}

		// Token: 0x04000342 RID: 834
		public static int ID_MainTex;

		// Token: 0x04000343 RID: 835
		public static int ID_FaceTex;

		// Token: 0x04000344 RID: 836
		public static int ID_FaceColor;

		// Token: 0x04000345 RID: 837
		public static int ID_FaceDilate;

		// Token: 0x04000346 RID: 838
		public static int ID_Shininess;

		// Token: 0x04000347 RID: 839
		public static int ID_OutlineOffset1;

		// Token: 0x04000348 RID: 840
		public static int ID_OutlineOffset2;

		// Token: 0x04000349 RID: 841
		public static int ID_OutlineOffset3;

		// Token: 0x0400034A RID: 842
		public static int ID_OutlineMode;

		// Token: 0x0400034B RID: 843
		public static int ID_IsoPerimeter;

		// Token: 0x0400034C RID: 844
		public static int ID_Softness;

		// Token: 0x0400034D RID: 845
		public static int ID_UnderlayColor;

		// Token: 0x0400034E RID: 846
		public static int ID_UnderlayOffsetX;

		// Token: 0x0400034F RID: 847
		public static int ID_UnderlayOffsetY;

		// Token: 0x04000350 RID: 848
		public static int ID_UnderlayDilate;

		// Token: 0x04000351 RID: 849
		public static int ID_UnderlaySoftness;

		// Token: 0x04000352 RID: 850
		public static int ID_UnderlayOffset;

		// Token: 0x04000353 RID: 851
		public static int ID_UnderlayIsoPerimeter;

		// Token: 0x04000354 RID: 852
		public static int ID_WeightNormal;

		// Token: 0x04000355 RID: 853
		public static int ID_WeightBold;

		// Token: 0x04000356 RID: 854
		public static int ID_OutlineTex;

		// Token: 0x04000357 RID: 855
		public static int ID_OutlineWidth;

		// Token: 0x04000358 RID: 856
		public static int ID_OutlineSoftness;

		// Token: 0x04000359 RID: 857
		public static int ID_OutlineColor;

		// Token: 0x0400035A RID: 858
		public static int ID_Outline2Color;

		// Token: 0x0400035B RID: 859
		public static int ID_Outline2Width;

		// Token: 0x0400035C RID: 860
		public static int ID_Padding;

		// Token: 0x0400035D RID: 861
		public static int ID_GradientScale;

		// Token: 0x0400035E RID: 862
		public static int ID_ScaleX;

		// Token: 0x0400035F RID: 863
		public static int ID_ScaleY;

		// Token: 0x04000360 RID: 864
		public static int ID_PerspectiveFilter;

		// Token: 0x04000361 RID: 865
		public static int ID_Sharpness;

		// Token: 0x04000362 RID: 866
		public static int ID_TextureWidth;

		// Token: 0x04000363 RID: 867
		public static int ID_TextureHeight;

		// Token: 0x04000364 RID: 868
		public static int ID_BevelAmount;

		// Token: 0x04000365 RID: 869
		public static int ID_GlowColor;

		// Token: 0x04000366 RID: 870
		public static int ID_GlowOffset;

		// Token: 0x04000367 RID: 871
		public static int ID_GlowPower;

		// Token: 0x04000368 RID: 872
		public static int ID_GlowOuter;

		// Token: 0x04000369 RID: 873
		public static int ID_GlowInner;

		// Token: 0x0400036A RID: 874
		public static int ID_LightAngle;

		// Token: 0x0400036B RID: 875
		public static int ID_EnvMap;

		// Token: 0x0400036C RID: 876
		public static int ID_EnvMatrix;

		// Token: 0x0400036D RID: 877
		public static int ID_EnvMatrixRotation;

		// Token: 0x0400036E RID: 878
		public static int ID_MaskCoord;

		// Token: 0x0400036F RID: 879
		public static int ID_ClipRect;

		// Token: 0x04000370 RID: 880
		public static int ID_MaskSoftnessX;

		// Token: 0x04000371 RID: 881
		public static int ID_MaskSoftnessY;

		// Token: 0x04000372 RID: 882
		public static int ID_VertexOffsetX;

		// Token: 0x04000373 RID: 883
		public static int ID_VertexOffsetY;

		// Token: 0x04000374 RID: 884
		public static int ID_UseClipRect;

		// Token: 0x04000375 RID: 885
		public static int ID_StencilID;

		// Token: 0x04000376 RID: 886
		public static int ID_StencilOp;

		// Token: 0x04000377 RID: 887
		public static int ID_StencilComp;

		// Token: 0x04000378 RID: 888
		public static int ID_StencilReadMask;

		// Token: 0x04000379 RID: 889
		public static int ID_StencilWriteMask;

		// Token: 0x0400037A RID: 890
		public static int ID_ShaderFlags;

		// Token: 0x0400037B RID: 891
		public static int ID_ScaleRatio_A;

		// Token: 0x0400037C RID: 892
		public static int ID_ScaleRatio_B;

		// Token: 0x0400037D RID: 893
		public static int ID_ScaleRatio_C;

		// Token: 0x0400037E RID: 894
		public static string Keyword_Bevel = "BEVEL_ON";

		// Token: 0x0400037F RID: 895
		public static string Keyword_Glow = "GLOW_ON";

		// Token: 0x04000380 RID: 896
		public static string Keyword_Underlay = "UNDERLAY_ON";

		// Token: 0x04000381 RID: 897
		public static string Keyword_Ratios = "RATIOS_OFF";

		// Token: 0x04000382 RID: 898
		public static string Keyword_MASK_SOFT = "MASK_SOFT";

		// Token: 0x04000383 RID: 899
		public static string Keyword_MASK_HARD = "MASK_HARD";

		// Token: 0x04000384 RID: 900
		public static string Keyword_MASK_TEX = "MASK_TEX";

		// Token: 0x04000385 RID: 901
		public static string Keyword_Outline = "OUTLINE_ON";

		// Token: 0x04000386 RID: 902
		public static string ShaderTag_ZTestMode = "unity_GUIZTestMode";

		// Token: 0x04000387 RID: 903
		public static string ShaderTag_CullMode = "_CullMode";

		// Token: 0x04000388 RID: 904
		private static float m_clamp = 1f;

		// Token: 0x04000389 RID: 905
		public static bool isInitialized = false;

		// Token: 0x0400038A RID: 906
		private static Shader k_ShaderRef_MobileSDF;

		// Token: 0x0400038B RID: 907
		private static Shader k_ShaderRef_MobileBitmap;
	}
}
