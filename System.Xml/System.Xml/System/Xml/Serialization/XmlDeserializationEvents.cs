using System;

namespace System.Xml.Serialization
{
	/// <summary>Contains fields that can be used to pass event delegates to a thread-safe <see cref="Overload:System.Xml.Serialization.XmlSerializer.Deserialize" /> method of the <see cref="T:System.Xml.Serialization.XmlSerializer" />.</summary>
	// Token: 0x02000185 RID: 389
	public struct XmlDeserializationEvents
	{
		/// <summary>Gets or sets an object that represents the method that handles the <see cref="E:System.Xml.Serialization.XmlSerializer.UnknownNode" /> event.</summary>
		/// <returns>An <see cref="T:System.Xml.Serialization.XmlNodeEventHandler" /> that points to the event handler.</returns>
		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x0600154F RID: 5455 RVA: 0x0007EB79 File Offset: 0x0007CD79
		// (set) Token: 0x06001550 RID: 5456 RVA: 0x0007EB81 File Offset: 0x0007CD81
		public XmlNodeEventHandler OnUnknownNode
		{
			get
			{
				return this.onUnknownNode;
			}
			set
			{
				this.onUnknownNode = value;
			}
		}

		/// <summary>Gets or sets an object that represents the method that handles the <see cref="E:System.Xml.Serialization.XmlSerializer.UnknownAttribute" /> event.</summary>
		/// <returns>An <see cref="T:System.Xml.Serialization.XmlAttributeEventHandler" /> that points to the event handler.</returns>
		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x06001551 RID: 5457 RVA: 0x0007EB8A File Offset: 0x0007CD8A
		// (set) Token: 0x06001552 RID: 5458 RVA: 0x0007EB92 File Offset: 0x0007CD92
		public XmlAttributeEventHandler OnUnknownAttribute
		{
			get
			{
				return this.onUnknownAttribute;
			}
			set
			{
				this.onUnknownAttribute = value;
			}
		}

		/// <summary>Gets or sets an object that represents the method that handles the <see cref="E:System.Xml.Serialization.XmlSerializer.UnknownElement" /> event.</summary>
		/// <returns>An <see cref="T:System.Xml.Serialization.XmlElementEventHandler" /> that points to the event handler.</returns>
		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x06001553 RID: 5459 RVA: 0x0007EB9B File Offset: 0x0007CD9B
		// (set) Token: 0x06001554 RID: 5460 RVA: 0x0007EBA3 File Offset: 0x0007CDA3
		public XmlElementEventHandler OnUnknownElement
		{
			get
			{
				return this.onUnknownElement;
			}
			set
			{
				this.onUnknownElement = value;
			}
		}

		/// <summary>Gets or sets an object that represents the method that handles the <see cref="E:System.Xml.Serialization.XmlSerializer.UnreferencedObject" /> event.</summary>
		/// <returns>An <see cref="T:System.Xml.Serialization.UnreferencedObjectEventHandler" /> that points to the event handler.</returns>
		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x06001555 RID: 5461 RVA: 0x0007EBAC File Offset: 0x0007CDAC
		// (set) Token: 0x06001556 RID: 5462 RVA: 0x0007EBB4 File Offset: 0x0007CDB4
		public UnreferencedObjectEventHandler OnUnreferencedObject
		{
			get
			{
				return this.onUnreferencedObject;
			}
			set
			{
				this.onUnreferencedObject = value;
			}
		}

		// Token: 0x0400082B RID: 2091
		private XmlNodeEventHandler onUnknownNode;

		// Token: 0x0400082C RID: 2092
		private XmlAttributeEventHandler onUnknownAttribute;

		// Token: 0x0400082D RID: 2093
		private XmlElementEventHandler onUnknownElement;

		// Token: 0x0400082E RID: 2094
		private UnreferencedObjectEventHandler onUnreferencedObject;

		// Token: 0x0400082F RID: 2095
		internal object sender;
	}
}
