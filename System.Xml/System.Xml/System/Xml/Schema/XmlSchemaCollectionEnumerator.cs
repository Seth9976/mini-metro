using System;
using System.Collections;

namespace System.Xml.Schema
{
	/// <summary>Supports a simple iteration over a collection. This class cannot be inherited. </summary>
	// Token: 0x02000263 RID: 611
	public sealed class XmlSchemaCollectionEnumerator : IEnumerator
	{
		// Token: 0x06001CDC RID: 7388 RVA: 0x000A5024 File Offset: 0x000A3224
		internal XmlSchemaCollectionEnumerator(Hashtable collection)
		{
			this.enumerator = collection.GetEnumerator();
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.Schema.XmlSchemaCollectionEnumerator.System.Collections.IEnumerator.Reset" />.</summary>
		// Token: 0x06001CDD RID: 7389 RVA: 0x000A5038 File Offset: 0x000A3238
		void IEnumerator.Reset()
		{
			this.enumerator.Reset();
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.Schema.XmlSchemaCollectionEnumerator.MoveNext" />.</summary>
		/// <returns>Returns the next node.</returns>
		// Token: 0x06001CDE RID: 7390 RVA: 0x000A5045 File Offset: 0x000A3245
		bool IEnumerator.MoveNext()
		{
			return this.enumerator.MoveNext();
		}

		/// <summary>Advances the enumerator to the next schema in the collection.</summary>
		/// <returns>true if the move was successful; false if the enumerator has passed the end of the collection.</returns>
		// Token: 0x06001CDF RID: 7391 RVA: 0x000A5045 File Offset: 0x000A3245
		public bool MoveNext()
		{
			return this.enumerator.MoveNext();
		}

		/// <summary>For a description of this member, see <see cref="P:System.Xml.Schema.XmlSchemaCollectionEnumerator.Current" />.</summary>
		/// <returns>Returns the current node.</returns>
		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x06001CE0 RID: 7392 RVA: 0x000A5052 File Offset: 0x000A3252
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		/// <summary>Gets the current <see cref="T:System.Xml.Schema.XmlSchema" /> in the collection.</summary>
		/// <returns>The current XmlSchema in the collection.</returns>
		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x06001CE1 RID: 7393 RVA: 0x000A505C File Offset: 0x000A325C
		public XmlSchema Current
		{
			get
			{
				XmlSchemaCollectionNode xmlSchemaCollectionNode = (XmlSchemaCollectionNode)this.enumerator.Value;
				if (xmlSchemaCollectionNode != null)
				{
					return xmlSchemaCollectionNode.Schema;
				}
				return null;
			}
		}

		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x06001CE2 RID: 7394 RVA: 0x000A5085 File Offset: 0x000A3285
		internal XmlSchemaCollectionNode CurrentNode
		{
			get
			{
				return (XmlSchemaCollectionNode)this.enumerator.Value;
			}
		}

		// Token: 0x04000C9F RID: 3231
		private IDictionaryEnumerator enumerator;
	}
}
