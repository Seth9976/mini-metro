using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Unity.Cloud
{
	// Token: 0x0200034B RID: 843
	public class SerializableException
	{
		// Token: 0x06002313 RID: 8979 RVA: 0x000020F2 File Offset: 0x000002F2
		public SerializableException()
		{
		}

		// Token: 0x06002314 RID: 8980 RVA: 0x000DE64C File Offset: 0x000DC84C
		public SerializableException(Exception exception)
		{
			this.Message = exception.Message;
			this.FullText = exception.ToString();
			Type type = exception.GetType();
			this.Type = type.FullName;
			this.StackTrace = new List<SerializableStackFrame>();
			foreach (StackFrame stackFrame in new StackTrace(exception, true).GetFrames())
			{
				this.StackTrace.Add(new SerializableStackFrame(stackFrame));
			}
			if (this.StackTrace.Count > 0)
			{
				SerializableStackFrame serializableStackFrame = this.StackTrace[0];
				this.ProblemIdentifier = string.Format("{0} at {1}.{2}", this.Type, serializableStackFrame.DeclaringType, serializableStackFrame.MethodName);
			}
			else
			{
				this.ProblemIdentifier = this.Type;
			}
			if (this.StackTrace.Count > 1)
			{
				SerializableStackFrame serializableStackFrame2 = this.StackTrace[0];
				SerializableStackFrame serializableStackFrame3 = this.StackTrace[1];
				this.DetailedProblemIdentifier = string.Format("{0} at {1}.{2} from {3}.{4}", new object[] { this.Type, serializableStackFrame2.DeclaringType, serializableStackFrame2.MethodName, serializableStackFrame3.DeclaringType, serializableStackFrame3.MethodName });
			}
			if (exception.InnerException != null)
			{
				this.InnerException = new SerializableException(exception.InnerException);
			}
		}

		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x06002315 RID: 8981 RVA: 0x000DE79D File Offset: 0x000DC99D
		// (set) Token: 0x06002316 RID: 8982 RVA: 0x000DE7A5 File Offset: 0x000DC9A5
		public string DetailedProblemIdentifier { get; set; }

		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x06002317 RID: 8983 RVA: 0x000DE7AE File Offset: 0x000DC9AE
		// (set) Token: 0x06002318 RID: 8984 RVA: 0x000DE7B6 File Offset: 0x000DC9B6
		public string FullText { get; set; }

		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x06002319 RID: 8985 RVA: 0x000DE7BF File Offset: 0x000DC9BF
		// (set) Token: 0x0600231A RID: 8986 RVA: 0x000DE7C7 File Offset: 0x000DC9C7
		public SerializableException InnerException { get; set; }

		// Token: 0x170008D1 RID: 2257
		// (get) Token: 0x0600231B RID: 8987 RVA: 0x000DE7D0 File Offset: 0x000DC9D0
		// (set) Token: 0x0600231C RID: 8988 RVA: 0x000DE7D8 File Offset: 0x000DC9D8
		public string Message { get; set; }

		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x0600231D RID: 8989 RVA: 0x000DE7E1 File Offset: 0x000DC9E1
		// (set) Token: 0x0600231E RID: 8990 RVA: 0x000DE7E9 File Offset: 0x000DC9E9
		public string ProblemIdentifier { get; set; }

		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x0600231F RID: 8991 RVA: 0x000DE7F2 File Offset: 0x000DC9F2
		// (set) Token: 0x06002320 RID: 8992 RVA: 0x000DE7FA File Offset: 0x000DC9FA
		public List<SerializableStackFrame> StackTrace { get; set; }

		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x06002321 RID: 8993 RVA: 0x000DE803 File Offset: 0x000DCA03
		// (set) Token: 0x06002322 RID: 8994 RVA: 0x000DE80B File Offset: 0x000DCA0B
		public string Type { get; set; }
	}
}
