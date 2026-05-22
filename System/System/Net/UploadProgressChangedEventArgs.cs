using System;
using System.ComponentModel;
using Unity;

namespace System.Net
{
	/// <summary>Provides data for the <see cref="E:System.Net.WebClient.UploadProgressChanged" /> event of a <see cref="T:System.Net.WebClient" />.</summary>
	// Token: 0x02000444 RID: 1092
	public class UploadProgressChangedEventArgs : ProgressChangedEventArgs
	{
		// Token: 0x06001CD0 RID: 7376 RVA: 0x00073D78 File Offset: 0x00071F78
		internal UploadProgressChangedEventArgs(int progressPercentage, object userToken, long bytesSent, long totalBytesToSend, long bytesReceived, long totalBytesToReceive)
			: base(progressPercentage, userToken)
		{
			this.BytesReceived = bytesReceived;
			this.TotalBytesToReceive = totalBytesToReceive;
			this.BytesSent = bytesSent;
			this.TotalBytesToSend = totalBytesToSend;
		}

		/// <summary>Gets the number of bytes received.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that indicates the number of bytes received.</returns>
		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x06001CD1 RID: 7377 RVA: 0x00073DA1 File Offset: 0x00071FA1
		public long BytesReceived { get; }

		/// <summary>Gets the total number of bytes in a <see cref="T:System.Net.WebClient" /> data upload operation.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that indicates the number of bytes that will be received.</returns>
		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x06001CD2 RID: 7378 RVA: 0x00073DA9 File Offset: 0x00071FA9
		public long TotalBytesToReceive { get; }

		/// <summary>Gets the number of bytes sent.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that indicates the number of bytes sent.</returns>
		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x06001CD3 RID: 7379 RVA: 0x00073DB1 File Offset: 0x00071FB1
		public long BytesSent { get; }

		/// <summary>Gets the total number of bytes to send.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that indicates the number of bytes that will be sent.</returns>
		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x06001CD4 RID: 7380 RVA: 0x00073DB9 File Offset: 0x00071FB9
		public long TotalBytesToSend { get; }

		// Token: 0x06001CD5 RID: 7381 RVA: 0x00021D6C File Offset: 0x0001FF6C
		internal UploadProgressChangedEventArgs()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}
	}
}
