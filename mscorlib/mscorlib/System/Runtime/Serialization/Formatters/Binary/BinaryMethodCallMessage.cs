using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000501 RID: 1281
	[Serializable]
	internal sealed class BinaryMethodCallMessage
	{
		// Token: 0x06002876 RID: 10358 RVA: 0x000A0D00 File Offset: 0x0009EF00
		internal BinaryMethodCallMessage(string uri, string methodName, string typeName, Type[] instArgs, object[] args, object methodSignature, LogicalCallContext callContext, object[] properties)
		{
			this._methodName = methodName;
			this._typeName = typeName;
			if (args == null)
			{
				args = new object[0];
			}
			this._inargs = args;
			this._args = args;
			this._instArgs = instArgs;
			this._methodSignature = methodSignature;
			if (callContext == null)
			{
				this._logicalCallContext = new LogicalCallContext();
			}
			else
			{
				this._logicalCallContext = callContext;
			}
			this._properties = properties;
		}

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x06002877 RID: 10359 RVA: 0x000A0D6E File Offset: 0x0009EF6E
		public string MethodName
		{
			get
			{
				return this._methodName;
			}
		}

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x06002878 RID: 10360 RVA: 0x000A0D76 File Offset: 0x0009EF76
		public string TypeName
		{
			get
			{
				return this._typeName;
			}
		}

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x06002879 RID: 10361 RVA: 0x000A0D7E File Offset: 0x0009EF7E
		public Type[] InstantiationArgs
		{
			get
			{
				return this._instArgs;
			}
		}

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x0600287A RID: 10362 RVA: 0x000A0D86 File Offset: 0x0009EF86
		public object MethodSignature
		{
			get
			{
				return this._methodSignature;
			}
		}

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x0600287B RID: 10363 RVA: 0x000A0D8E File Offset: 0x0009EF8E
		public object[] Args
		{
			get
			{
				return this._args;
			}
		}

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x0600287C RID: 10364 RVA: 0x000A0D96 File Offset: 0x0009EF96
		public LogicalCallContext LogicalCallContext
		{
			get
			{
				return this._logicalCallContext;
			}
		}

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x0600287D RID: 10365 RVA: 0x000A0D9E File Offset: 0x0009EF9E
		public bool HasProperties
		{
			get
			{
				return this._properties != null;
			}
		}

		// Token: 0x0600287E RID: 10366 RVA: 0x000A0DAC File Offset: 0x0009EFAC
		internal void PopulateMessageProperties(IDictionary dict)
		{
			foreach (DictionaryEntry dictionaryEntry in this._properties)
			{
				dict[dictionaryEntry.Key] = dictionaryEntry.Value;
			}
		}

		// Token: 0x040014DB RID: 5339
		private object[] _inargs;

		// Token: 0x040014DC RID: 5340
		private string _methodName;

		// Token: 0x040014DD RID: 5341
		private string _typeName;

		// Token: 0x040014DE RID: 5342
		private object _methodSignature;

		// Token: 0x040014DF RID: 5343
		private Type[] _instArgs;

		// Token: 0x040014E0 RID: 5344
		private object[] _args;

		// Token: 0x040014E1 RID: 5345
		private LogicalCallContext _logicalCallContext;

		// Token: 0x040014E2 RID: 5346
		private object[] _properties;
	}
}
