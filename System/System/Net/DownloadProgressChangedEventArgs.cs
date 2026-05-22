using System;
using System.ComponentModel;
using Unity;

namespace System.Net
{
	/// <summary>Provides data for the <see cref="E:System.Net.WebClient.DownloadProgressChanged" /> event of a <see cref="T:System.Net.WebClient" />.</summary>
	// Token: 0x02000443 RID: 1091
	public class DownloadProgressChangedEventArgs : ProgressChangedEventArgs
	{
		// Token: 0x06001CCC RID: 7372 RVA: 0x00073D4F File Offset: 0x00071F4F
		internal DownloadProgressChangedEventArgs(int progressPercentage, object userToken, long bytesReceived, long totalBytesToReceive)
			: base(progressPercentage, userToken)
		{
			this.BytesReceived = bytesReceived;
			this.TotalBytesToReceive = totalBytesToReceive;
		}

		/// <summary>Gets the number of bytes received.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that indicates the number of bytes received.</returns>
		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06001CCD RID: 7373 RVA: 0x00073D68 File Offset: 0x00071F68
		public long BytesReceived { get; }

		/// <summary>Gets the total number of bytes in a <see cref="T:System.Net.WebClient" /> data download operation.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that indicates the number of bytes that will be received.</returns>
		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06001CCE RID: 7374 RVA: 0x00073D70 File Offset: 0x00071F70
		public long TotalBytesToReceive { get; }

		// Token: 0x06001CCF RID: 7375 RVA: 0x00021D6C File Offset: 0x0001FF6C
		internal DownloadProgressChangedEventArgs()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}
	}
}
