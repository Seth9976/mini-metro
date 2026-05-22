using System;
using System.Collections;
using System.IO;
using System.Runtime.Remoting.Channels;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x02000487 RID: 1159
	internal class CADMethodCallMessage : CADMessageBase
	{
		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x060025A1 RID: 9633 RVA: 0x0009742F File Offset: 0x0009562F
		internal string Uri
		{
			get
			{
				return this._uri;
			}
		}

		// Token: 0x060025A2 RID: 9634 RVA: 0x00097438 File Offset: 0x00095638
		internal static CADMethodCallMessage Create(IMessage callMsg)
		{
			IMethodCallMessage methodCallMessage = callMsg as IMethodCallMessage;
			if (methodCallMessage == null)
			{
				return null;
			}
			return new CADMethodCallMessage(methodCallMessage);
		}

		// Token: 0x060025A3 RID: 9635 RVA: 0x00097458 File Offset: 0x00095658
		internal CADMethodCallMessage(IMethodCallMessage callMsg)
			: base(callMsg)
		{
			this._uri = callMsg.Uri;
			ArrayList arrayList = null;
			this._propertyCount = CADMessageBase.MarshalProperties(callMsg.Properties, ref arrayList);
			this._args = base.MarshalArguments(callMsg.Args, ref arrayList);
			base.SaveLogicalCallContext(callMsg, ref arrayList);
			if (arrayList != null)
			{
				MemoryStream memoryStream = CADSerializer.SerializeObject(arrayList.ToArray());
				this._serializedArgs = memoryStream.GetBuffer();
			}
		}

		// Token: 0x060025A4 RID: 9636 RVA: 0x000974C8 File Offset: 0x000956C8
		internal ArrayList GetArguments()
		{
			ArrayList arrayList = null;
			if (this._serializedArgs != null)
			{
				byte[] array = new byte[this._serializedArgs.Length];
				Array.Copy(this._serializedArgs, array, this._serializedArgs.Length);
				arrayList = new ArrayList((object[])CADSerializer.DeserializeObject(new MemoryStream(array)));
				this._serializedArgs = null;
			}
			return arrayList;
		}

		// Token: 0x060025A5 RID: 9637 RVA: 0x0009751F File Offset: 0x0009571F
		internal object[] GetArgs(ArrayList args)
		{
			return base.UnmarshalArguments(this._args, args);
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x060025A6 RID: 9638 RVA: 0x0009752E File Offset: 0x0009572E
		internal int PropertiesCount
		{
			get
			{
				return this._propertyCount;
			}
		}

		// Token: 0x040012D9 RID: 4825
		private string _uri;
	}
}
