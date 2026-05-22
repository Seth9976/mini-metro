using System;
using System.Runtime.CompilerServices;

namespace System.IO
{
	/// <summary>Contains information on the change that occurred.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000397 RID: 919
	public struct WaitForChangedResult
	{
		// Token: 0x060017CC RID: 6092 RVA: 0x00060016 File Offset: 0x0005E216
		internal WaitForChangedResult(WatcherChangeTypes changeType, string name, string oldName, bool timedOut)
		{
			this.ChangeType = changeType;
			this.Name = name;
			this.OldName = oldName;
			this.TimedOut = timedOut;
		}

		/// <summary>Gets or sets the type of change that occurred.</summary>
		/// <returns>One of the <see cref="T:System.IO.WatcherChangeTypes" /> values.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000530 RID: 1328
		// (set) Token: 0x060017CD RID: 6093 RVA: 0x00060035 File Offset: 0x0005E235
		public WatcherChangeTypes ChangeType
		{
			[CompilerGenerated]
			set
			{
				this.<ChangeType>k__BackingField = value;
			}
		}

		/// <summary>Gets or sets the name of the file or directory that changed.</summary>
		/// <returns>The name of the file or directory that changed.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000531 RID: 1329
		// (set) Token: 0x060017CE RID: 6094 RVA: 0x0006003E File Offset: 0x0005E23E
		public string Name
		{
			[CompilerGenerated]
			set
			{
				this.<Name>k__BackingField = value;
			}
		}

		/// <summary>Gets or sets the original name of the file or directory that was renamed.</summary>
		/// <returns>The original name of the file or directory that was renamed.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000532 RID: 1330
		// (set) Token: 0x060017CF RID: 6095 RVA: 0x00060047 File Offset: 0x0005E247
		public string OldName
		{
			[CompilerGenerated]
			set
			{
				this.<OldName>k__BackingField = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the wait operation timed out.</summary>
		/// <returns>true if the <see cref="M:System.IO.FileSystemWatcher.WaitForChanged(System.IO.WatcherChangeTypes)" /> method timed out; otherwise, false.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000533 RID: 1331
		// (set) Token: 0x060017D0 RID: 6096 RVA: 0x00060050 File Offset: 0x0005E250
		public bool TimedOut
		{
			[CompilerGenerated]
			set
			{
				this.<TimedOut>k__BackingField = value;
			}
		}

		// Token: 0x04000D27 RID: 3367
		internal static readonly WaitForChangedResult TimedOutResult = new WaitForChangedResult((WatcherChangeTypes)0, null, null, true);
	}
}
