using System;
using System.Diagnostics;
using System.Reflection;

namespace Unity.Cloud
{
	// Token: 0x0200034C RID: 844
	public class SerializableStackFrame
	{
		// Token: 0x06002323 RID: 8995 RVA: 0x000020F2 File Offset: 0x000002F2
		public SerializableStackFrame()
		{
		}

		// Token: 0x06002324 RID: 8996 RVA: 0x000DE814 File Offset: 0x000DCA14
		public SerializableStackFrame(StackFrame stackFrame)
		{
			MethodBase method = stackFrame.GetMethod();
			Type declaringType = method.DeclaringType;
			this.DeclaringType = ((declaringType != null) ? declaringType.FullName : null);
			this.Method = method.ToString();
			this.MethodName = method.Name;
			this.FileName = stackFrame.GetFileName();
			this.FileLine = stackFrame.GetFileLineNumber();
			this.FileColumn = stackFrame.GetFileColumnNumber();
		}

		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x06002325 RID: 8997 RVA: 0x000DE889 File Offset: 0x000DCA89
		// (set) Token: 0x06002326 RID: 8998 RVA: 0x000DE891 File Offset: 0x000DCA91
		public string DeclaringType { get; set; }

		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x06002327 RID: 8999 RVA: 0x000DE89A File Offset: 0x000DCA9A
		// (set) Token: 0x06002328 RID: 9000 RVA: 0x000DE8A2 File Offset: 0x000DCAA2
		public int FileColumn { get; set; }

		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x06002329 RID: 9001 RVA: 0x000DE8AB File Offset: 0x000DCAAB
		// (set) Token: 0x0600232A RID: 9002 RVA: 0x000DE8B3 File Offset: 0x000DCAB3
		public int FileLine { get; set; }

		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x0600232B RID: 9003 RVA: 0x000DE8BC File Offset: 0x000DCABC
		// (set) Token: 0x0600232C RID: 9004 RVA: 0x000DE8C4 File Offset: 0x000DCAC4
		public string FileName { get; set; }

		// Token: 0x170008D9 RID: 2265
		// (get) Token: 0x0600232D RID: 9005 RVA: 0x000DE8CD File Offset: 0x000DCACD
		// (set) Token: 0x0600232E RID: 9006 RVA: 0x000DE8D5 File Offset: 0x000DCAD5
		public string Method { get; set; }

		// Token: 0x170008DA RID: 2266
		// (get) Token: 0x0600232F RID: 9007 RVA: 0x000DE8DE File Offset: 0x000DCADE
		// (set) Token: 0x06002330 RID: 9008 RVA: 0x000DE8E6 File Offset: 0x000DCAE6
		public string MethodName { get; set; }
	}
}
