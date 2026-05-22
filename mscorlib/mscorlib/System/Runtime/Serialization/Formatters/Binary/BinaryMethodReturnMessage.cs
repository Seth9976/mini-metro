using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000502 RID: 1282
	[Serializable]
	internal class BinaryMethodReturnMessage
	{
		// Token: 0x0600287F RID: 10367 RVA: 0x000A0DEC File Offset: 0x0009EFEC
		internal BinaryMethodReturnMessage(object returnValue, object[] args, Exception e, LogicalCallContext callContext, object[] properties)
		{
			this._returnValue = returnValue;
			if (args == null)
			{
				args = new object[0];
			}
			this._outargs = args;
			this._args = args;
			this._exception = e;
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

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06002880 RID: 10368 RVA: 0x000A0E47 File Offset: 0x0009F047
		public Exception Exception
		{
			get
			{
				return this._exception;
			}
		}

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x06002881 RID: 10369 RVA: 0x000A0E4F File Offset: 0x0009F04F
		public object ReturnValue
		{
			get
			{
				return this._returnValue;
			}
		}

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x06002882 RID: 10370 RVA: 0x000A0E57 File Offset: 0x0009F057
		public object[] Args
		{
			get
			{
				return this._args;
			}
		}

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x06002883 RID: 10371 RVA: 0x000A0E5F File Offset: 0x0009F05F
		public LogicalCallContext LogicalCallContext
		{
			get
			{
				return this._logicalCallContext;
			}
		}

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x06002884 RID: 10372 RVA: 0x000A0E67 File Offset: 0x0009F067
		public bool HasProperties
		{
			get
			{
				return this._properties != null;
			}
		}

		// Token: 0x06002885 RID: 10373 RVA: 0x000A0E74 File Offset: 0x0009F074
		internal void PopulateMessageProperties(IDictionary dict)
		{
			foreach (DictionaryEntry dictionaryEntry in this._properties)
			{
				dict[dictionaryEntry.Key] = dictionaryEntry.Value;
			}
		}

		// Token: 0x040014E3 RID: 5347
		private object[] _outargs;

		// Token: 0x040014E4 RID: 5348
		private Exception _exception;

		// Token: 0x040014E5 RID: 5349
		private object _returnValue;

		// Token: 0x040014E6 RID: 5350
		private object[] _args;

		// Token: 0x040014E7 RID: 5351
		private LogicalCallContext _logicalCallContext;

		// Token: 0x040014E8 RID: 5352
		private object[] _properties;
	}
}
