using System;
using System.Threading;

namespace System
{
	/// <summary>Represents the status of an asynchronous operation. </summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020000F7 RID: 247
	public interface IAsyncResult
	{
		/// <summary>Gets a value that indicates whether the asynchronous operation has completed.</summary>
		/// <returns>true if the operation is complete; otherwise, false.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x0600084C RID: 2124
		bool IsCompleted { get; }

		/// <summary>Gets a <see cref="T:System.Threading.WaitHandle" /> that is used to wait for an asynchronous operation to complete.</summary>
		/// <returns>A <see cref="T:System.Threading.WaitHandle" /> that is used to wait for an asynchronous operation to complete.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600084D RID: 2125
		WaitHandle AsyncWaitHandle { get; }

		/// <summary>Gets a user-defined object that qualifies or contains information about an asynchronous operation.</summary>
		/// <returns>A user-defined object that qualifies or contains information about an asynchronous operation.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x0600084E RID: 2126
		object AsyncState { get; }

		/// <summary>Gets a value that indicates whether the asynchronous operation completed synchronously.</summary>
		/// <returns>true if the asynchronous operation completed synchronously; otherwise, false.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600084F RID: 2127
		bool CompletedSynchronously { get; }
	}
}
