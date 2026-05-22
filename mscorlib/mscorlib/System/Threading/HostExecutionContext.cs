using System;

namespace System.Threading
{
	/// <summary>Encapsulates and propagates the host execution context across threads. </summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000268 RID: 616
	[MonoTODO("Useless until the runtime supports it")]
	public class HostExecutionContext : IDisposable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.HostExecutionContext" /> class. </summary>
		// Token: 0x0600169F RID: 5791 RVA: 0x00058301 File Offset: 0x00056501
		public HostExecutionContext()
		{
			this._state = null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.HostExecutionContext" /> class using the specified state. </summary>
		/// <param name="state">An object representing the host execution context state.</param>
		// Token: 0x060016A0 RID: 5792 RVA: 0x00058310 File Offset: 0x00056510
		public HostExecutionContext(object state)
		{
			this._state = state;
		}

		/// <summary>Creates a copy of the current host execution context.</summary>
		/// <returns>A <see cref="T:System.Threading.HostExecutionContext" /> object representing the host context for the current thread.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x060016A1 RID: 5793 RVA: 0x0005831F File Offset: 0x0005651F
		public virtual HostExecutionContext CreateCopy()
		{
			return new HostExecutionContext(this._state);
		}

		/// <summary>Gets or sets the state of the host execution context.</summary>
		/// <returns>An object representing the host execution context state.</returns>
		// Token: 0x17000262 RID: 610
		// (get) Token: 0x060016A2 RID: 5794 RVA: 0x0005832C File Offset: 0x0005652C
		// (set) Token: 0x060016A3 RID: 5795 RVA: 0x00058334 File Offset: 0x00056534
		protected internal object State
		{
			get
			{
				return this._state;
			}
			set
			{
				this._state = value;
			}
		}

		/// <summary>Releases all resources used by the current instance of the <see cref="T:System.Threading.HostExecutionContext" /> class.</summary>
		// Token: 0x060016A4 RID: 5796 RVA: 0x0005833D File Offset: 0x0005653D
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		/// <summary>When overridden in a derived class, releases the unmanaged resources used by the <see cref="T:System.Threading.WaitHandle" />, and optionally releases the managed resources. </summary>
		/// <param name="disposing">true to release both managed and unmanaged resources; false to release only unmanaged resources.</param>
		// Token: 0x060016A5 RID: 5797 RVA: 0x00002BF5 File Offset: 0x00000DF5
		public virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x04000B43 RID: 2883
		private object _state;
	}
}
