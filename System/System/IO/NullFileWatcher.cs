using System;

namespace System.IO
{
	// Token: 0x020003C0 RID: 960
	internal class NullFileWatcher : IFileWatcher
	{
		// Token: 0x0600187B RID: 6267 RVA: 0x0000306C File Offset: 0x0000126C
		public void StartDispatching(object handle)
		{
		}

		// Token: 0x0600187C RID: 6268 RVA: 0x0000306C File Offset: 0x0000126C
		public void StopDispatching(object handle)
		{
		}

		// Token: 0x0600187D RID: 6269 RVA: 0x0000306C File Offset: 0x0000126C
		public void Dispose(object handle)
		{
		}

		// Token: 0x0600187E RID: 6270 RVA: 0x00063328 File Offset: 0x00061528
		public static bool GetInstance(out IFileWatcher watcher)
		{
			if (NullFileWatcher.instance != null)
			{
				watcher = NullFileWatcher.instance;
				return true;
			}
			IFileWatcher fileWatcher;
			watcher = (fileWatcher = new NullFileWatcher());
			NullFileWatcher.instance = fileWatcher;
			return true;
		}

		// Token: 0x04000E14 RID: 3604
		private static IFileWatcher instance;
	}
}
