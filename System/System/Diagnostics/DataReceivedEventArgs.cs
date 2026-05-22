using System;

namespace System.Diagnostics
{
	/// <summary>Provides data for the <see cref="E:System.Diagnostics.Process.OutputDataReceived" /> and <see cref="E:System.Diagnostics.Process.ErrorDataReceived" /> events.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020001C2 RID: 450
	public class DataReceivedEventArgs : EventArgs
	{
		// Token: 0x06000A9D RID: 2717 RVA: 0x000340D2 File Offset: 0x000322D2
		internal DataReceivedEventArgs(string data)
		{
			this.data = data;
		}

		/// <summary>Gets the line of characters that was written to a redirected <see cref="T:System.Diagnostics.Process" /> output stream.</summary>
		/// <returns>The line that was written by an associated <see cref="T:System.Diagnostics.Process" /> to its redirected <see cref="P:System.Diagnostics.Process.StandardOutput" /> or <see cref="P:System.Diagnostics.Process.StandardError" /> stream.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000A9E RID: 2718 RVA: 0x000340E1 File Offset: 0x000322E1
		public string Data
		{
			get
			{
				return this.data;
			}
		}

		// Token: 0x040007E8 RID: 2024
		private string data;
	}
}
