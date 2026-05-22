using System;
using System.Runtime.CompilerServices;

namespace System.Diagnostics.Tracing
{
	/// <summary>Provides the ability to create events for event tracing for Windows (ETW).</summary>
	// Token: 0x020006EB RID: 1771
	public class EventSource : IDisposable
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Diagnostics.Tracing.EventSource" /> class.</summary>
		// Token: 0x060038F2 RID: 14578 RVA: 0x000DD040 File Offset: 0x000DB240
		protected EventSource()
		{
			this.Name = base.GetType().Name;
		}

		// Token: 0x060038F3 RID: 14579 RVA: 0x000DD059 File Offset: 0x000DB259
		public EventSource(string eventSourceName)
		{
			this.Name = eventSourceName;
		}

		// Token: 0x060038F4 RID: 14580 RVA: 0x000DD068 File Offset: 0x000DB268
		internal EventSource(Guid eventSourceGuid, string eventSourceName)
			: this(eventSourceName)
		{
		}

		// Token: 0x060038F5 RID: 14581 RVA: 0x000DD074 File Offset: 0x000DB274
		~EventSource()
		{
			this.Dispose(false);
		}

		/// <summary>The friendly name of the class that is derived from the event source.</summary>
		/// <returns>The friendly name of the derived class.  The default is the simple name of the class.</returns>
		// Token: 0x17000912 RID: 2322
		// (set) Token: 0x060038F6 RID: 14582 RVA: 0x000DD0A4 File Offset: 0x000DB2A4
		private string Name
		{
			[CompilerGenerated]
			set
			{
				this.<Name>k__BackingField = value;
			}
		}

		/// <summary>Determines whether the current event source is enabled.</summary>
		/// <returns>true if the current event source is enabled; otherwise, false.</returns>
		// Token: 0x060038F7 RID: 14583 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public bool IsEnabled()
		{
			return false;
		}

		/// <summary>Determines whether the current event source that has the specified level and keyword is enabled.</summary>
		/// <returns>true if the event source is enabled; otherwise, false.</returns>
		/// <param name="level">The level of the event source.</param>
		/// <param name="keywords">The keyword of the event source.</param>
		// Token: 0x060038F8 RID: 14584 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public bool IsEnabled(EventLevel level, EventKeywords keywords)
		{
			return false;
		}

		/// <summary>Releases all resources used by the current instance of the <see cref="T:System.Diagnostics.Tracing.EventSource" /> class.</summary>
		// Token: 0x060038F9 RID: 14585 RVA: 0x000DD0AD File Offset: 0x000DB2AD
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.Diagnostics.Tracing.EventSource" /> class and optionally releases the managed resources.</summary>
		/// <param name="disposing">true to release both managed and unmanaged resources; false to release only unmanaged resources. </param>
		// Token: 0x060038FA RID: 14586 RVA: 0x00002BF5 File Offset: 0x00000DF5
		protected virtual void Dispose(bool disposing)
		{
		}

		/// <summary>Writes an event by using the provided event identifier and 32-bit integer argument.</summary>
		/// <param name="eventId">The event identifier.</param>
		/// <param name="arg1">An integer argument.</param>
		// Token: 0x060038FB RID: 14587 RVA: 0x000DD0BC File Offset: 0x000DB2BC
		protected void WriteEvent(int eventId, int arg1)
		{
			this.WriteEvent(eventId, new object[] { arg1 });
		}

		/// <summary>Writes an event by using the provided event identifier and string argument.</summary>
		/// <param name="eventId">The event identifier.</param>
		/// <param name="arg1">A string argument.</param>
		// Token: 0x060038FC RID: 14588 RVA: 0x000DD0D4 File Offset: 0x000DB2D4
		protected void WriteEvent(int eventId, string arg1)
		{
			this.WriteEvent(eventId, new object[] { arg1 });
		}

		/// <summary>Writes an event by using the provided event identifier and 32-bit integer arguments.</summary>
		/// <param name="eventId">The event identifier.</param>
		/// <param name="arg1">An integer argument.</param>
		/// <param name="arg2">An integer argument.</param>
		// Token: 0x060038FD RID: 14589 RVA: 0x000DD0E7 File Offset: 0x000DB2E7
		protected void WriteEvent(int eventId, int arg1, int arg2)
		{
			this.WriteEvent(eventId, new object[] { arg1, arg2 });
		}

