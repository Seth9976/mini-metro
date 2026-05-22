using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Yoga
{
	// Token: 0x02000010 RID: 16
	[NativeHeader("ModuleOverrides/com.unity.ui/Core/Native/YogaNative.bindings.h")]
	internal static class Native
	{
		// Token: 0x06000011 RID: 17
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern IntPtr YGNodeNewWithConfig(IntPtr config);

		// Token: 0x06000012 RID: 18 RVA: 0x00002198 File Offset: 0x00000398
		public static void YGNodeFree(IntPtr ygNode)
		{
			bool flag = ygNode == IntPtr.Zero;
			if (!flag)
			{
				Native.YGNodeFreeInternal(ygNode);
			}
		}

		// Token: 0x06000013 RID: 19
		[FreeFunction(Name = "YGNodeFree", IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void YGNodeFreeInternal(IntPtr ygNode);

		// Token: 0x06000014 RID: 20
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGSetManagedObject(IntPtr ygNode, YogaNode node);

		// Token: 0x06000015 RID: 21
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeSetConfig(IntPtr ygNode, IntPtr config);

		// Token: 0x06000016 RID: 22
		[FreeFunction(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern IntPtr YGConfigGetDefault();

		// Token: 0x06000017 RID: 23
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern IntPtr YGConfigNew();

		// Token: 0x06000018 RID: 24 RVA: 0x000021C0 File Offset: 0x000003C0
		public static void YGConfigFree(IntPtr config)
		{
			bool flag = config == IntPtr.Zero;
			if (!flag)
			{
				Native.YGConfigFreeInternal(config);
			}
		}

		// Token: 0x06000019 RID: 25
		[FreeFunction(Name = "YGConfigFree", IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void YGConfigFreeInternal(IntPtr config);

		// Token: 0x0600001A RID: 26
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGConfigSetUseWebDefaults(IntPtr config, bool useWebDefaults);

		// Token: 0x0600001B RID: 27
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern bool YGConfigGetUseWebDefaults(IntPtr config);

		// Token: 0x0600001C RID: 28
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGConfigSetPointScaleFactor(IntPtr config, float pixelsInPoint);

		// Token: 0x0600001D RID: 29
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeInsertChild(IntPtr node, IntPtr child, uint index);

		// Token: 0x0600001E RID: 30
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeRemoveChild(IntPtr node, IntPtr child);

		// Token: 0x0600001F RID: 31
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeCalculateLayout(IntPtr node, float availableWidth, float availableHeight, YogaDirection parentDirection);

		// Token: 0x06000020 RID: 32
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeMarkDirty(IntPtr node);

		// Token: 0x06000021 RID: 33
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern bool YGNodeIsDirty(IntPtr node);

		// Token: 0x06000022 RID: 34
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeCopyStyle(IntPtr dstNode, IntPtr srcNode);

		// Token: 0x06000023 RID: 35
		[FreeFunction(Name = "YogaCallback::SetMeasureFunc")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeSetMeasureFunc(IntPtr node);

		// Token: 0x06000024 RID: 36
		[FreeFunction(Name = "YogaCallback::RemoveMeasureFunc")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeRemoveMeasureFunc(IntPtr node);

		// Token: 0x06000025 RID: 37 RVA: 0x000021E6 File Offset: 0x000003E6
		[RequiredByNativeCode]
		public unsafe static void YGNodeMeasureInvoke(YogaNode node, float width, YogaMeasureMode widthMode, float height, YogaMeasureMode heightMode, IntPtr returnValueAddress)
		{
			*(YogaSize*)(void*)returnValueAddress = YogaNode.MeasureInternal(node, width, widthMode, height, heightMode);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002200 File Offset: 0x00000400
		[RequiredByNativeCode]
		public unsafe static void YGNodeBaselineInvoke(YogaNode node, float width, float height, IntPtr returnValueAddress)
		{
			*(float*)(void*)returnValueAddress = YogaNode.BaselineInternal(node, width, height);
		}

		// Token: 0x06000027 RID: 39
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeSetHasNewLayout(IntPtr node, bool hasNewLayout);

		// Token: 0x06000028 RID: 40
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern bool YGNodeGetHasNewLayout(IntPtr node);

		// Token: 0x06000029 RID: 41
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern YogaDirection YGNodeStyleGetDirection(IntPtr node);

		// Token: 0x0600002A RID: 42
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeStyleSetFlexDirection(IntPtr node, YogaFlexDirection flexDirection);

		// Token: 0x0600002B RID: 43
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeStyleSetJustifyContent(IntPtr node, YogaJustify justifyContent);

		// Token: 0x0600002C RID: 44
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeStyleSetAlignContent(IntPtr node, YogaAlign alignContent);

		// Token: 0x0600002D RID: 45
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeStyleSetAlignItems(IntPtr node, YogaAlign alignItems);

		// Token: 0x0600002E RID: 46
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeStyleSetAlignSelf(IntPtr node, YogaAlign alignSelf);

		// Token: 0x0600002F RID: 47
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeStyleSetPositionType(IntPtr node, YogaPositionType positionType);

		// Token: 0x06000030 RID: 48
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeStyleSetFlexWrap(IntPtr node, YogaWrap flexWrap);

		// Token: 0x06000031 RID: 49
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeStyleSetOverflow(IntPtr node, YogaOverflow flexWrap);

		// Token: 0x06000032 RID: 50
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeStyleSetDisplay(IntPtr node, YogaDisplay display);

		// Token: 0x06000033 RID: 51
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeStyleSetFlex(IntPtr node, float flex);

		// Token: 0x06000034 RID: 52
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeStyleSetFlexGrow(IntPtr node, float flexGrow);

		// Token: 0x06000035 RID: 53
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeStyleSetFlexShrink(IntPtr node, float flexShrink);

		// Token: 0x06000036 RID: 54
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeStyleSetFlexBasis(IntPtr node, float flexBasis);

		// Token: 0x06000037 RID: 55
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeStyleSetFlexBasisPercent(IntPtr node, float flexBasis);

		// Token: 0x06000038 RID: 56
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeStyleSetFlexBasisAuto(IntPtr node);

		// Token: 0x06000039 RID: 57
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeStyleSetWidth(IntPtr node, float width);

		// Token: 0x0600003A RID: 58
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeStyleSetWidthPercent(IntPtr node, float width);

		// Token: 0x0600003B RID: 59
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeStyleSetWidthAuto(IntPtr node);

		// Token: 0x0600003C RID: 60
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeStyleSetHeight(IntPtr node, float height);

		// Token: 0x0600003D RID: 61
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeStyleSetHeightPercent(IntPtr node, float height);

		// Token: 0x0600003E RID: 62
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeStyleSetHeightAuto(IntPtr node);

		// Token: 0x0600003F RID: 63
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeStyleSetMinWidth(IntPtr node, float minWidth);

		// Token: 0x06000040 RID: 64
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeStyleSetMinWidthPercent(IntPtr node, float minWidth);

		// Token: 0x06000041 RID: 65
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeStyleSetMinHeight(IntPtr node, float minHeight);

		// Token: 0x06000042 RID: 66
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeStyleSetMinHeightPercent(IntPtr node, float minHeight);

		// Token: 0x06000043 RID: 67
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeStyleSetMaxWidth(IntPtr node, float maxWidth);

		// Token: 0x06000044 RID: 68
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeStyleSetMaxWidthPercent(IntPtr node, float maxWidth);

		// Token: 0x06000045 RID: 69
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeStyleSetMaxHeight(IntPtr node, float maxHeight);

		// Token: 0x06000046 RID: 70
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeStyleSetMaxHeightPercent(IntPtr node, float maxHeight);

		// Token: 0x06000047 RID: 71
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeStyleSetPosition(IntPtr node, YogaEdge edge, float position);

		// Token: 0x06000048 RID: 72
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeStyleSetPositionPercent(IntPtr node, YogaEdge edge, float position);

		// Token: 0x06000049 RID: 73
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeStyleSetMargin(IntPtr node, YogaEdge edge, float margin);

		// Token: 0x0600004A RID: 74
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeStyleSetMarginPercent(IntPtr node, YogaEdge edge, float margin);

		// Token: 0x0600004B RID: 75
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeStyleSetMarginAuto(IntPtr node, YogaEdge edge);

		// Token: 0x0600004C RID: 76
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeStyleSetPadding(IntPtr node, YogaEdge edge, float padding);

		// Token: 0x0600004D RID: 77
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeStyleSetPaddingPercent(IntPtr node, YogaEdge edge, float padding);

		// Token: 0x0600004E RID: 78
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void YGNodeStyleSetBorder(IntPtr node, YogaEdge edge, float border);

		// Token: 0x0600004F RID: 79
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern float YGNodeLayoutGetLeft(IntPtr node);

		// Token: 0x06000050 RID: 80
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern float YGNodeLayoutGetTop(IntPtr node);

		// Token: 0x06000051 RID: 81
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern float YGNodeLayoutGetRight(IntPtr node);

		// Token: 0x06000052 RID: 82
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern float YGNodeLayoutGetBottom(IntPtr node);

		// Token: 0x06000053 RID: 83
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern float YGNodeLayoutGetWidth(IntPtr node);

		// Token: 0x06000054 RID: 84
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern float YGNodeLayoutGetHeight(IntPtr node);

		// Token: 0x06000055 RID: 85
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern float YGNodeLayoutGetMargin(IntPtr node, YogaEdge edge);

		// Token: 0x06000056 RID: 86
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern float YGNodeLayoutGetPadding(IntPtr node, YogaEdge edge);

		// Token: 0x06000057 RID: 87
		[FreeFunction]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern float YGNodeLayoutGetBorder(IntPtr node, YogaEdge edge);
	}
}
