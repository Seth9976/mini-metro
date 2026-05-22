using System;
using System.Collections;
using System.Runtime.CompilerServices;

namespace System.Xml
{
	/// <summary>Represents an ordered collection of nodes.</summary>
	// Token: 0x020000A2 RID: 162
	public abstract class XmlNodeList : IEnumerable, IDisposable
	{
		/// <summary>Retrieves a node at the given index.</summary>
		/// <returns>The <see cref="T:System.Xml.XmlNode" /> with the specified index in the collection. If <paramref name="index" /> is greater than or equal to the number of nodes in the list, this returns null.</returns>
		/// <param name="index">The zero-based index into the list of nodes.</param>
		// Token: 0x060009A7 RID: 2471
		public abstract XmlNode Item(int index);

		/// <summary>Gets the number of nodes in the XmlNodeList.</summary>
		/// <returns>The number of nodes in the XmlNodeList.</returns>
		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x060009A8 RID: 2472
		public abstract int Count { get; }

		/// <summary>Gets an enumerator that iterates through the collection of nodes.</summary>
		/// <returns>An enumerator used to iterate through the collection of nodes.</returns>
		// Token: 0x060009A9 RID: 2473
		public abstract IEnumerator GetEnumerator();

		/// <summary>Gets a node at the given index.</summary>
		/// <returns>The <see cref="T:System.Xml.XmlNode" /> with the specified index in the collection. If index is greater than or equal to the number of nodes in the list, this returns null.</returns>
		/// <param name="i">The zero-based index into the list of nodes.</param>
		// Token: 0x170002AA RID: 682
		[IndexerName("ItemOf")]
		public virtual XmlNode this[int i]
		{
			get
			{
				return this.Item(i);
			}
		}

		/// <summary>Releases all resources used by the <see cref="T:System.Xml.XmlNodeList" /> class.</summary>
		// Token: 0x060009AB RID: 2475 RVA: 0x0002B5E4 File Offset: 0x000297E4
		void IDisposable.Dispose()
		{
			this.PrivateDisposeNodeList();
		}

		/// <summary>Disposes resources in the node list privately.</summary>
		// Token: 0x060009AC RID: 2476 RVA: 0x00003060 File Offset: 0x00001260
		protected virtual void PrivateDisposeNodeList()
		{
		}
	}
}
