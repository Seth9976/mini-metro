using System;

namespace System.Net
{
	/// <summary>The timeout manager to use for an <see cref="T:System.Net.HttpListener" /> object.</summary>
	// Token: 0x02000515 RID: 1301
	public class HttpListenerTimeoutManager
	{
		/// <summary>Gets or sets the time, in seconds, allowed for the request entity body to arrive.</summary>
		/// <returns>Returns <see cref="T:System.TimeSpan" />.The time, in seconds, allowed for the request entity body to arrive.</returns>
		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x06002260 RID: 8800 RVA: 0x0000AA5B File Offset: 0x00008C5B
		// (set) Token: 0x06002261 RID: 8801 RVA: 0x0000AA5B File Offset: 0x00008C5B
		[MonoTODO]
		public TimeSpan EntityBody
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets or sets the time, in seconds, allowed for the <see cref="T:System.Net.HttpListener" />  to drain the entity body on a Keep-Alive connection.</summary>
		/// <returns>Returns <see cref="T:System.TimeSpan" />.The time, in seconds, allowed for the <see cref="T:System.Net.HttpListener" />  to drain the entity body on a Keep-Alive connection.</returns>
		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x06002262 RID: 8802 RVA: 0x0000AA5B File Offset: 0x00008C5B
		// (set) Token: 0x06002263 RID: 8803 RVA: 0x0000AA5B File Offset: 0x00008C5B
		[MonoTODO]
		public TimeSpan DrainEntityBody
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets or sets the time, in seconds, allowed for the request to remain in the request queue before the <see cref="T:System.Net.HttpListener" /> picks it up.</summary>
		/// <returns>Returns <see cref="T:System.TimeSpan" />.The time, in seconds, allowed for the request to remain in the request queue before the <see cref="T:System.Net.HttpListener" /> picks it up.</returns>
		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x06002264 RID: 8804 RVA: 0x0000AA5B File Offset: 0x00008C5B
		// (set) Token: 0x06002265 RID: 8805 RVA: 0x0000AA5B File Offset: 0x00008C5B
		[MonoTODO]
		public TimeSpan RequestQueue
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets or sets the time, in seconds, allowed for an idle connection.</summary>
		/// <returns>Returns <see cref="T:System.TimeSpan" />.The time, in seconds, allowed for an idle connection.</returns>
		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x06002266 RID: 8806 RVA: 0x0000AA5B File Offset: 0x00008C5B
		// (set) Token: 0x06002267 RID: 8807 RVA: 0x0000AA5B File Offset: 0x00008C5B
		[MonoTODO]
		public TimeSpan IdleConnection
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets or sets the time, in seconds, allowed for the <see cref="T:System.Net.HttpListener" /> to parse the request header.</summary>
		/// <returns>Returns <see cref="T:System.TimeSpan" />.The time, in seconds, allowed for the <see cref="T:System.Net.HttpListener" /> to parse the request header.</returns>
		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x06002268 RID: 8808 RVA: 0x0000AA5B File Offset: 0x00008C5B
		// (set) Token: 0x06002269 RID: 8809 RVA: 0x0000AA5B File Offset: 0x00008C5B
		[MonoTODO]
		public TimeSpan HeaderWait
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>Gets or sets the minimum send rate, in bytes-per-second, for the response. </summary>
		/// <returns>Returns <see cref="T:System.Int64" />.The minimum send rate, in bytes-per-second, for the response.</returns>
		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x0600226A RID: 8810 RVA: 0x0000AA5B File Offset: 0x00008C5B
		// (set) Token: 0x0600226B RID: 8811 RVA: 0x0000AA5B File Offset: 0x00008C5B
		[MonoTODO]
		public long MinSendBytesPerSecond
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}
	}
}
