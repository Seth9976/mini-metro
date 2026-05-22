using System;
using System.Collections;
using System.Reflection;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x0200048F RID: 1167
	[Serializable]
	internal class ErrorMessage : IMethodCallMessage, IMethodMessage, IMessage
	{
		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x060025D2 RID: 9682 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public int ArgCount
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x060025D3 RID: 9683 RVA: 0x0000823E File Offset: 0x0000643E
		public object[] Args
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x060025D4 RID: 9684 RVA: 0x0000823E File Offset: 0x0000643E
		public MethodBase MethodBase
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x060025D5 RID: 9685 RVA: 0x00097BEF File Offset: 0x00095DEF
		public string MethodName
		{
			get
			{
				return "unknown";
			}
		}

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x060025D6 RID: 9686 RVA: 0x0000823E File Offset: 0x0000643E
		public object MethodSignature
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x060025D7 RID: 9687 RVA: 0x0000823E File Offset: 0x0000643E
		public virtual IDictionary Properties
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x060025D8 RID: 9688 RVA: 0x00097BEF File Offset: 0x00095DEF
		public string TypeName
		{
			get
			{
				return "unknown";
			}
		}

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x060025D9 RID: 9689 RVA: 0x00097BF6 File Offset: 0x00095DF6
		public string Uri
		{
			get
			{
				return this._uri;
			}
		}

		// Token: 0x060025DA RID: 9690 RVA: 0x0000823E File Offset: 0x0000643E
		public object GetArg(int arg_num)
		{
			return null;
		}

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x060025DB RID: 9691 RVA: 0x0000823E File Offset: 0x0000643E
		public LogicalCallContext LogicalCallContext
		{
			get
			{
				return null;
			}
		}

		// Token: 0x040012E9 RID: 4841
		private string _uri = "Exception";
	}
}
