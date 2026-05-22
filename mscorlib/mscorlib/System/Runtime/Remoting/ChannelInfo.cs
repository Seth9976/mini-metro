using System;
using System.Runtime.Remoting.Channels;

namespace System.Runtime.Remoting
{
	// Token: 0x02000417 RID: 1047
	[Serializable]
	internal class ChannelInfo : IChannelInfo
	{
		// Token: 0x06002342 RID: 9026 RVA: 0x0008EE48 File Offset: 0x0008D048
		public ChannelInfo()
		{
			this.channelData = ChannelServices.GetCurrentChannelInfo();
		}

		// Token: 0x06002343 RID: 9027 RVA: 0x0008EE5B File Offset: 0x0008D05B
		public ChannelInfo(object remoteChannelData)
		{
			this.channelData = new object[] { remoteChannelData };
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x06002344 RID: 9028 RVA: 0x0008EE73 File Offset: 0x0008D073
		public object[] ChannelData
		{
			get
			{
				return this.channelData;
			}
		}

		// Token: 0x040011CE RID: 4558
		private object[] channelData;
	}
}
