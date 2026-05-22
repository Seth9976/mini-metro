using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000248 RID: 584
	internal class RepaintData
	{
		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000E46 RID: 3654 RVA: 0x00039A7C File Offset: 0x00037C7C
		public Matrix4x4 currentOffset { get; } = Matrix4x4.identity;

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000E47 RID: 3655 RVA: 0x00039A84 File Offset: 0x00037C84
		public Rect currentWorldClip { get; }

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000E48 RID: 3656 RVA: 0x00039A8C File Offset: 0x00037C8C
		// (set) Token: 0x06000E49 RID: 3657 RVA: 0x00039A94 File Offset: 0x00037C94
		public Event repaintEvent { get; set; }
	}
}
