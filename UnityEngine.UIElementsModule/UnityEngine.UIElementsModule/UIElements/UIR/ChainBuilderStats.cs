using System;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x020003D0 RID: 976
	internal struct ChainBuilderStats
	{
		// Token: 0x04000DAE RID: 3502
		public uint elementsAdded;

		// Token: 0x04000DAF RID: 3503
		public uint elementsRemoved;

		// Token: 0x04000DB0 RID: 3504
		public uint recursiveClipUpdates;

		// Token: 0x04000DB1 RID: 3505
		public uint recursiveClipUpdatesExpanded;

		// Token: 0x04000DB2 RID: 3506
		public uint nonRecursiveClipUpdates;

		// Token: 0x04000DB3 RID: 3507
		public uint recursiveTransformUpdates;

		// Token: 0x04000DB4 RID: 3508
		public uint recursiveTransformUpdatesExpanded;

		// Token: 0x04000DB5 RID: 3509
		public uint recursiveOpacityUpdates;

		// Token: 0x04000DB6 RID: 3510
		public uint recursiveOpacityUpdatesExpanded;

		// Token: 0x04000DB7 RID: 3511
		public uint opacityIdUpdates;

		// Token: 0x04000DB8 RID: 3512
		public uint colorUpdates;

		// Token: 0x04000DB9 RID: 3513
		public uint colorUpdatesExpanded;

		// Token: 0x04000DBA RID: 3514
		public uint recursiveVisualUpdates;

		// Token: 0x04000DBB RID: 3515
		public uint recursiveVisualUpdatesExpanded;

		// Token: 0x04000DBC RID: 3516
		public uint nonRecursiveVisualUpdates;

		// Token: 0x04000DBD RID: 3517
		public uint dirtyProcessed;

		// Token: 0x04000DBE RID: 3518
		public uint nudgeTransformed;

		// Token: 0x04000DBF RID: 3519
		public uint boneTransformed;

		// Token: 0x04000DC0 RID: 3520
		public uint skipTransformed;

		// Token: 0x04000DC1 RID: 3521
		public uint visualUpdateTransformed;

		// Token: 0x04000DC2 RID: 3522
		public uint updatedMeshAllocations;

		// Token: 0x04000DC3 RID: 3523
		public uint newMeshAllocations;

		// Token: 0x04000DC4 RID: 3524
		public uint groupTransformElementsChanged;

		// Token: 0x04000DC5 RID: 3525
		public uint immedateRenderersActive;
	}
}