		/// <summary>Writes an event by using the provided event identifier and 32-bit integer arguments.</summary>
		/// <param name="eventId">The event identifier.</param>
		/// <param name="arg1">An integer argument.</param>
		/// <param name="arg2">An integer argument.</param>
		/// <param name="arg3">An integer argument.</param>
		// Token: 0x060038FE RID: 14590 RVA: 0x000DD108 File Offset: 0x000DB308
		protected void WriteEvent(int eventId, int arg1, int arg2, int arg3)
		{
			this.WriteEvent(eventId, new object[] { arg1, arg2, arg3 });
		}

		/// <summary>Writes an event by using the provided event identifier and array of arguments.</summary>
		/// <param name="eventId">The event identifier.</param>
		/// <param name="args">An array of objects.</param>
		// Token: 0x060038FF RID: 14591 RVA: 0x00002BF5 File Offset: 0x00000DF5
		protected void WriteEvent(int eventId, params object[] args)
		{
		}

		/// <summary>Writes an event by using the provided event identifier and string arguments.</summary>
		/// <param name="eventId">The event identifier.</param>
		/// <param name="arg1">A string argument.</param>
		/// <param name="arg2">A string argument.</param>
		/// <param name="arg3">A string argument.</param>
		// Token: 0x06003900 RID: 14592 RVA: 0x000DD133 File Offset: 0x000DB333
		protected void WriteEvent(int eventId, string arg1, string arg2, string arg3)
		{
			this.WriteEvent(eventId, new object[] { arg1, arg2, arg3 });
		}

		/// <summary>Creates a new <see cref="Overload:System.Diagnostics.Tracing.EventSource.WriteEvent" /> overload by using the provided event identifier and event data.</summary>
		/// <param name="eventId">The event identifier.</param>
		/// <param name="eventDataCount">The number of event data items.</param>
		/// <param name="data">The structure that contains the event data.</param>
		// Token: 0x06003901 RID: 14593 RVA: 0x00002BF5 File Offset: 0x00000DF5
		[CLSCompliant(false)]
		protected unsafe void WriteEventCore(int eventId, int eventDataCount, EventSource.EventData* data)
		{
		}

		/// <summary>Provides the event data for creating fast <see cref="Overload:System.Diagnostics.Tracing.EventSource.WriteEvent" /> overloads by using the <see cref="M:System.Diagnostics.Tracing.EventSource.WriteEventCore(System.Int32,System.Int32,System.Diagnostics.Tracing.EventSource.EventData*)" /> method.</summary>
		// Token: 0x020006EC RID: 1772
		protected internal struct EventData
		{
			/// <summary>Gets or sets the pointer to the data for the new <see cref="Overload:System.Diagnostics.Tracing.EventSource.WriteEvent" /> overload.</summary>
			/// <returns>The pointer to the data.</returns>
			// Token: 0x17000913 RID: 2323
			// (set) Token: 0x06003902 RID: 14594 RVA: 0x000DD14F File Offset: 0x000DB34F
			public IntPtr DataPointer
			{
				[CompilerGenerated]
				set
				{
					this.<DataPointer>k__BackingField = value;
				}
			}

			/// <summary>Gets or sets the number of payload items in the new <see cref="Overload:System.Diagnostics.Tracing.EventSource.WriteEvent" /> overload.</summary>
			/// <returns>The number of payload items in the new overload.</returns>
			// Token: 0x17000914 RID: 2324
			// (set) Token: 0x06003903 RID: 14595 RVA: 0x000DD158 File Offset: 0x000DB358
			public int Size
			{
				[CompilerGenerated]
				set
				{
					this.<Size>k__BackingField = value;
				}
			}

			// Token: 0x17000915 RID: 2325
			// (set) Token: 0x06003904 RID: 14596 RVA: 0x000DD161 File Offset: 0x000DB361
			internal int Reserved
			{
				[CompilerGenerated]
				set
				{
					this.<Reserved>k__BackingField = value;
				}
			}
		}
	}
}
