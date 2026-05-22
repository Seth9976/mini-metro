using System;
using System.Collections;
using System.Reflection;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x0200049F RID: 1183
	[Serializable]
	[StructLayout(0)]
	internal class MonoMethodMessage : IMethodCallMessage, IMethodMessage, IMessage, IMethodReturnMessage, IInternalMessage
	{
		// Token: 0x0600264D RID: 9805 RVA: 0x00099404 File Offset: 0x00097604
		internal void InitMessage(RuntimeMethodInfo method, object[] out_args)
		{
			this.method = method;
			ParameterInfo[] parametersInternal = method.GetParametersInternal();
			int num = parametersInternal.Length;
			this.args = new object[num];
			this.arg_types = new byte[num];
			this.asyncResult = null;
			this.call_type = CallType.Sync;
			this.names = new string[num];
			for (int i = 0; i < num; i++)
			{
				this.names[i] = parametersInternal[i].Name;
			}
			bool flag = out_args != null;
			int num2 = 0;
			for (int j = 0; j < num; j++)
			{
				bool isOut = parametersInternal[j].IsOut;
				byte b;
				if (parametersInternal[j].ParameterType.IsByRef)
				{
					if (flag)
					{
						this.args[j] = out_args[num2++];
					}
					b = 2;
					if (!isOut)
					{
						b |= 1;
					}
				}
				else
				{
					b = 1;
					if (isOut)
					{
						b |= 4;
					}
				}
				this.arg_types[j] = b;
			}
		}

		// Token: 0x0600264E RID: 9806 RVA: 0x000994E5 File Offset: 0x000976E5
		public MonoMethodMessage(MethodBase method, object[] out_args)
		{
			if (method != null)
			{
				this.InitMessage((RuntimeMethodInfo)method, out_args);
				return;
			}
			this.args = null;
		}

		// Token: 0x0600264F RID: 9807 RVA: 0x0009950C File Offset: 0x0009770C
		internal MonoMethodMessage(MethodInfo minfo, object[] in_args, object[] out_args)
		{
			this.InitMessage((RuntimeMethodInfo)minfo, out_args);
			int num = in_args.Length;
			for (int i = 0; i < num; i++)
			{
				this.args[i] = in_args[i];
			}
		}

		// Token: 0x06002650 RID: 9808 RVA: 0x00099547 File Offset: 0x00097747
		private static MethodInfo GetMethodInfo(Type type, string methodName)
		{
			MethodInfo methodInfo = type.GetMethod(methodName);
			if (methodInfo == null)
			{
				throw new ArgumentException(string.Format("Could not find '{0}' in {1}", methodName, type), "methodName");
			}
			return methodInfo;
		}

		// Token: 0x06002651 RID: 9809 RVA: 0x00099570 File Offset: 0x00097770
		public MonoMethodMessage(Type type, string methodName, object[] in_args)
			: this(MonoMethodMessage.GetMethodInfo(type, methodName), in_args, null)
		{
		}

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x06002652 RID: 9810 RVA: 0x00099581 File Offset: 0x00097781
		public IDictionary Properties
		{
			get
			{
				if (this.properties == null)
				{
					this.properties = new MCMDictionary(this);
				}
				return this.properties;
			}
		}

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x06002653 RID: 9811 RVA: 0x0009959D File Offset: 0x0009779D
		public int ArgCount
		{
			get
			{
				if (this.CallType == CallType.EndInvoke)
				{
					return -1;
				}
				if (this.args == null)
				{
					return 0;
				}
				return this.args.Length;
			}
		}

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x06002654 RID: 9812 RVA: 0x000995BC File Offset: 0x000977BC
		public object[] Args
		{
			get
			{
				return this.args;
			}
		}

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x06002655 RID: 9813 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public bool HasVarArgs
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x06002656 RID: 9814 RVA: 0x000995C4 File Offset: 0x000977C4
		// (set) Token: 0x06002657 RID: 9815 RVA: 0x000995CC File Offset: 0x000977CC
		public LogicalCallContext LogicalCallContext
		{
			get
			{
				return this.ctx;
			}
			set
			{
				this.ctx = value;
			}
		}

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x06002658 RID: 9816 RVA: 0x000995D5 File Offset: 0x000977D5
		public MethodBase MethodBase
		{
			get
			{
				return this.method;
			}
		}

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x06002659 RID: 9817 RVA: 0x000995DD File Offset: 0x000977DD
		public string MethodName
		{
			get
			{
				if (null == this.method)
				{
					return string.Empty;
				}
				return this.method.Name;
			}
		}

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x0600265A RID: 9818 RVA: 0x00099600 File Offset: 0x00097800
		public object MethodSignature
		{
			get
			{
				if (this.methodSignature == null)
				{
					ParameterInfo[] parameters = this.method.GetParameters();
					this.methodSignature = new Type[parameters.Length];
					for (int i = 0; i < parameters.Length; i++)
					{
						this.methodSignature[i] = parameters[i].ParameterType;
					}
				}
				return this.methodSignature;
			}
		}

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x0600265B RID: 9819 RVA: 0x00099653 File Offset: 0x00097853
		public string TypeName
		{
			get
			{
				if (null == this.method)
				{
					return string.Empty;
				}
				return this.method.DeclaringType.AssemblyQualifiedName;
			}
		}

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x0600265C RID: 9820 RVA: 0x00099679 File Offset: 0x00097879
		// (set) Token: 0x0600265D RID: 9821 RVA: 0x00099681 File Offset: 0x00097881
		public string Uri
		{
			get
			{
				return this.uri;
			}
			set
			{
				this.uri = value;
			}
		}

		// Token: 0x0600265E RID: 9822 RVA: 0x0009968A File Offset: 0x0009788A
		public object GetArg(int arg_num)
		{
			if (this.args == null)
			{
				return null;
			}
			return this.args[arg_num];
		}

		// Token: 0x0600265F RID: 9823 RVA: 0x0009969E File Offset: 0x0009789E
		public string GetArgName(int arg_num)
		{
			if (this.args == null)
			{
				return string.Empty;
			}
			return this.names[arg_num];
		}

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x06002660 RID: 9824 RVA: 0x000996B8 File Offset: 0x000978B8
		public int InArgCount
		{
			get
			{
				if (this.CallType == CallType.EndInvoke)
				{
					return -1;
				}
				if (this.args == null)
				{
					return 0;
				}
				int num = 0;
				byte[] array = this.arg_types;
				for (int i = 0; i < array.Length; i++)
				{
					if ((array[i] & 1) != 0)
					{
						num++;
					}
				}
				return num;
			}
		}

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x06002661 RID: 9825 RVA: 0x00099700 File Offset: 0x00097900
		public object[] InArgs
		{
			get
			{
				object[] array = new object[this.InArgCount];
				int num2;
				int num = (num2 = 0);
				byte[] array2 = this.arg_types;
				for (int i = 0; i < array2.Length; i++)
				{
					if ((array2[i] & 1) != 0)
					{
						array[num++] = this.args[num2];
					}
					num2++;
				}
				return array;
			}
		}

		// Token: 0x06002662 RID: 9826 RVA: 0x00099754 File Offset: 0x00097954
		public object GetInArg(int arg_num)
		{
			int num = 0;
			int num2 = 0;
			byte[] array = this.arg_types;
			for (int i = 0; i < array.Length; i++)
			{
				if ((array[i] & 1) != 0 && num2++ == arg_num)
				{
					return this.args[num];
				}
				num++;
			}
			return null;
		}

		// Token: 0x06002663 RID: 9827 RVA: 0x00099798 File Offset: 0x00097998
		public string GetInArgName(int arg_num)
		{
			int num = 0;
			int num2 = 0;
			byte[] array = this.arg_types;
			for (int i = 0; i < array.Length; i++)
			{
				if ((array[i] & 1) != 0 && num2++ == arg_num)
				{
					return this.names[num];
				}
				num++;
			}
			return null;
		}

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x06002664 RID: 9828 RVA: 0x000997DB File Offset: 0x000979DB
		public Exception Exception
		{
			get
			{
				return this.exc;
			}
		}

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x06002665 RID: 9829 RVA: 0x000997E4 File Offset: 0x000979E4
		public int OutArgCount
		{
			get
			{
				if (this.args == null)
				{
					return 0;
				}
				int num = 0;
				byte[] array = this.arg_types;
				for (int i = 0; i < array.Length; i++)
				{
					if ((array[i] & 2) != 0)
					{
						num++;
					}
				}
				return num;
			}
		}

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x06002666 RID: 9830 RVA: 0x00099820 File Offset: 0x00097A20
		public object[] OutArgs
		{
			get
			{
				if (this.args == null)
				{
					return null;
				}
				object[] array = new object[this.OutArgCount];
				int num2;
				int num = (num2 = 0);
				byte[] array2 = this.arg_types;
				for (int i = 0; i < array2.Length; i++)
				{
					if ((array2[i] & 2) != 0)
					{
						array[num++] = this.args[num2];
					}
					num2++;
				}
				return array;
			}
		}

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x06002667 RID: 9831 RVA: 0x0009987C File Offset: 0x00097A7C
		public object ReturnValue
		{
			get
			{
				return this.rval;
			}
		}

		// Token: 0x06002668 RID: 9832 RVA: 0x00099884 File Offset: 0x00097A84
		public object GetOutArg(int arg_num)
		{
			int num = 0;
			int num2 = 0;
			byte[] array = this.arg_types;
			for (int i = 0; i < array.Length; i++)
			{
				if ((array[i] & 2) != 0 && num2++ == arg_num)
				{
					return this.args[num];
				}
				num++;
			}
			return null;
		}

		// Token: 0x06002669 RID: 9833 RVA: 0x000998C8 File Offset: 0x00097AC8
		public string GetOutArgName(int arg_num)
		{
			int num = 0;
			int num2 = 0;
			byte[] array = this.arg_types;
			for (int i = 0; i < array.Length; i++)
			{
				if ((array[i] & 2) != 0 && num2++ == arg_num)
				{
					return this.names[num];
				}
				num++;
			}
			return null;
		}

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x0600266A RID: 9834 RVA: 0x0009990B File Offset: 0x00097B0B
		// (set) Token: 0x0600266B RID: 9835 RVA: 0x00099913 File Offset: 0x00097B13
		Identity IInternalMessage.TargetIdentity
		{
			get
			{
				return this.identity;
			}
			set
			{
				this.identity = value;
			}
		}

		// Token: 0x0600266C RID: 9836 RVA: 0x0009991C File Offset: 0x00097B1C
		bool IInternalMessage.HasProperties()
		{
			return this.properties != null;
		}

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x0600266D RID: 9837 RVA: 0x00099927 File Offset: 0x00097B27
		public bool IsAsync
		{
			get
			{
				return this.asyncResult != null;
			}
		}

		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x0600266E RID: 9838 RVA: 0x00099932 File Offset: 0x00097B32
		public AsyncResult AsyncResult
		{
			get
			{
				return this.asyncResult;
			}
		}

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x0600266F RID: 9839 RVA: 0x0009993A File Offset: 0x00097B3A
		internal CallType CallType
		{
			get
			{
				if (this.call_type == CallType.Sync && RemotingServices.IsOneWay(this.method))
				{
					this.call_type = CallType.OneWay;
				}
				return this.call_type;
			}
		}

		// Token: 0x06002670 RID: 9840 RVA: 0x00099960 File Offset: 0x00097B60
		public bool NeedsOutProcessing(out int outCount)
		{
			bool flag = false;
			outCount = 0;
			foreach (byte b in this.arg_types)
			{
				if ((b & 2) != 0)
				{
					outCount++;
				}
				else if ((b & 4) != 0)
				{
					flag = true;
				}
			}
			return outCount > 0 || flag;
		}

		// Token: 0x04001312 RID: 4882
		private RuntimeMethodInfo method;

		// Token: 0x04001313 RID: 4883
		private object[] args;

		// Token: 0x04001314 RID: 4884
		private string[] names;

		// Token: 0x04001315 RID: 4885
		private byte[] arg_types;

		// Token: 0x04001316 RID: 4886
		public LogicalCallContext ctx;

		// Token: 0x04001317 RID: 4887
		public object rval;

		// Token: 0x04001318 RID: 4888
		public Exception exc;

		// Token: 0x04001319 RID: 4889
		private AsyncResult asyncResult;

		// Token: 0x0400131A RID: 4890
		private CallType call_type;

		// Token: 0x0400131B RID: 4891
		private string uri;

		// Token: 0x0400131C RID: 4892
		private MCMDictionary properties;

		// Token: 0x0400131D RID: 4893
		private Identity identity;

		// Token: 0x0400131E RID: 4894
		private Type[] methodSignature;
	}
}
