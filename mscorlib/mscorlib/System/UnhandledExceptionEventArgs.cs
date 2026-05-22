using System;

namespace System
{
	/// <summary>Provides data for the event that is raised when there is an exception that is not handled in any application domain.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000152 RID: 338
	[Serializable]
	public class UnhandledExceptionEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.UnhandledExceptionEventArgs" /> class with the exception object and a common language runtime termination flag.</summary>
		/// <param name="exception">The exception that is not handled. </param>
		/// <param name="isTerminating">true if the runtime is terminating; otherwise, false. </param>
		// Token: 0x06000C2D RID: 3117 RVA: 0x00033983 File Offset: 0x00031B83
		public UnhandledExceptionEventArgs(object exception, bool isTerminating)
		{
			this._exception = exception;
			this._isTerminating = isTerminating;
		}

		/// <summary>Gets the unhandled exception object.</summary>
		/// <returns>The unhandled exception object.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000C2E RID: 3118 RVA: 0x00033999 File Offset: 0x00031B99
		public object ExceptionObject
		{
			get
			{
				return this._exception;
			}
		}

		/// <summary>Indicates whether the common language runtime is terminating.</summary>
		/// <returns>true if the runtime is terminating; otherwise, false.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000C2F RID: 3119 RVA: 0x000339A1 File Offset: 0x00031BA1
		public bool IsTerminating
		{
			get
			{
				return this._isTerminating;
			}
		}

		// Token: 0x040004E0 RID: 1248
		private object _exception;

		// Token: 0x040004E1 RID: 1249
		private bool _isTerminating;
	}
}
