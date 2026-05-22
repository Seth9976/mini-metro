using System;
using System.Runtime.CompilerServices;
using UnityEngine.UIElements.UIR.Implementation;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x020003D9 RID: 985
	internal struct RenderChainVEData
	{
		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x06001A0A RID: 6666 RVA: 0x00070C38 File Offset: 0x0006EE38
		internal RenderChainCommand lastClosingOrLastCommand
		{
			get
			{
				return this.lastClosingCommand ?? this.lastCommand;
			}
		}

		// Token: 0x06001A0B RID: 6667 RVA: 0x00070C5C File Offset: 0x0006EE5C
		internal static bool AllocatesID(BMPAlloc alloc)
		{
			return alloc.ownedState == OwnedState.Owned && alloc.IsValid();
		}

		// Token: 0x06001A0C RID: 6668 RVA: 0x00070C84 File Offset: 0x0006EE84
		internal static bool InheritsID(BMPAlloc alloc)
		{
			return alloc.ownedState == OwnedState.Inherited && alloc.IsValid();
		}

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x06001A0D RID: 6669 RVA: 0x00070CA8 File Offset: 0x0006EEA8
		public bool isIgnoringDynamicColorHint
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return (this.flags & RenderDataFlags.IsIgnoringDynamicColorHint) == RenderDataFlags.IsIgnoringDynamicColorHint;
			}
		}

		// Token: 0x04000E15 RID: 3605
		internal VisualElement prev;

		// Token: 0x04000E16 RID: 3606
		internal VisualElement next;

		// Token: 0x04000E17 RID: 3607
		internal VisualElement groupTransformAncestor;

		// Token: 0x04000E18 RID: 3608
		internal VisualElement boneTransformAncestor;

		// Token: 0x04000E19 RID: 3609
		internal VisualElement prevDirty;

		// Token: 0x04000E1A RID: 3610
		internal VisualElement nextDirty;

		// Token: 0x04000E1B RID: 3611
		internal RenderDataFlags flags;

		// Token: 0x04000E1C RID: 3612
		internal int hierarchyDepth;

		// Token: 0x04000E1D RID: 3613
		internal RenderDataDirtyTypes dirtiedValues;

		// Token: 0x04000E1E RID: 3614
		internal uint dirtyID;

		// Token: 0x04000E1F RID: 3615
		internal RenderChainCommand firstCommand;

		// Token: 0x04000E20 RID: 3616
		internal RenderChainCommand lastCommand;

		// Token: 0x04000E21 RID: 3617
		internal RenderChainCommand firstClosingCommand;

		// Token: 0x04000E22 RID: 3618
		internal RenderChainCommand lastClosingCommand;

		// Token: 0x04000E23 RID: 3619
		internal bool isInChain;

		// Token: 0x04000E24 RID: 3620
		internal bool isHierarchyHidden;

		// Token: 0x04000E25 RID: 3621
		internal bool localFlipsWinding;

		// Token: 0x04000E26 RID: 3622
		internal bool localTransformScaleZero;

		// Token: 0x04000E27 RID: 3623
		internal bool worldFlipsWinding;

		// Token: 0x04000E28 RID: 3624
		public bool worldTransformScaleZero;

		// Token: 0x04000E29 RID: 3625
		internal ClipMethod clipMethod;

		// Token: 0x04000E2A RID: 3626
		internal int childrenStencilRef;

		// Token: 0x04000E2B RID: 3627
		internal int childrenMaskDepth;

		// Token: 0x04000E2C RID: 3628
		internal bool disableNudging;

		// Token: 0x04000E2D RID: 3629
		internal MeshHandle data;

		// Token: 0x04000E2E RID: 3630
		internal MeshHandle closingData;

		// Token: 0x04000E2F RID: 3631
		internal Matrix4x4 verticesSpace;

		// Token: 0x04000E30 RID: 3632
		internal int displacementUVStart;

		// Token: 0x04000E31 RID: 3633
		internal int displacementUVEnd;

		// Token: 0x04000E32 RID: 3634
		internal BMPAlloc transformID;

		// Token: 0x04000E33 RID: 3635
		internal BMPAlloc clipRectID;

		// Token: 0x04000E34 RID: 3636
		internal BMPAlloc opacityID;

		// Token: 0x04000E35 RID: 3637
		internal BMPAlloc textCoreSettingsID;

		// Token: 0x04000E36 RID: 3638
		internal BMPAlloc colorID;

		// Token: 0x04000E37 RID: 3639
		internal BMPAlloc backgroundColorID;

		// Token: 0x04000E38 RID: 3640
		internal BMPAlloc borderLeftColorID;

		// Token: 0x04000E39 RID: 3641
		internal BMPAlloc borderTopColorID;

		// Token: 0x04000E3A RID: 3642
		internal BMPAlloc borderRightColorID;

		// Token: 0x04000E3B RID: 3643
		internal BMPAlloc borderBottomColorID;

		// Token: 0x04000E3C RID: 3644
		internal BMPAlloc tintColorID;

		// Token: 0x04000E3D RID: 3645
		internal float compositeOpacity;

		// Token: 0x04000E3E RID: 3646
		internal Color backgroundColor;

		// Token: 0x04000E3F RID: 3647
		internal BasicNode<TextureEntry> textures;
	}
}
