using System;

namespace GAudio
{
	// Token: 0x0200043F RID: 1087
	public abstract class AGATLoadingOperation
	{
		// Token: 0x17000AAA RID: 2730
		// (get) Token: 0x06002BE8 RID: 11240 RVA: 0x00104722 File Offset: 0x00102922
		// (set) Token: 0x06002BE9 RID: 11241 RVA: 0x0010472A File Offset: 0x0010292A
		public FileLoadProgressHandler OnFileLoadProgress { get; set; }

		// Token: 0x17000AAB RID: 2731
		// (get) Token: 0x06002BEA RID: 11242 RVA: 0x00104733 File Offset: 0x00102933
		// (set) Token: 0x06002BEB RID: 11243 RVA: 0x0010473B File Offset: 0x0010293B
		public FileLoadedHandler OnFileWasLoaded { get; set; }

		// Token: 0x17000AAC RID: 2732
		// (get) Token: 0x06002BEC RID: 11244 RVA: 0x00104744 File Offset: 0x00102944
		// (set) Token: 0x06002BED RID: 11245 RVA: 0x0010474C File Offset: 0x0010294C
		public OperationCompletedHandler OnOperationCompleted { get; set; }

		// Token: 0x17000AAD RID: 2733
		// (get) Token: 0x06002BEE RID: 11246 RVA: 0x00104755 File Offset: 0x00102955
		// (set) Token: 0x06002BEF RID: 11247 RVA: 0x0010475D File Offset: 0x0010295D
		public LoadOperationStatus Status { get; protected set; }

		// Token: 0x17000AAE RID: 2734
		// (get) Token: 0x06002BF0 RID: 11248 RVA: 0x00104766 File Offset: 0x00102966
		// (set) Token: 0x06002BF1 RID: 11249 RVA: 0x0010476E File Offset: 0x0010296E
		public LoadOperationFailReason FailReason { get; protected set; }

		// Token: 0x17000AAF RID: 2735
		// (get) Token: 0x06002BF2 RID: 11250 RVA: 0x00104777 File Offset: 0x00102977
		// (set) Token: 0x06002BF3 RID: 11251 RVA: 0x0010477F File Offset: 0x0010297F
		public string CurrentFileName { get; protected set; }

		// Token: 0x06002BF4 RID: 11252
		public abstract bool AddFile(string relativePath, PathRelativeType pathType);
	}
}
