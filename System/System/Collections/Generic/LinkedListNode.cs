using System;

namespace System.Collections.Generic
{
	/// <summary>Represents a node in a <see cref="T:System.Collections.Generic.LinkedList`1" />. This class cannot be inherited.</summary>
	/// <typeparam name="T">Specifies the element type of the linked list.</typeparam>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000388 RID: 904
	public sealed class LinkedListNode<T>
	{
		// Token: 0x0600173C RID: 5948 RVA: 0x0005E9B3 File Offset: 0x0005CBB3
		internal LinkedListNode(LinkedList<T> list, T value)
		{
			this.list = list;
			this.item = value;
		}

		/// <summary>Gets the next node in the <see cref="T:System.Collections.Generic.LinkedList`1" />.</summary>
		/// <returns>A reference to the next node in the <see cref="T:System.Collections.Generic.LinkedList`1" />, or null if the current node is the last element (<see cref="P:System.Collections.Generic.LinkedList`1.Last" />) of the <see cref="T:System.Collections.Generic.LinkedList`1" />.</returns>
		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x0600173D RID: 5949 RVA: 0x0005E9C9 File Offset: 0x0005CBC9
		public LinkedListNode<T> Next
		{
			get
			{
				if (this.next != null && this.next != this.list.head)
				{
					return this.next;
				}
				return null;
			}
		}

		/// <summary>Gets the value contained in the node.</summary>
		/// <returns>The value contained in the node.</returns>
		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x0600173E RID: 5950 RVA: 0x0005E9EE File Offset: 0x0005CBEE
		public T Value
		{
			get
			{
				return this.item;
			}
		}

		// Token: 0x0600173F RID: 5951 RVA: 0x0005E9F6 File Offset: 0x0005CBF6
		internal void Invalidate()
		{
			this.list = null;
			this.next = null;
			this.prev = null;
		}

		// Token: 0x04000CFF RID: 3327
		internal LinkedList<T> list;

		// Token: 0x04000D00 RID: 3328
		internal LinkedListNode<T> next;

		// Token: 0x04000D01 RID: 3329
		internal LinkedListNode<T> prev;

		// Token: 0x04000D02 RID: 3330
		internal T item;
	}
}
