using System;

namespace System.ComponentModel
{
	/// <summary>Represents the method that will handle the <see cref="E:System.ComponentModel.BackgroundWorker.DoWork" /> event. This class cannot be inherited.</summary>
	/// <param name="sender">The source of the event.</param>
	/// <param name="e">A <see cref="T:System.ComponentModel.DoWorkEventArgs" />    that contains the event data.</param>
	// Token: 0x02000336 RID: 822
	// (Invoke) Token: 0x0600145A RID: 5210
	public delegate void DoWorkEventHandler(object sender, DoWorkEventArgs e);
}
