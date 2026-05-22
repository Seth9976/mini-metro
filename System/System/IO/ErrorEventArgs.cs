using System;

namespace System.IO
{
	/// <summary>Provides data for the <see cref="E:System.IO.FileSystemWatcher.Error" /> event.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020003A7 RID: 935
	public class ErrorEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.IO.ErrorEventArgs" /> class.</summary>
		/// <param name="exception">An <see cref="T:System.Exception" /> that represents the error that occurred. </param>
		// Token: 0x06001808 RID: 6152 RVA: 0x00061086 File Offset: 0x0005F286
		public ErrorEventArgs(Exception exception)
		{
			this.exception = exception;
		}

		// Token: 0x04000D63 RID: 3427
		private Exception exception;
	}
}
