using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Contexts
{
	// Token: 0x02000447 RID: 1095
	internal class DynamicPropertyCollection
	{
		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x060024AF RID: 9391 RVA: 0x000944EC File Offset: 0x000926EC
		public bool HasProperties
		{
			get
			{
				return this._properties.Count > 0;
			}
		}

		// Token: 0x060024B0 RID: 9392 RVA: 0x000944FC File Offset: 0x000926FC
		public bool RegisterDynamicProperty(IDynamicProperty prop)
		{
			bool flag2;
			lock (this)
			{
				if (this.FindProperty(prop.Name) != -1)
				{
					throw new InvalidOperationException("Another property by this name already exists");
				}
				ArrayList arrayList = new ArrayList(this._properties);
				DynamicPropertyCollection.DynamicPropertyReg dynamicPropertyReg = new DynamicPropertyCollection.DynamicPropertyReg();
				dynamicPropertyReg.Property = prop;
				IContributeDynamicSink contributeDynamicSink = prop as IContributeDynamicSink;
				if (contributeDynamicSink != null)
				{
					dynamicPropertyReg.Sink = contributeDynamicSink.GetDynamicSink();
				}
				arrayList.Add(dynamicPropertyReg);
				this._properties = arrayList;
				flag2 = true;
			}
			return flag2;
		}

		// Token: 0x060024B1 RID: 9393 RVA: 0x00094594 File Offset: 0x00092794
		public bool UnregisterDynamicProperty(string name)
		{
			bool flag2;
			lock (this)
			{
				int num = this.FindProperty(name);
				if (num == -1)
				{
					throw new RemotingException("A property with the name " + name + " was not found");
				}
				this._properties.RemoveAt(num);
				flag2 = true;
			}
			return flag2;
		}

		// Token: 0x060024B2 RID: 9394 RVA: 0x000945FC File Offset: 0x000927FC
		public void NotifyMessage(bool start, IMessage msg, bool client_site, bool async)
		{
			ArrayList properties = this._properties;
			if (start)
			{
				using (IEnumerator enumerator = properties.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						DynamicPropertyCollection.DynamicPropertyReg dynamicPropertyReg = (DynamicPropertyCollection.DynamicPropertyReg)obj;
						if (dynamicPropertyReg.Sink != null)
						{
							dynamicPropertyReg.Sink.ProcessMessageStart(msg, client_site, async);
						}
					}
					return;
				}
			}
			foreach (object obj2 in properties)
			{
				DynamicPropertyCollection.DynamicPropertyReg dynamicPropertyReg2 = (DynamicPropertyCollection.DynamicPropertyReg)obj2;
				if (dynamicPropertyReg2.Sink != null)
				{
					dynamicPropertyReg2.Sink.ProcessMessageFinish(msg, client_site, async);
				}
			}
		}

		// Token: 0x060024B3 RID: 9395 RVA: 0x000946C0 File Offset: 0x000928C0
		private int FindProperty(string name)
		{
			for (int i = 0; i < this._properties.Count; i++)
			{
				if (((DynamicPropertyCollection.DynamicPropertyReg)this._properties[i]).Property.Name == name)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x04001268 RID: 4712
		private ArrayList _properties = new ArrayList();

		// Token: 0x02000448 RID: 1096
		private class DynamicPropertyReg
		{
			// Token: 0x04001269 RID: 4713
			public IDynamicProperty Property;

			// Token: 0x0400126A RID: 4714
			public IDynamicMessageSink Sink;
		}
	}
}
