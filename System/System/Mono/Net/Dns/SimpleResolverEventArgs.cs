using System;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Mono.Net.Dns
{
	// Token: 0x020000A3 RID: 163
	internal class SimpleResolverEventArgs : EventArgs
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600026B RID: 619 RVA: 0x00009B34 File Offset: 0x00007D34
		// (remove) Token: 0x0600026C RID: 620 RVA: 0x00009B6C File Offset: 0x00007D6C
		public event EventHandler<SimpleResolverEventArgs> Completed;

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600026E RID: 622 RVA: 0x00009BA9 File Offset: 0x00007DA9
		// (set) Token: 0x0600026F RID: 623 RVA: 0x00009BB1 File Offset: 0x00007DB1
		public ResolverError ResolverError { get; set; }

		// Token: 0x1700008A RID: 138
		// (set) Token: 0x06000270 RID: 624 RVA: 0x00009BBA File Offset: 0x00007DBA
		public string ErrorMessage
		{
			[CompilerGenerated]
			set
			{
				this.<ErrorMessage>k__BackingField = value;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000271 RID: 625 RVA: 0x00009BC3 File Offset: 0x00007DC3
		// (set) Token: 0x06000272 RID: 626 RVA: 0x00009BCB File Offset: 0x00007DCB
		public string HostName { get; set; }

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000273 RID: 627 RVA: 0x00009BD4 File Offset: 0x00007DD4
		// (set) Token: 0x06000274 RID: 628 RVA: 0x00009BDC File Offset: 0x00007DDC
		public IPHostEntry HostEntry { get; internal set; }

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000275 RID: 629 RVA: 0x00009BE5 File Offset: 0x00007DE5
		// (set) Token: 0x06000276 RID: 630 RVA: 0x00009BED File Offset: 0x00007DED
		public object UserToken { get; set; }

		// Token: 0x06000277 RID: 631 RVA: 0x00009BF6 File Offset: 0x00007DF6
		internal void Reset(ResolverAsyncOperation op)
		{
			this.ResolverError = ResolverError.NoError;
			this.ErrorMessage = null;
			this.HostEntry = null;
			this.LastOperation = op;
			this.QueryID = 0;
			this.Retries = 0;
			this.PTRAddress = null;
		}

		// Token: 0x06000278 RID: 632 RVA: 0x00009C2C File Offset: 0x00007E2C
		protected internal void OnCompleted(object sender)
		{
			EventHandler<SimpleResolverEventArgs> completed = this.Completed;
			if (completed != null)
			{
				completed(sender, this);
			}
		}

		// Token: 0x040002D3 RID: 723
		public ResolverAsyncOperation LastOperation;

		// Token: 0x040002D7 RID: 727
		internal ushort QueryID;

		// Token: 0x040002D8 RID: 728
		internal ushort Retries;

		// Token: 0x040002D9 RID: 729
		internal Timer Timer;

		// Token: 0x040002DA RID: 730
		internal IPAddress PTRAddress;
	}
}
