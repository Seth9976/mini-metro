using System;

namespace System.ComponentModel
{
	/// <summary>Provides a simple list of delegates. This class cannot be inherited.</summary>
	// Token: 0x0200028E RID: 654
	public sealed class EventHandlerList : IDisposable
	{
		// Token: 0x06000FA8 RID: 4008 RVA: 0x00042E22 File Offset: 0x00041022
		internal EventHandlerList(Component parent)
		{
			this._parent = parent;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.EventHandlerList" /> class. </summary>
		// Token: 0x06000FA9 RID: 4009 RVA: 0x000027B1 File Offset: 0x000009B1
		public EventHandlerList()
		{
		}

		/// <summary>Gets or sets the delegate for the specified object.</summary>
		/// <returns>The delegate for the specified key, or null if a delegate does not exist.</returns>
		/// <param name="key">An object to find in the list. </param>
		// Token: 0x17000368 RID: 872
		public Delegate this[object key]
		{
			get
			{
				EventHandlerList.ListEntry listEntry = null;
				if (this._parent == null || this._parent.CanRaiseEventsInternal)
				{
					listEntry = this.Find(key);
				}
				if (listEntry == null)
				{
					return null;
				}
				return listEntry._handler;
			}
			set
			{
				EventHandlerList.ListEntry listEntry = this.Find(key);
				if (listEntry != null)
				{
					listEntry._handler = value;
					return;
				}
				this._head = new EventHandlerList.ListEntry(key, value, this._head);
			}
		}

		/// <summary>Adds a delegate to the list.</summary>
		/// <param name="key">The object that owns the event. </param>
		/// <param name="value">The delegate to add to the list. </param>
		// Token: 0x06000FAC RID: 4012 RVA: 0x00042EA0 File Offset: 0x000410A0
		public void AddHandler(object key, Delegate value)
		{
			EventHandlerList.ListEntry listEntry = this.Find(key);
			if (listEntry != null)
			{
				listEntry._handler = Delegate.Combine(listEntry._handler, value);
				return;
			}
			this._head = new EventHandlerList.ListEntry(key, value, this._head);
		}

		/// <summary>Adds a list of delegates to the current list.</summary>
		/// <param name="listToAddFrom">The list to add.</param>
		// Token: 0x06000FAD RID: 4013 RVA: 0x00042EE0 File Offset: 0x000410E0
		public void AddHandlers(EventHandlerList listToAddFrom)
		{
			for (EventHandlerList.ListEntry listEntry = listToAddFrom._head; listEntry != null; listEntry = listEntry._next)
			{
				this.AddHandler(listEntry._key, listEntry._handler);
			}
		}

		/// <summary>Disposes the delegate list.</summary>
		// Token: 0x06000FAE RID: 4014 RVA: 0x00042F12 File Offset: 0x00041112
		public void Dispose()
		{
			this._head = null;
		}

		// Token: 0x06000FAF RID: 4015 RVA: 0x00042F1C File Offset: 0x0004111C
		private EventHandlerList.ListEntry Find(object key)
		{
			EventHandlerList.ListEntry listEntry = this._head;
			while (listEntry != null && listEntry._key != key)
			{
				listEntry = listEntry._next;
			}
			return listEntry;
		}

		/// <summary>Removes a delegate from the list.</summary>
		/// <param name="key">The object that owns the event. </param>
		/// <param name="value">The delegate to remove from the list. </param>
		// Token: 0x06000FB0 RID: 4016 RVA: 0x00042F48 File Offset: 0x00041148
		public void RemoveHandler(object key, Delegate value)
		{
			EventHandlerList.ListEntry listEntry = this.Find(key);
			if (listEntry != null)
			{
				listEntry._handler = Delegate.Remove(listEntry._handler, value);
			}
		}

		// Token: 0x04000AB0 RID: 2736
		private EventHandlerList.ListEntry _head;

		// Token: 0x04000AB1 RID: 2737
		private Component _parent;

		// Token: 0x0200028F RID: 655
		private sealed class ListEntry
		{
			// Token: 0x06000FB1 RID: 4017 RVA: 0x00042F72 File Offset: 0x00041172
			public ListEntry(object key, Delegate handler, EventHandlerList.ListEntry next)
			{
				this._next = next;
				this._key = key;
				this._handler = handler;
			}

			// Token: 0x04000AB2 RID: 2738
			internal EventHandlerList.ListEntry _next;

			// Token: 0x04000AB3 RID: 2739
			internal object _key;

			// Token: 0x04000AB4 RID: 2740
			internal Delegate _handler;
		}
	}
}
