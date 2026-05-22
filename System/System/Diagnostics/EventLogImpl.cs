using System;
using System.Globalization;
using System.Reflection;

namespace System.Diagnostics
{
	// Token: 0x020001CC RID: 460
	[DefaultMember("Item")]
	internal abstract class EventLogImpl
	{
		// Token: 0x06000AE7 RID: 2791 RVA: 0x000356F4 File Offset: 0x000338F4
		protected EventLogImpl(EventLog coreEventLog)
		{
			this._coreEventLog = coreEventLog;
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000AE8 RID: 2792 RVA: 0x00035703 File Offset: 0x00033903
		protected EventLog CoreEventLog
		{
			get
			{
				return this._coreEventLog;
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000AE9 RID: 2793 RVA: 0x0003570C File Offset: 0x0003390C
		public int EntryCount
		{
			get
			{
				if (this._coreEventLog.Log == null || this._coreEventLog.Log.Length == 0)
				{
					throw new ArgumentException("Log property is not set.");
				}
				if (!EventLog.Exists(this._coreEventLog.Log, this._coreEventLog.MachineName))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The event log '{0}' on  computer '{1}' does not exist.", this._coreEventLog.Log, this._coreEventLog.MachineName));
				}
				return this.GetEntryCount();
			}
		}

		// Token: 0x06000AEA RID: 2794
		public abstract void DisableNotification();

		// Token: 0x06000AEB RID: 2795
		public abstract void EnableNotification();

		// Token: 0x06000AEC RID: 2796
		public abstract void BeginInit();

		// Token: 0x06000AED RID: 2797
		public abstract void Close();

		// Token: 0x06000AEE RID: 2798
		public abstract void CreateEventSource(EventSourceCreationData sourceData);

		// Token: 0x06000AEF RID: 2799
		public abstract void Dispose(bool disposing);

		// Token: 0x06000AF0 RID: 2800
		public abstract void EndInit();

		// Token: 0x06000AF1 RID: 2801
		public abstract bool Exists(string logName, string machineName);

		// Token: 0x06000AF2 RID: 2802
		protected abstract int GetEntryCount();

		// Token: 0x06000AF3 RID: 2803
		protected abstract EventLogEntry GetEntry(int index);

		// Token: 0x06000AF4 RID: 2804
		public abstract string LogNameFromSourceName(string source, string machineName);

		// Token: 0x06000AF5 RID: 2805
		public abstract bool SourceExists(string source, string machineName);

		// Token: 0x06000AF6 RID: 2806
		public abstract void WriteEntry(string[] replacementStrings, EventLogEntryType type, uint instanceID, short category, byte[] rawData);

		// Token: 0x06000AF7 RID: 2807
		protected abstract string FormatMessage(string source, uint messageID, string[] replacementStrings);

		// Token: 0x06000AF8 RID: 2808
		protected abstract string[] GetLogNames(string machineName);

		// Token: 0x06000AF9 RID: 2809 RVA: 0x00035794 File Offset: 0x00033994
		protected void ValidateCustomerLogName(string logName, string machineName)
		{
			if (logName.Length >= 8)
			{
				string text = logName.Substring(0, 8);
				if (string.Compare(text, "AppEvent", true) == 0 || string.Compare(text, "SysEvent", true) == 0 || string.Compare(text, "SecEvent", true) == 0)
				{
					throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "The log name: '{0}' is invalid for customer log creation.", logName));
				}
				foreach (string text2 in this.GetLogNames(machineName))
				{
					if (text2.Length >= 8 && string.Compare(text2, 0, text, 0, 8, true) == 0)
					{
						throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Only the first eight characters of a custom log name are significant, and there is already another log on the system using the first eight characters of the name given. Name given: '{0}', name of existing log: '{1}'.", logName, text2));
					}
				}
			}
			if (!this.SourceExists(logName, machineName))
			{
				return;
			}
			if (machineName == ".")
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Log {0} has already been registered as a source on the local computer.", logName));
			}
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Log {0} has already been registered as a source on the computer {1}.", logName, machineName));
		}

		// Token: 0x0400080B RID: 2059
		private readonly EventLog _coreEventLog;
	}
}
