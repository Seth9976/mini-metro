using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace UnityEngine.Yoga
{
	// Token: 0x02000011 RID: 17
	[DefaultMember("Item")]
	internal class YogaNode : IEnumerable<YogaNode>, IEnumerable
	{
		// Token: 0x06000058 RID: 88 RVA: 0x00002214 File Offset: 0x00000414
		public YogaNode(YogaConfig config = null)
		{
			this._config = ((config == null) ? YogaConfig.Default : config);
			this._ygNode = Native.YGNodeNewWithConfig(this._config.Handle);
			bool flag = this._ygNode == IntPtr.Zero;
			if (flag)
			{
				throw new InvalidOperationException("Failed to allocate native memory");
			}
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00002270 File Offset: 0x00000470
		~YogaNode()
		{
			Native.YGNodeFree(this._ygNode);
		}

		// Token: 0x17000004 RID: 4
		// (set) Token: 0x0600005A RID: 90 RVA: 0x000022A8 File Offset: 0x000004A8
		internal YogaConfig Config
		{
			set
			{
				this._config = value ?? YogaConfig.Default;
				Native.YGNodeSetConfig(this._ygNode, this._config.Handle);
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600005B RID: 91 RVA: 0x000022D4 File Offset: 0x000004D4
		public bool IsDirty
		{
			get
			{
				return Native.YGNodeIsDirty(this._ygNode);
			}
		}

		// Token: 0x0600005C RID: 92 RVA: 0x000022F1 File Offset: 0x000004F1
		public virtual void MarkDirty()
		{
			Native.YGNodeMarkDirty(this._ygNode);
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600005D RID: 93 RVA: 0x00002300 File Offset: 0x00000500
		public bool HasNewLayout
		{
			get
			{
				return Native.YGNodeGetHasNewLayout(this._ygNode);
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600005E RID: 94 RVA: 0x00002320 File Offset: 0x00000520
		public bool IsMeasureDefined
		{
			get
			{
				return this._measureFunction != null;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600005F RID: 95 RVA: 0x0000233C File Offset: 0x0000053C
		public bool IsBaselineDefined
		{
			get
			{
				return this._baselineFunction != null;
			}
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00002357 File Offset: 0x00000557
		public void CopyStyle(YogaNode srcNode)
		{
			Native.YGNodeCopyStyle(this._ygNode, srcNode._ygNode);
		}

		// Token: 0x17000009 RID: 9
		// (set) Token: 0x06000061 RID: 97 RVA: 0x0000236C File Offset: 0x0000056C
		public YogaFlexDirection FlexDirection
		{
			set
			{
				Native.YGNodeStyleSetFlexDirection(this._ygNode, value);
			}
		}

		// Token: 0x1700000A RID: 10
		// (set) Token: 0x06000062 RID: 98 RVA: 0x0000237C File Offset: 0x0000057C
		public YogaJustify JustifyContent
		{
			set
			{
				Native.YGNodeStyleSetJustifyContent(this._ygNode, value);
			}
		}

		// Token: 0x1700000B RID: 11
		// (set) Token: 0x06000063 RID: 99 RVA: 0x0000238C File Offset: 0x0000058C
		public YogaDisplay Display
		{
			set
			{
				Native.YGNodeStyleSetDisplay(this._ygNode, value);
			}
		}

		// Token: 0x1700000C RID: 12
		// (set) Token: 0x06000064 RID: 100 RVA: 0x0000239C File Offset: 0x0000059C
		public YogaAlign AlignItems
		{
			set
			{
				Native.YGNodeStyleSetAlignItems(this._ygNode, value);
			}
		}

		// Token: 0x1700000D RID: 13
		// (set) Token: 0x06000065 RID: 101 RVA: 0x000023AC File Offset: 0x000005AC
		public YogaAlign AlignSelf
		{
			set
			{
				Native.YGNodeStyleSetAlignSelf(this._ygNode, value);
			}
		}

		// Token: 0x1700000E RID: 14
		// (set) Token: 0x06000066 RID: 102 RVA: 0x000023BC File Offset: 0x000005BC
		public YogaAlign AlignContent
		{
			set
			{
				Native.YGNodeStyleSetAlignContent(this._ygNode, value);
			}
		}

		// Token: 0x1700000F RID: 15
		// (set) Token: 0x06000067 RID: 103 RVA: 0x000023CC File Offset: 0x000005CC
		public YogaPositionType PositionType
		{
			set
			{
				Native.YGNodeStyleSetPositionType(this._ygNode, value);
			}
		}

		// Token: 0x17000010 RID: 16
		// (set) Token: 0x06000068 RID: 104 RVA: 0x000023DC File Offset: 0x000005DC
		public YogaWrap Wrap
		{
			set
			{
				Native.YGNodeStyleSetFlexWrap(this._ygNode, value);
			}
		}

		// Token: 0x17000011 RID: 17
		// (set) Token: 0x06000069 RID: 105 RVA: 0x000023EC File Offset: 0x000005EC
		public float Flex
		{
			set
			{
				Native.YGNodeStyleSetFlex(this._ygNode, value);
			}
		}

		// Token: 0x17000012 RID: 18
		// (set) Token: 0x0600006A RID: 106 RVA: 0x000023FC File Offset: 0x000005FC
		public float FlexGrow
		{
			set
			{
				Native.YGNodeStyleSetFlexGrow(this._ygNode, value);
			}
		}

		// Token: 0x17000013 RID: 19
		// (set) Token: 0x0600006B RID: 107 RVA: 0x0000240C File Offset: 0x0000060C
		public float FlexShrink
		{
			set
			{
				Native.YGNodeStyleSetFlexShrink(this._ygNode, value);
			}
		}

		// Token: 0x17000014 RID: 20
		// (set) Token: 0x0600006C RID: 108 RVA: 0x0000241C File Offset: 0x0000061C
		public YogaValue FlexBasis
		{
			set
			{
				bool flag = value.Unit == YogaUnit.Percent;
				if (flag)
				{
					Native.YGNodeStyleSetFlexBasisPercent(this._ygNode, value.Value);
				}
				else
				{
					bool flag2 = value.Unit == YogaUnit.Auto;
					if (flag2)
					{
						Native.YGNodeStyleSetFlexBasisAuto(this._ygNode);
					}
					else
					{
						Native.YGNodeStyleSetFlexBasis(this._ygNode, value.Value);
					}
				}
			}
		}

		// Token: 0x17000015 RID: 21
		// (set) Token: 0x0600006D RID: 109 RVA: 0x00002484 File Offset: 0x00000684
		public YogaValue Width
		{
			set
			{
				bool flag = value.Unit == YogaUnit.Percent;
				if (flag)
				{
					Native.YGNodeStyleSetWidthPercent(this._ygNode, value.Value);
				}
				else
				{
					bool flag2 = value.Unit == YogaUnit.Auto;
					if (flag2)
					{
						Native.YGNodeStyleSetWidthAuto(this._ygNode);
					}
					else
					{
						Native.YGNodeStyleSetWidth(this._ygNode, value.Value);
					}
				}
			}
		}

		// Token: 0x17000016 RID: 22
		// (set) Token: 0x0600006E RID: 110 RVA: 0x000024EC File Offset: 0x000006EC
		public YogaValue Height
		{
			set
			{
				bool flag = value.Unit == YogaUnit.Percent;
				if (flag)
				{
					Native.YGNodeStyleSetHeightPercent(this._ygNode, value.Value);
				}
				else
				{
					bool flag2 = value.Unit == YogaUnit.Auto;
					if (flag2)
					{
						Native.YGNodeStyleSetHeightAuto(this._ygNode);
					}
					else
					{
						Native.YGNodeStyleSetHeight(this._ygNode, value.Value);
					}
				}
			}
		}

		// Token: 0x17000017 RID: 23
		// (set) Token: 0x0600006F RID: 111 RVA: 0x00002554 File Offset: 0x00000754
		public YogaValue MaxWidth
		{
			set
			{
				bool flag = value.Unit == YogaUnit.Percent;
				if (flag)
				{
					Native.YGNodeStyleSetMaxWidthPercent(this._ygNode, value.Value);
				}
				else
				{
					Native.YGNodeStyleSetMaxWidth(this._ygNode, value.Value);
				}
			}
		}

		// Token: 0x17000018 RID: 24
		// (set) Token: 0x06000070 RID: 112 RVA: 0x0000259C File Offset: 0x0000079C
		public YogaValue MaxHeight
		{
			set
			{
				bool flag = value.Unit == YogaUnit.Percent;
				if (flag)
				{
					Native.YGNodeStyleSetMaxHeightPercent(this._ygNode, value.Value);
				}
				else
				{
					Native.YGNodeStyleSetMaxHeight(this._ygNode, value.Value);
				}
			}
		}

		// Token: 0x17000019 RID: 25
		// (set) Token: 0x06000071 RID: 113 RVA: 0x000025E4 File Offset: 0x000007E4
		public YogaValue MinWidth
		{
			set
			{
				bool flag = value.Unit == YogaUnit.Percent;
				if (flag)
				{
					Native.YGNodeStyleSetMinWidthPercent(this._ygNode, value.Value);
				}
				else
				{
					Native.YGNodeStyleSetMinWidth(this._ygNode, value.Value);
				}
			}
		}

		// Token: 0x1700001A RID: 26
		// (set) Token: 0x06000072 RID: 114 RVA: 0x0000262C File Offset: 0x0000082C
		public YogaValue MinHeight
		{
			set
			{
				bool flag = value.Unit == YogaUnit.Percent;
				if (flag)
				{
					Native.YGNodeStyleSetMinHeightPercent(this._ygNode, value.Value);
				}
				else
				{
					Native.YGNodeStyleSetMinHeight(this._ygNode, value.Value);
				}
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00002674 File Offset: 0x00000874
		public float LayoutX
		{
			get
			{
				return Native.YGNodeLayoutGetLeft(this._ygNode);
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00002694 File Offset: 0x00000894
		public float LayoutY
		{
			get
			{
				return Native.YGNodeLayoutGetTop(this._ygNode);
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000075 RID: 117 RVA: 0x000026B4 File Offset: 0x000008B4
		public float LayoutRight
		{
			get
			{
				return Native.YGNodeLayoutGetRight(this._ygNode);
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000076 RID: 118 RVA: 0x000026D4 File Offset: 0x000008D4
		public float LayoutBottom
		{
			get
			{
				return Native.YGNodeLayoutGetBottom(this._ygNode);
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000077 RID: 119 RVA: 0x000026F4 File Offset: 0x000008F4
		public float LayoutWidth
		{
			get
			{
				return Native.YGNodeLayoutGetWidth(this._ygNode);
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000078 RID: 120 RVA: 0x00002714 File Offset: 0x00000914
		public float LayoutHeight
		{
			get
			{
				return Native.YGNodeLayoutGetHeight(this._ygNode);
			}
		}

		// Token: 0x17000021 RID: 33
		// (set) Token: 0x06000079 RID: 121 RVA: 0x00002731 File Offset: 0x00000931
		public YogaOverflow Overflow
		{
			set
			{
				Native.YGNodeStyleSetOverflow(this._ygNode, value);
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600007A RID: 122 RVA: 0x00002744 File Offset: 0x00000944
		public int Count
		{
			get
			{
				return (this._children != null) ? this._children.Count : 0;
			}
		}

		// Token: 0x0600007B RID: 123 RVA: 0x0000276C File Offset: 0x0000096C
		public void MarkLayoutSeen()
		{
			Native.YGNodeSetHasNewLayout(this._ygNode, false);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x0000277C File Offset: 0x0000097C
		public void Insert(int index, YogaNode node)
		{
			bool flag = this._children == null;
			if (flag)
			{
				this._children = new List<YogaNode>(4);
			}
			this._children.Insert(index, node);
			node._parent = new WeakReference(this);
			Native.YGNodeInsertChild(this._ygNode, node._ygNode, (uint)index);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x000027D4 File Offset: 0x000009D4
		public void RemoveAt(int index)
		{
			YogaNode yogaNode = this._children[index];
			yogaNode._parent = null;
			this._children.RemoveAt(index);
			Native.YGNodeRemoveChild(this._ygNode, yogaNode._ygNode);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00002818 File Offset: 0x00000A18
		public void Clear()
		{
			bool flag = this._children != null;
			if (flag)
			{
				while (this._children.Count > 0)
				{
					this.RemoveAt(this._children.Count - 1);
				}
			}
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00002860 File Offset: 0x00000A60
		public void SetMeasureFunction(MeasureFunction measureFunction)
		{
			this._measureFunction = measureFunction;
			bool flag = measureFunction == null;
			if (flag)
			{
				bool flag2 = !this.IsBaselineDefined;
				if (flag2)
				{
					Native.YGSetManagedObject(this._ygNode, null);
				}
				Native.YGNodeRemoveMeasureFunc(this._ygNode);
			}
			else
			{
				Native.YGSetManagedObject(this._ygNode, this);
				Native.YGNodeSetMeasureFunc(this._ygNode);
			}
		}

		// Token: 0x06000080 RID: 128 RVA: 0x000028C4 File Offset: 0x00000AC4
		public void CalculateLayout(float width = float.NaN, float height = float.NaN)
		{
			Native.YGNodeCalculateLayout(this._ygNode, width, height, Native.YGNodeStyleGetDirection(this._ygNode));
		}

		// Token: 0x06000081 RID: 129 RVA: 0x000028E0 File Offset: 0x00000AE0
		public static YogaSize MeasureInternal(YogaNode node, float width, YogaMeasureMode widthMode, float height, YogaMeasureMode heightMode)
		{
			bool flag = node == null || node._measureFunction == null;
			if (flag)
			{
				throw new InvalidOperationException("Measure function is not defined.");
			}
			return node._measureFunction(node, width, widthMode, height, heightMode);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00002924 File Offset: 0x00000B24
		public static float BaselineInternal(YogaNode node, float width, float height)
		{
			bool flag = node == null || node._baselineFunction == null;
			if (flag)
			{
				throw new InvalidOperationException("Baseline function is not defined.");
			}
			return node._baselineFunction(node, width, height);
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00002964 File Offset: 0x00000B64
		public IEnumerator<YogaNode> GetEnumerator()
		{
			return (this._children != null) ? ((IEnumerable<YogaNode>)this._children).GetEnumerator() : Enumerable.Empty<YogaNode>().GetEnumerator();
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00002998 File Offset: 0x00000B98
		IEnumerator IEnumerable.GetEnumerator()
		{
			return (this._children != null) ? ((IEnumerable<YogaNode>)this._children).GetEnumerator() : Enumerable.Empty<YogaNode>().GetEnumerator();
		}

		// Token: 0x17000023 RID: 35
		// (set) Token: 0x06000085 RID: 133 RVA: 0x000029C9 File Offset: 0x00000BC9
		public YogaValue Left
		{
			set
			{
				this.SetStylePosition(YogaEdge.Left, value);
			}
		}

		// Token: 0x17000024 RID: 36
		// (set) Token: 0x06000086 RID: 134 RVA: 0x000029D5 File Offset: 0x00000BD5
		public YogaValue Top
		{
			set
			{
				this.SetStylePosition(YogaEdge.Top, value);
			}
		}

		// Token: 0x17000025 RID: 37
		// (set) Token: 0x06000087 RID: 135 RVA: 0x000029E1 File Offset: 0x00000BE1
		public YogaValue Right
		{
			set
			{
				this.SetStylePosition(YogaEdge.Right, value);
			}
		}

		// Token: 0x17000026 RID: 38
		// (set) Token: 0x06000088 RID: 136 RVA: 0x000029ED File Offset: 0x00000BED
		public YogaValue Bottom
		{
			set
			{
				this.SetStylePosition(YogaEdge.Bottom, value);
			}
		}

		// Token: 0x06000089 RID: 137 RVA: 0x000029FC File Offset: 0x00000BFC
		private void SetStylePosition(YogaEdge edge, YogaValue value)
		{
			bool flag = value.Unit == YogaUnit.Percent;
			if (flag)
			{
				Native.YGNodeStyleSetPositionPercent(this._ygNode, edge, value.Value);
			}
			else
			{
				Native.YGNodeStyleSetPosition(this._ygNode, edge, value.Value);
			}
		}

		// Token: 0x17000027 RID: 39
		// (set) Token: 0x0600008A RID: 138 RVA: 0x00002A46 File Offset: 0x00000C46
		public YogaValue MarginLeft
		{
			set
			{
				this.SetStyleMargin(YogaEdge.Left, value);
			}
		}

		// Token: 0x17000028 RID: 40
		// (set) Token: 0x0600008B RID: 139 RVA: 0x00002A52 File Offset: 0x00000C52
		public YogaValue MarginTop
		{
			set
			{
				this.SetStyleMargin(YogaEdge.Top, value);
			}
		}

		// Token: 0x17000029 RID: 41
		// (set) Token: 0x0600008C RID: 140 RVA: 0x00002A5E File Offset: 0x00000C5E
		public YogaValue MarginRight
		{
			set
			{
				this.SetStyleMargin(YogaEdge.Right, value);
			}
		}

		// Token: 0x1700002A RID: 42
		// (set) Token: 0x0600008D RID: 141 RVA: 0x00002A6A File Offset: 0x00000C6A
		public YogaValue MarginBottom
		{
			set
			{
				this.SetStyleMargin(YogaEdge.Bottom, value);
			}
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00002A78 File Offset: 0x00000C78
		private void SetStyleMargin(YogaEdge edge, YogaValue value)
		{
			bool flag = value.Unit == YogaUnit.Percent;
			if (flag)
			{
				Native.YGNodeStyleSetMarginPercent(this._ygNode, edge, value.Value);
			}
			else
			{
				bool flag2 = value.Unit == YogaUnit.Auto;
				if (flag2)
				{
					Native.YGNodeStyleSetMarginAuto(this._ygNode, edge);
				}
				else
				{
					Native.YGNodeStyleSetMargin(this._ygNode, edge, value.Value);
				}
			}
		}

		// Token: 0x1700002B RID: 43
		// (set) Token: 0x0600008F RID: 143 RVA: 0x00002AE1 File Offset: 0x00000CE1
		public YogaValue PaddingLeft
		{
			set
			{
				this.SetStylePadding(YogaEdge.Left, value);
			}
		}

		// Token: 0x1700002C RID: 44
		// (set) Token: 0x06000090 RID: 144 RVA: 0x00002AED File Offset: 0x00000CED
		public YogaValue PaddingTop
		{
			set
			{
				this.SetStylePadding(YogaEdge.Top, value);
			}
		}

		// Token: 0x1700002D RID: 45
		// (set) Token: 0x06000091 RID: 145 RVA: 0x00002AF9 File Offset: 0x00000CF9
		public YogaValue PaddingRight
		{
			set
			{
				this.SetStylePadding(YogaEdge.Right, value);
			}
		}

		// Token: 0x1700002E RID: 46
		// (set) Token: 0x06000092 RID: 146 RVA: 0x00002B05 File Offset: 0x00000D05
		public YogaValue PaddingBottom
		{
			set
			{
				this.SetStylePadding(YogaEdge.Bottom, value);
			}
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00002B14 File Offset: 0x00000D14
		private void SetStylePadding(YogaEdge edge, YogaValue value)
		{
			bool flag = value.Unit == YogaUnit.Percent;
			if (flag)
			{
				Native.YGNodeStyleSetPaddingPercent(this._ygNode, edge, value.Value);
			}
			else
			{
				Native.YGNodeStyleSetPadding(this._ygNode, edge, value.Value);
			}
		}

		// Token: 0x1700002F RID: 47
		// (set) Token: 0x06000094 RID: 148 RVA: 0x00002B5E File Offset: 0x00000D5E
		public float BorderLeftWidth
		{
			set
			{
				Native.YGNodeStyleSetBorder(this._ygNode, YogaEdge.Left, value);
			}
		}

		// Token: 0x17000030 RID: 48
		// (set) Token: 0x06000095 RID: 149 RVA: 0x00002B6F File Offset: 0x00000D6F
		public float BorderTopWidth
		{
			set
			{
				Native.YGNodeStyleSetBorder(this._ygNode, YogaEdge.Top, value);
			}
		}

		// Token: 0x17000031 RID: 49
		// (set) Token: 0x06000096 RID: 150 RVA: 0x00002B80 File Offset: 0x00000D80
		public float BorderRightWidth
		{
			set
			{
				Native.YGNodeStyleSetBorder(this._ygNode, YogaEdge.Right, value);
			}
		}

		// Token: 0x17000032 RID: 50
		// (set) Token: 0x06000097 RID: 151 RVA: 0x00002B91 File Offset: 0x00000D91
		public float BorderBottomWidth
		{
			set
			{
				Native.YGNodeStyleSetBorder(this._ygNode, YogaEdge.Bottom, value);
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00002BA4 File Offset: 0x00000DA4
		public float LayoutMarginLeft
		{
			get
			{
				return Native.YGNodeLayoutGetMargin(this._ygNode, YogaEdge.Left);
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000099 RID: 153 RVA: 0x00002BC4 File Offset: 0x00000DC4
		public float LayoutMarginTop
		{
			get
			{
				return Native.YGNodeLayoutGetMargin(this._ygNode, YogaEdge.Top);
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600009A RID: 154 RVA: 0x00002BE4 File Offset: 0x00000DE4
		public float LayoutMarginRight
		{
			get
			{
				return Native.YGNodeLayoutGetMargin(this._ygNode, YogaEdge.Right);
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600009B RID: 155 RVA: 0x00002C04 File Offset: 0x00000E04
		public float LayoutMarginBottom
		{
			get
			{
				return Native.YGNodeLayoutGetMargin(this._ygNode, YogaEdge.Bottom);
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00002C24 File Offset: 0x00000E24
		public float LayoutPaddingLeft
		{
			get
			{
				return Native.YGNodeLayoutGetPadding(this._ygNode, YogaEdge.Left);
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600009D RID: 157 RVA: 0x00002C44 File Offset: 0x00000E44
		public float LayoutPaddingTop
		{
			get
			{
				return Native.YGNodeLayoutGetPadding(this._ygNode, YogaEdge.Top);
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600009E RID: 158 RVA: 0x00002C64 File Offset: 0x00000E64
		public float LayoutPaddingRight
		{
			get
			{
				return Native.YGNodeLayoutGetPadding(this._ygNode, YogaEdge.Right);
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600009F RID: 159 RVA: 0x00002C84 File Offset: 0x00000E84
		public float LayoutPaddingBottom
		{
			get
			{
				return Native.YGNodeLayoutGetPadding(this._ygNode, YogaEdge.Bottom);
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x00002CA4 File Offset: 0x00000EA4
		public float LayoutBorderLeft
		{
			get
			{
				return Native.YGNodeLayoutGetBorder(this._ygNode, YogaEdge.Left);
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x00002CC4 File Offset: 0x00000EC4
		public float LayoutBorderTop
		{
			get
			{
				return Native.YGNodeLayoutGetBorder(this._ygNode, YogaEdge.Top);
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x00002CE4 File Offset: 0x00000EE4
		public float LayoutBorderRight
		{
			get
			{
				return Native.YGNodeLayoutGetBorder(this._ygNode, YogaEdge.Right);
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x00002D04 File Offset: 0x00000F04
		public float LayoutBorderBottom
		{
			get
			{
				return Native.YGNodeLayoutGetBorder(this._ygNode, YogaEdge.Bottom);
			}
		}

		// Token: 0x04000034 RID: 52
		internal IntPtr _ygNode;

		// Token: 0x04000035 RID: 53
		private YogaConfig _config;

		// Token: 0x04000036 RID: 54
		private WeakReference _parent;

		// Token: 0x04000037 RID: 55
		private List<YogaNode> _children;

		// Token: 0x04000038 RID: 56
		private MeasureFunction _measureFunction;

		// Token: 0x04000039 RID: 57
		private BaselineFunction _baselineFunction;

		// Token: 0x0400003A RID: 58
		private object _data;
	}
}
