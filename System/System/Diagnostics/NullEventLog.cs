using System;

namespace System.Diagnostics
{
	// Token: 0x020001D5 RID: 469
	internal class NullEventLog : EventLogImpl
	{
		// Token: 0x06000B27 RID: 2855 RVA: 0x00035C60 File Offset: 0x00033E60
		public NullEventLog(EventLog coreEventLog)
			: base(coreEventLog)
		{
		}

		// Token: 0x06000B28 RID: 2856 RVA: 0x0000306C File Offset: 0x0000126C
		public override void BeginInit()
		{
		}

		// Token: 0x06000B29 RID: 2857 RVA: 0x0000306C File Offset: 0x0000126C
		public override void Close()
		{
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x0000306C File Offset: 0x0000126C
		public override void CreateEventSource(EventSourceCreationData sourceData)
		{
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x0000306C File Offset: 0x0000126C
		public override void Dispose(bool disposing)
		{
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x0000306C File Offset: 0x0000126C
		public override void DisableNotification()
		{
		}

		// Token: 0x06000B2D RID: 2861 RVA: 0x0000306C File Offset: 0x0000126C
		public override void EnableNotification()
		{
		}

		// Token: 0x06000B2E RID: 2862 RVA: 0x0000306C File Offset: 0x0000126C
		public override void EndInit()
		{
		}

		// Token: 0x06000B2F RID: 2863 RVA: 0x00003C98 File Offset: 0x00001E98
		public override bool Exists(string logName, string machineName)
		{
			return true;
		}

		// Token: 0x06000B30 RID: 2864 RVA: 0x00035DAE File Offset: 0x00033FAE
		protected override string FormatMessage(string source, uint messageID, string[] replacementStrings)
		{
			return string.Join(", ", replacementStrings);
		}

		// Token: 0x06000B31 RID: 2865 RVA: 0x0000297A File Offset: 0x00000B7A
		protected override int GetEntryCount()
		{
			return 0;
		}

		// Token: 0x06000B32 RID: 2866 RVA: 0x00002882 File Offset: 0x00000A82
		protected override EventLogEntry GetEntry(int index)
		{
			return null;
		}

		// Token: 0x06000B33 RID: 2867 RVA: 0x0003657C File Offset: 0x0003477C
		protected override string[] GetLogNames(string machineName)
		{
			return new string[0];
		}

		// Token: 0x06000B34 RID: 2868 RVA: 0x00002882 File Offset: 0x00000A82
		public override string LogNameFromSourceName(string source, string machineName)
		{
			return null;
		}

		// Token: 0x06000B35 RID: 2869 RVA: 0x0000297A File Offset: 0x00000B7A
		public override bool SourceExists(string source, string machineName)
		{
			return false;
		}

		// Token: 0x06000B36 RID: 2870 RVA: 0x0000306C File Offset: 0x0000126C
		public override void WriteEntry(string[] replacementStrings, EventLogEntryType type, uint instanceID, short category, byte[] rawData)
		{
		}
	}
}
