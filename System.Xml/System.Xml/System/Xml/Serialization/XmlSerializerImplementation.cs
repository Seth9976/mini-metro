using System;
using System.Collections;

namespace System.Xml.Serialization
{
	/// <summary>Defines the reader, writer, and methods for pre-generated, typed serializers.</summary>
	// Token: 0x02000186 RID: 390
	public abstract class XmlSerializerImplementation
	{
		/// <summary>Gets the XML reader object that is used by the serializer.</summary>
		/// <returns>An <see cref="T:System.Xml.Serialization.XmlSerializationReader" /> that is used to read an XML document or data stream.</returns>
		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06001557 RID: 5463 RVA: 0x0000A0D3 File Offset: 0x000082D3
		public virtual XmlSerializationReader Reader
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		/// <summary>Gets the XML writer object for the serializer.</summary>
		/// <returns>An <see cref="T:System.Xml.Serialization.XmlSerializationWriter" /> that is used to write to an XML data stream or document.</returns>
		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x06001558 RID: 5464 RVA: 0x0000A0D3 File Offset: 0x000082D3
		public virtual XmlSerializationWriter Writer
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		/// <summary>Gets the collection of methods that is used to read a data stream.</summary>
		/// <returns>A <see cref="T:System.Collections.Hashtable" /> that contains the methods.</returns>
		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06001559 RID: 5465 RVA: 0x0000A0D3 File Offset: 0x000082D3
		public virtual Hashtable ReadMethods
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		/// <summary>Get the collection of methods that is used to write to a data stream.</summary>
		/// <returns>A <see cref="T:System.Collections.Hashtable" /> that contains the methods.</returns>
		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x0600155A RID: 5466 RVA: 0x0000A0D3 File Offset: 0x000082D3
		public virtual Hashtable WriteMethods
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		/// <summary>Gets the collection of typed serializers that is found in the assembly.</summary>
		/// <returns>A <see cref="T:System.Collections.Hashtable" /> that contains the typed serializers.</returns>
		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x0600155B RID: 5467 RVA: 0x0000A0D3 File Offset: 0x000082D3
		public virtual Hashtable TypedSerializers
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		/// <summary>Gets a value that determines whether a type can be serialized.</summary>
		/// <returns>true if the type can be serialized; otherwise, false.</returns>
		/// <param name="type">The <see cref="T:System.Type" /> to be serialized.</param>
		// Token: 0x0600155C RID: 5468 RVA: 0x0000A0D3 File Offset: 0x000082D3
		public virtual bool CanSerialize(Type type)
		{
			throw new NotSupportedException();
		}

		/// <summary>Returns a serializer for the specified type.</summary>
		/// <returns>An instance of a type derived from the <see cref="T:System.Xml.Serialization.XmlSerializer" /> class. </returns>
		/// <param name="type">The <see cref="T:System.Type" /> to be serialized.</param>
		// Token: 0x0600155D RID: 5469 RVA: 0x0000A0D3 File Offset: 0x000082D3
		public virtual XmlSerializer GetSerializer(Type type)
		{
			throw new NotSupportedException();
		}
	}
}
