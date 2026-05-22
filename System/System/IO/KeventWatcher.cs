using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace System.IO
{
	// Token: 0x020003BE RID: 958
	internal class KeventWatcher : IFileWatcher
	{
		// Token: 0x06001874 RID: 6260 RVA: 0x000027B1 File Offset: 0x000009B1
		private KeventWatcher()
		{
		}

		// Token: 0x06001875 RID: 6261 RVA: 0x00063240 File Offset: 0x00061440
		public static bool GetInstance(out IFileWatcher watcher)
		{
			if (KeventWatcher.failed)
			{
				watcher = null;
				return false;
			}
			if (KeventWatcher.instance != null)
			{
				watcher = KeventWatcher.instance;
				return true;
			}
			KeventWatcher.watches = Hashtable.Synchronized(new Hashtable());
			int num = KeventWatcher.kqueue();
			if (num == -1)
			{
				KeventWatcher.failed = true;
				watcher = null;
				return false;
			}
			KeventWatcher.close(num);
			KeventWatcher.instance = new KeventWatcher();
			watcher = KeventWatcher.instance;
			return true;
		}

		// Token: 0x06001876 RID: 6262 RVA: 0x000632A8 File Offset: 0x000614A8
		public void StartDispatching(object handle)
		{
			FileSystemWatcher fileSystemWatcher = handle as FileSystemWatcher;
			KqueueMonitor kqueueMonitor;
			if (KeventWatcher.watches.ContainsKey(fileSystemWatcher))
			{
				kqueueMonitor = (KqueueMonitor)KeventWatcher.watches[fileSystemWatcher];
			}
			else
			{
				kqueueMonitor = new KqueueMonitor(fileSystemWatcher);
				KeventWatcher.watches.Add(fileSystemWatcher, kqueueMonitor);
			}
			kqueueMonitor.Start();
		}

		// Token: 0x06001877 RID: 6263 RVA: 0x000632F8 File Offset: 0x000614F8
		public void StopDispatching(object handle)
		{
			FileSystemWatcher fileSystemWatcher = handle as FileSystemWatcher;
			KqueueMonitor kqueueMonitor = (KqueueMonitor)KeventWatcher.watches[fileSystemWatcher];
			if (kqueueMonitor == null)
			{
				return;
			}
			kqueueMonitor.Stop();
		}

		// Token: 0x06001878 RID: 6264 RVA: 0x0000306C File Offset: 0x0000126C
		public void Dispose(object handle)
		{
		}

		// Token: 0x06001879 RID: 6265
		[DllImport("libc")]
		private static extern int close(int fd);

		// Token: 0x0600187A RID: 6266
		[DllImport("libc")]
		private static extern int kqueue();

		// Token: 0x04000E08 RID: 3592
		private static bool failed;

		// Token: 0x04000E09 RID: 3593
		private static KeventWatcher instance;

		// Token: 0x04000E0A RID: 3594
		private static Hashtable watches;
	}
}
