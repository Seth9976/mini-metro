using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Schema;

namespace System.Xml.Serialization
{
	/// <summary>Enables iteration over a collection of <see cref="T:System.Xml.Schema.XmlSchema" /> objects. </summary>
	// Token: 0x0200016C RID: 364
	public class XmlSchemaEnumerator : IEnumerator<XmlSchema>, IDisposable, IEnumerator
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlSchemaEnumerator" /> class. </summary>
		/// <param name="list">The <see cref="T:System.Xml.Serialization.XmlSchemas" /> object you want to iterate over.</param>
		// Token: 0x060012BA RID: 4794 RVA: 0x0005A963 File Offset: 0x00058B63
		public XmlSchemaEnumerator(XmlSchemas list)
		{
			this.list = list;
			this.idx = -1;
			this.end = list.Count - 1;
		}

		/// <summary>Releases all resources used by the <see cref="T:System.Xml.Serialization.XmlSchemaEnumerator" />.</summary>
		// Token: 0x060012BB RID: 4795 RVA: 0x00003060 File Offset: 0x00001260
		public void Dispose()
		{
		}

		/// <summary>Advances the enumerator to the next item in the collection.</summary>
		/// <returns>true if the move is successful; otherwise, false.</returns>
		// Token: 0x060012BC RID: 4796 RVA: 0x0005A987 File Offset: 0x00058B87
		public bool MoveNext()
		{
			if (this.idx >= this.end)
			{
				return false;
			}
			this.idx++;
			return true;
		}

		/// <summary>Gets the current element in the collection.</summary>
		/// <returns>The current <see cref="T:System.Xml.Schema.XmlSchema" /> object in the collection.</returns>
		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x060012BD RID: 4797 RVA: 0x0005A9A8 File Offset: 0x00058BA8
		public XmlSchema Current
		{
			get
			{
				return this.list[this.idx];
			}
		}

		/// <summary>Gets the current element in the collection of <see cref="T:System.Xml.Schema.XmlSchema" /> objects.</summary>
		/// <returns>The current element in the collection of <see cref="T:System.Xml.Schema.XmlSchema" /> objects.</returns>
		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x060012BE RID: 4798 RVA: 0x0005A9A8 File Offset: 0x00058BA8
		object IEnumerator.Current
		{
			get
			{
				return this.list[this.idx];
			}
		}

		/// <summary>Sets the enumerator to its initial position, which is before the first element in the collection of <see cref="T:System.Xml.Schema.XmlSchema" /> objects.</summary>
		// Token: 0x060012BF RID: 4799 RVA: 0x0005A9BB File Offset: 0x00058BBB
		void IEnumerator.Reset()
		{
			this.idx = -1;
		}

		// Token: 0x0400075E RID: 1886
		private XmlSchemas list;

		// Token: 0x0400075F RID: 1887
		private int idx;

		// Token: 0x04000760 RID: 1888
		private int end;
	}
}
