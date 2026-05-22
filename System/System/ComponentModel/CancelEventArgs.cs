using System;

namespace System.ComponentModel
{
	/// <summary>Provides data for a cancelable event.</summary>
	// Token: 0x0200031D RID: 797
	public class CancelEventArgs : EventArgs
	{
		/// <summary>Gets or sets a value indicating whether the event should be canceled.</summary>
		/// <returns>true if the event should be canceled; otherwise, false.</returns>
		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x060013D6 RID: 5078 RVA: 0x0004CC55 File Offset: 0x0004AE55
		// (set) Token: 0x060013D7 RID: 5079 RVA: 0x0004CC5D File Offset: 0x0004AE5D
		public bool Cancel { get; set; }

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.CancelEventArgs" /> class with the <see cref="P:System.ComponentModel.CancelEventArgs.Cancel" /> property set to false.</summary>
		// Token: 0x060013D8 RID: 5080 RVA: 0x00009BA1 File Offset: 0x00007DA1
		public CancelEventArgs()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.CancelEventArgs" /> class with the <see cref="P:System.ComponentModel.CancelEventArgs.Cancel" /> property set to the given value.</summary>
		/// <param name="cancel">true to cancel the event; otherwise, false. </param>
		// Token: 0x060013D9 RID: 5081 RVA: 0x0004CC66 File Offset: 0x0004AE66
		public CancelEventArgs(bool cancel)
		{
			this.Cancel = cancel;
		}
	}
}
