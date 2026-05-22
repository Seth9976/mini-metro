using System;

namespace System.ComponentModel
{
	/// <summary>Represents the method that will handle the MethodNameCompleted event of an asynchronous operation.</summary>
	/// <param name="sender">The source of the event. </param>
	/// <param name="e">An <see cref="T:System.ComponentModel.AsyncCompletedEventArgs" /> that contains the event data. </param>
	// Token: 0x0200032B RID: 811
	// (Invoke) Token: 0x06001401 RID: 5121
	public delegate void AsyncCompletedEventHandler(object sender, AsyncCompletedEventArgs e);
}
