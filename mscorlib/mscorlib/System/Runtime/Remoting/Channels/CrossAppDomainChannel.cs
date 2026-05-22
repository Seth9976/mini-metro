using System;
using System.Runtime.Remoting.Messaging;
using System.Threading;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x0200045D RID: 1117
	[Serializable]
	internal class CrossAppDomainChannel : IChannel, IChannelSender, IChannelReceiver
	{
		// Token: 0x060024FA RID: 9466 RVA: 0x00095670 File Offset: 0x00093870
		internal static void RegisterCrossAppDomainChannel()
		{
			object obj = CrossAppDomainChannel.s_lock;
			lock (obj)
			{
				ChannelServices.RegisterChannel(new CrossAppDomainChannel());
			}
		}

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x060024FB RID: 9467 RVA: 0x000956B4 File Offset: 0x000938B4
		public virtual string ChannelName
		{
			get
			{
				return "MONOCAD";
			}
		}

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x060024FC RID: 9468 RVA: 0x000956BB File Offset: 0x000938BB
		public virtual int ChannelPriority
		{
			get
			{
				return 100;
			}
		}

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x060024FD RID: 9469 RVA: 0x000956BF File Offset: 0x000938BF
		public virtual object ChannelData
		{
			get
			{
				return new CrossAppDomainData(Thread.GetDomainID());
			}
		}

		// Token: 0x060024FE RID: 9470 RVA: 0x00002BF5 File Offset: 0x00000DF5
		public virtual void StartListening(object data)
		{
		}

		// Token: 0x060024FF RID: 9471 RVA: 0x000956CC File Offset: 0x000938CC
		public virtual IMessageSink CreateMessageSink(string url, object data, out string uri)
		{
			uri = null;
			if (data != null)
			{
				CrossAppDomainData crossAppDomainData = data as CrossAppDomainData;
				if (crossAppDomainData != null && crossAppDomainData.ProcessID == RemotingConfiguration.ProcessId)
				{
					return CrossAppDomainSink.GetSink(crossAppDomainData.DomainID);
				}
			}
			if (url != null && url.StartsWith("MONOCAD"))
			{
				throw new NotSupportedException("Can't create a named channel via crossappdomain");
			}
			return null;
		}

		// Token: 0x04001283 RID: 4739
		private static object s_lock = new object();
	}
}
