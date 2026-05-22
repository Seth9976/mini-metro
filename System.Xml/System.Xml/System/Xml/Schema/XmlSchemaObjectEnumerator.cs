using System;
using System.Collections;

namespace System.Xml.Schema
{
	/// <summary>Represents the enumerator for the <see cref="T:System.Xml.Schema.XmlSchemaObjectCollection" />.</summary>
	// Token: 0x02000291 RID: 657
	public class XmlSchemaObjectEnumerator : IEnumerator
	{
		// Token: 0x06001E33 RID: 7731 RVA: 0x000A6D6D File Offset: 0x000A4F6D
		internal XmlSchemaObjectEnumerator(IEnumerator enumerator)
		{
			this.enumerator = enumerator;
		}

		/// <summary>Moves to the next item in the collection.</summary>
		/// <returns>false at the end of the collection.</returns>
		// Token: 0x06001E34 RID: 7732 RVA: 0x000A6D7C File Offset: 0x000A4F7C
		public bool MoveNext()
		{
			return this.enumerator.MoveNext();
		}

		/// <summary>Gets the current <see cref="T:System.Xml.Schema.XmlSchemaObject" /> in the collection.</summary>
		/// <returns>The current <see cref="T:System.Xml.Schema.XmlSchemaObject" />.</returns>
		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x06001E35 RID: 7733 RVA: 0x000A6D89 File Offset: 0x000A4F89
		public XmlSchemaObject Current
		{
			get
			{
				return (XmlSchemaObject)this.enumerator.Current;
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.Schema.XmlSchemaObjectEnumerator.Reset" />.</summary>
		// Token: 0x06001E36 RID: 7734 RVA: 0x000A6D9B File Offset: 0x000A4F9B
		void IEnumerator.Reset()
		{
			this.enumerator.Reset();
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.Schema.XmlSchemaObjectEnumerator.MoveNext" />.</summary>
		/// <returns>The next <see cref="T:System.Xml.Schema.XmlSchemaObject" />.</returns>
		// Token: 0x06001E37 RID: 7735 RVA: 0x000A6D7C File Offset: 0x000A4F7C
		bool IEnumerator.MoveNext()
		{
			return this.enumerator.MoveNext();
		}

		/// <summary>For a description of this member, see <see cref="P:System.Xml.Schema.XmlSchemaObjectEnumerator.Current" />.</summary>
		/// <returns>The current <see cref="T:System.Xml.Schema.XmlSchemaObject" />.</returns>
		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x06001E38 RID: 7736 RVA: 0x000A6DA8 File Offset: 0x000A4FA8
		object IEnumerator.Current
		{
			get
			{
				return this.enumerator.Current;
			}
		}

		// Token: 0x04000D2E RID: 3374
		private IEnumerator enumerator;
	}
}
