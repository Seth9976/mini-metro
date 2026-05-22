using System;

namespace System.Threading
{
	/// <summary>Represents a method to be called when a message is to be dispatched to a synchronization context.  </summary>
	/// <param name="state">The object passed to the delegate.</param>
	/// <filterpriority>2</filterpriority>
	// Token: 0x0200020E RID: 526
	// (Invoke) Token: 0x0600138B RID: 5003
	public delegate void SendOrPostCallback(object state);
}
