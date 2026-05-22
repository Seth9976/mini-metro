using System;
using System.Runtime.CompilerServices;
using UnityEngine.UIElements.UIR;

namespace UnityEngine.UIElements
{
	// Token: 0x0200026D RID: 621
	internal static class UIRUtility
	{
		// Token: 0x06000FAD RID: 4013 RVA: 0x0003EADC File Offset: 0x0003CCDC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool ShapeWindingIsClockwise(int maskDepth, int stencilRef)
		{
			Debug.Assert(maskDepth == stencilRef || maskDepth == stencilRef + 1);
			return maskDepth == stencilRef;
		}

		// Token: 0x06000FAE RID: 4014 RVA: 0x0003EB08 File Offset: 0x0003CD08
		public static bool IsRoundRect(VisualElement ve)
		{
			IResolvedStyle resolvedStyle = ve.resolvedStyle;
			return resolvedStyle.borderTopLeftRadius >= 1E-30f || resolvedStyle.borderTopRightRadius >= 1E-30f || resolvedStyle.borderBottomLeftRadius >= 1E-30f || resolvedStyle.borderBottomRightRadius >= 1E-30f;
		}

		// Token: 0x06000FAF RID: 4015 RVA: 0x0003EB5C File Offset: 0x0003CD5C
		public static bool IsVectorImageBackground(VisualElement ve)
		{
			return ve.computedStyle.backgroundImage.vectorImage != null;
		}

		// Token: 0x06000FB0 RID: 4016 RVA: 0x0003EB88 File Offset: 0x0003CD88
		public static bool IsElementSelfHidden(VisualElement ve)
		{
			return ve.resolvedStyle.visibility == Visibility.Hidden;
		}

		// Token: 0x06000FB1 RID: 4017 RVA: 0x0003EBA8 File Offset: 0x0003CDA8
		public static void Destroy(Object obj)
		{
			bool flag = obj == null;
			if (!flag)
			{
				bool isPlaying = Application.isPlaying;
				if (isPlaying)
				{
					Object.Destroy(obj);
				}
				else
				{
					Object.DestroyImmediate(obj);
				}
			}
		}

		// Token: 0x06000FB2 RID: 4018 RVA: 0x0003EBDC File Offset: 0x0003CDDC
		public static int GetPrevPow2(int n)
		{
			int num = 0;
			while (n > 1)
			{
				n >>= 1;
				num++;
			}
			return 1 << num;
		}

		// Token: 0x06000FB3 RID: 4019 RVA: 0x0003EC0C File Offset: 0x0003CE0C
		public static int GetNextPow2(int n)
		{
			int i;
			for (i = 1; i < n; i <<= 1)
			{
			}
			return i;
		}

		// Token: 0x06000FB4 RID: 4020 RVA: 0x0003EC30 File Offset: 0x0003CE30
		public static int GetNextPow2Exp(int n)
		{
			int i = 1;
			int num = 0;
			while (i < n)
			{
				i <<= 1;
				num++;
			}
			return num;
		}

		// Token: 0x04000848 RID: 2120
		public static readonly string k_DefaultShaderName = Shaders.k_Runtime;

		// Token: 0x04000849 RID: 2121
		public static readonly string k_DefaultWorldSpaceShaderName = Shaders.k_RuntimeWorld;
	}
}
