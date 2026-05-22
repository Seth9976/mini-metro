using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace Mono.Net.Dns
{
	// Token: 0x020000A2 RID: 162
	internal sealed class SimpleResolver : IDisposable
	{
		// Token: 0x06000256 RID: 598 RVA: 0x00009050 File Offset: 0x00007250
		public SimpleResolver()
		{
			this.queries = new Dictionary<int, SimpleResolverEventArgs>();
			this.receive_cb = new AsyncCallback(this.OnReceive);
			this.timeout_cb = new TimerCallback(this.OnTimeout);
			this.InitFromSystem();
			this.InitSocket();
		}

		// Token: 0x06000257 RID: 599 RVA: 0x0000909E File Offset: 0x0000729E
		void IDisposable.Dispose()
		{
			if (!this.disposed)
			{
				this.disposed = true;
				if (this.client != null)
				{
					this.client.Close();
					this.client = null;
				}
			}
		}

		// Token: 0x06000258 RID: 600 RVA: 0x000090CC File Offset: 0x000072CC
		private void GetLocalHost(SimpleResolverEventArgs args)
		{
			IPHostEntry iphostEntry = new IPHostEntry();
			iphostEntry.HostName = "localhost";
			iphostEntry.AddressList = new IPAddress[] { IPAddress.Loopback };
			iphostEntry.Aliases = SimpleResolver.EmptyStrings;
			args.ResolverError = ResolverError.NoError;
			args.HostEntry = iphostEntry;
		}

		// Token: 0x06000259 RID: 601 RVA: 0x00009118 File Offset: 0x00007318
		public bool GetHostAddressesAsync(SimpleResolverEventArgs args)
		{
			if (args == null)
			{
				throw new ArgumentNullException("args");
			}
			if (args.HostName == null)
			{
				throw new ArgumentNullException("args.HostName is null");
			}
			if (args.HostName.Length > 255)
			{
				throw new ArgumentException("args.HostName is too long");
			}
			args.Reset(ResolverAsyncOperation.GetHostAddresses);
			string hostName = args.HostName;
			if (hostName == "")
			{
				this.GetLocalHost(args);
				return false;
			}
			IPAddress ipaddress;
			if (IPAddress.TryParse(hostName, out ipaddress))
			{
				args.HostEntry = new IPHostEntry
				{
					HostName = hostName,
					Aliases = SimpleResolver.EmptyStrings,
					AddressList = new IPAddress[] { ipaddress }
				};
				return false;
			}
			this.SendAQuery(args, true);
			return true;
		}

		// Token: 0x0600025A RID: 602 RVA: 0x000091CC File Offset: 0x000073CC
		public bool GetHostEntryAsync(SimpleResolverEventArgs args)
		{
			if (args == null)
			{
				throw new ArgumentNullException("args");
			}
			if (args.HostName == null)
			{
				throw new ArgumentNullException("args.HostName is null");
			}
			if (args.HostName.Length > 255)
			{
				throw new ArgumentException("args.HostName is too long");
			}
			args.Reset(ResolverAsyncOperation.GetHostEntry);
			string hostName = args.HostName;
			if (hostName == "")
			{
				this.GetLocalHost(args);
				return false;
			}
			IPAddress ipaddress;
			if (IPAddress.TryParse(hostName, out ipaddress))
			{
				args.HostEntry = new IPHostEntry
				{
					HostName = hostName,
					Aliases = SimpleResolver.EmptyStrings,
					AddressList = new IPAddress[] { ipaddress }
				};
				args.PTRAddress = ipaddress;
				this.SendPTRQuery(args, true);
				return true;
			}
			this.SendAQuery(args, true);
			return true;
		}

		// Token: 0x0600025B RID: 603 RVA: 0x00009290 File Offset: 0x00007490
		private bool AddQuery(DnsQuery query, SimpleResolverEventArgs args)
		{
			Dictionary<int, SimpleResolverEventArgs> dictionary = this.queries;
			lock (dictionary)
			{
				if (this.queries.ContainsKey((int)query.Header.ID))
				{
					return false;
				}
				this.queries[(int)query.Header.ID] = args;
			}
			return true;
		}

		// Token: 0x0600025C RID: 604 RVA: 0x00009300 File Offset: 0x00007500
		private static DnsQuery GetQuery(string host, DnsQType q, DnsQClass c)
		{
			return new DnsQuery(host, q, c);
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000930A File Offset: 0x0000750A
		private void SendAQuery(SimpleResolverEventArgs args, bool add_it)
		{
			this.SendAQuery(args, args.HostName, add_it);
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000931C File Offset: 0x0000751C
		private void SendAQuery(SimpleResolverEventArgs args, string host, bool add_it)
		{
			DnsQuery query = SimpleResolver.GetQuery(host, DnsQType.A, DnsQClass.Internet);
			this.SendQuery(args, query, add_it);
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0000933C File Offset: 0x0000753C
		private static string GetPTRName(IPAddress address)
		{
			byte[] addressBytes = address.GetAddressBytes();
			StringBuilder stringBuilder = new StringBuilder(28);
			for (int i = addressBytes.Length - 1; i >= 0; i--)
			{
				stringBuilder.AppendFormat("{0}.", addressBytes[i]);
			}
			stringBuilder.Append("in-addr.arpa");
			return stringBuilder.ToString();
		}

		// Token: 0x06000260 RID: 608 RVA: 0x00009390 File Offset: 0x00007590
		private void SendPTRQuery(SimpleResolverEventArgs args, bool add_it)
		{
			DnsQuery query = SimpleResolver.GetQuery(SimpleResolver.GetPTRName(args.PTRAddress), DnsQType.PTR, DnsQClass.Internet);
			this.SendQuery(args, query, add_it);
		}

		// Token: 0x06000261 RID: 609 RVA: 0x000093BC File Offset: 0x000075BC
		private void SendQuery(SimpleResolverEventArgs args, DnsQuery query, bool add_it)
		{
			int num = 0;
			if (add_it)
			{
				for (;;)
				{
					query.Header.ID = (ushort)new Random().Next(1, 65534);
					if (num > 500)
					{
						break;
					}
					if (this.AddQuery(query, args))
					{
						goto Block_2;
					}
				}
				throw new InvalidOperationException("Too many pending queries (or really bad luck)");
				Block_2:
				args.QueryID = query.Header.ID;
			}
			else
			{
				query.Header.ID = args.QueryID;
			}
			if (args.Timer == null)
			{
				args.Timer = new Timer(this.timeout_cb, args, 5000, -1);
			}
			else
			{
				args.Timer.Change(5000, -1);
			}
			this.client.BeginSend(query.Packet, 0, query.Length, SocketFlags.None, null, null);
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0000947B File Offset: 0x0000767B
		private byte[] GetFreshBuffer()
		{
			return new byte[512];
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0000306C File Offset: 0x0000126C
		private void FreeBuffer(byte[] buffer)
		{
		}

		// Token: 0x06000264 RID: 612 RVA: 0x00009488 File Offset: 0x00007688
		private void InitSocket()
		{
			this.client = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
			this.client.Blocking = true;
			this.client.Bind(new IPEndPoint(IPAddress.Any, 0));
			this.client.Connect(this.endpoints[0]);
			this.BeginReceive();
		}

		// Token: 0x06000265 RID: 613 RVA: 0x000094E0 File Offset: 0x000076E0
		private void BeginReceive()
		{
			byte[] freshBuffer = this.GetFreshBuffer();
			this.client.BeginReceive(freshBuffer, 0, freshBuffer.Length, SocketFlags.None, this.receive_cb, freshBuffer);
		}

		// Token: 0x06000266 RID: 614 RVA: 0x00009510 File Offset: 0x00007710
		private void OnTimeout(object obj)
		{
			SimpleResolverEventArgs simpleResolverEventArgs = (SimpleResolverEventArgs)obj;
			Dictionary<int, SimpleResolverEventArgs> dictionary = this.queries;
			lock (dictionary)
			{
				SimpleResolverEventArgs simpleResolverEventArgs2;
				if (this.queries.TryGetValue((int)simpleResolverEventArgs.QueryID, out simpleResolverEventArgs2))
				{
					if (simpleResolverEventArgs != simpleResolverEventArgs2)
					{
						throw new Exception("Should not happen: args != args2");
					}
					SimpleResolverEventArgs simpleResolverEventArgs3 = simpleResolverEventArgs;
					simpleResolverEventArgs3.Retries += 1;
					if (simpleResolverEventArgs.Retries > 1)
					{
						simpleResolverEventArgs.ResolverError = ResolverError.Timeout;
						simpleResolverEventArgs.OnCompleted(this);
					}
					else
					{
						this.SendAQuery(simpleResolverEventArgs, false);
					}
				}
			}
		}

		// Token: 0x06000267 RID: 615 RVA: 0x000095A8 File Offset: 0x000077A8
		private void OnReceive(IAsyncResult ares)
		{
			if (this.disposed)
			{
				return;
			}
			int num = 0;
			EndPoint remoteEndPoint = this.client.RemoteEndPoint;
			try
			{
				num = this.client.EndReceive(ares);
			}
			catch (Exception ex)
			{
				Console.Error.WriteLine(ex);
			}
			this.BeginReceive();
			byte[] array = (byte[])ares.AsyncState;
			if (num > 12)
			{
				DnsResponse dnsResponse = new DnsResponse(array, num);
				int id = (int)dnsResponse.Header.ID;
				SimpleResolverEventArgs simpleResolverEventArgs = null;
				Dictionary<int, SimpleResolverEventArgs> dictionary = this.queries;
				lock (dictionary)
				{
					if (this.queries.TryGetValue(id, out simpleResolverEventArgs))
					{
						this.queries.Remove(id);
					}
				}
				if (simpleResolverEventArgs != null)
				{
					Timer timer = simpleResolverEventArgs.Timer;
					if (timer != null)
					{
						timer.Change(-1, -1);
					}
					try
					{
						this.ProcessResponse(simpleResolverEventArgs, dnsResponse, remoteEndPoint);
					}
					catch (Exception ex2)
					{
						simpleResolverEventArgs.ResolverError = (ResolverError)(-1);
						simpleResolverEventArgs.ErrorMessage = ex2.Message;
					}
					IPHostEntry hostEntry = simpleResolverEventArgs.HostEntry;
					if (simpleResolverEventArgs.ResolverError != ResolverError.NoError && simpleResolverEventArgs.PTRAddress != null && hostEntry != null && hostEntry.HostName != null)
					{
						simpleResolverEventArgs.PTRAddress = null;
						this.SendAQuery(simpleResolverEventArgs, hostEntry.HostName, true);
						simpleResolverEventArgs.Timer.Change(5000, -1);
					}
					else
					{
						simpleResolverEventArgs.OnCompleted(this);
					}
				}
			}
			this.FreeBuffer(array);
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00009730 File Offset: 0x00007930
		private void ProcessResponse(SimpleResolverEventArgs args, DnsResponse response, EndPoint server_ep)
		{
			DnsRCode rcode = response.Header.RCode;
			if (rcode != DnsRCode.NoError)
			{
				if (args.PTRAddress != null)
				{
					return;
				}
				args.ResolverError = (ResolverError)rcode;
				return;
			}
			else
			{
				if (((IPEndPoint)server_ep).Port != 53)
				{
					args.ResolverError = ResolverError.ResponseHeaderError;
					args.ErrorMessage = "Port";
					return;
				}
				DnsHeader header = response.Header;
				if (!header.IsQuery)
				{
					args.ResolverError = ResolverError.ResponseHeaderError;
					args.ErrorMessage = "IsQuery";
					return;
				}
				if (header.QuestionCount > 1)
				{
					args.ResolverError = ResolverError.ResponseHeaderError;
					args.ErrorMessage = "QuestionCount";
					return;
				}
				ReadOnlyCollection<DnsQuestion> questions = response.GetQuestions();
				if (questions.Count != 1)
				{
					args.ResolverError = ResolverError.ResponseHeaderError;
					args.ErrorMessage = "QuestionCount 2";
					return;
				}
				DnsQuestion dnsQuestion = questions[0];
				DnsQType type = dnsQuestion.Type;
				if (type != DnsQType.A && type != DnsQType.AAAA && type != DnsQType.PTR)
				{
					args.ResolverError = ResolverError.ResponseHeaderError;
					args.ErrorMessage = "QType " + dnsQuestion.Type.ToString();
					return;
				}
				if (dnsQuestion.Class != DnsQClass.Internet)
				{
					args.ResolverError = ResolverError.ResponseHeaderError;
					args.ErrorMessage = "QClass " + dnsQuestion.Class.ToString();
					return;
				}
				ReadOnlyCollection<DnsResourceRecord> answers = response.GetAnswers();
				if (answers.Count != 0)
				{
					List<string> list = null;
					List<IPAddress> list2 = null;
					foreach (DnsResourceRecord dnsResourceRecord in answers)
					{
						if (dnsResourceRecord.Class == DnsClass.Internet)
						{
							if (dnsResourceRecord.Type == DnsType.A || dnsResourceRecord.Type == DnsType.AAAA)
							{
								if (list2 == null)
								{
									list2 = new List<IPAddress>();
								}
								list2.Add(((DnsResourceRecordIPAddress)dnsResourceRecord).Address);
							}
							else if (dnsResourceRecord.Type == DnsType.CNAME)
							{
								if (list == null)
								{
									list = new List<string>();
								}
								list.Add(((DnsResourceRecordCName)dnsResourceRecord).CName);
							}
							else if (dnsResourceRecord.Type == DnsType.PTR)
							{
								args.HostEntry.HostName = ((DnsResourceRecordPTR)dnsResourceRecord).DName;
								args.HostEntry.Aliases = ((list == null) ? SimpleResolver.EmptyStrings : list.ToArray());
								args.HostEntry.AddressList = SimpleResolver.EmptyAddresses;
								return;
							}
						}
					}
					IPHostEntry iphostEntry = args.HostEntry ?? new IPHostEntry();
					if (iphostEntry.HostName == null && list != null && list.Count > 0)
					{
						iphostEntry.HostName = list[0];
						list.RemoveAt(0);
					}
					iphostEntry.Aliases = ((list == null) ? SimpleResolver.EmptyStrings : list.ToArray());
					iphostEntry.AddressList = ((list2 == null) ? SimpleResolver.EmptyAddresses : list2.ToArray());
					args.HostEntry = iphostEntry;
					if ((dnsQuestion.Type == DnsQType.A || dnsQuestion.Type == DnsQType.AAAA) && iphostEntry.AddressList == SimpleResolver.EmptyAddresses)
					{
						args.ResolverError = ResolverError.NameError;
						args.ErrorMessage = "No addresses in response";
						return;
					}
					if (dnsQuestion.Type == DnsQType.PTR && iphostEntry.HostName == null)
					{
						args.ResolverError = ResolverError.NameError;
						args.ErrorMessage = "No PTR in response";
					}
					return;
				}
				if (args.PTRAddress != null)
				{
					return;
				}
				args.ResolverError = ResolverError.NameError;
				args.ErrorMessage = "NoAnswers";
				return;
			}
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00009A6C File Offset: 0x00007C6C
		private void InitFromSystem()
		{
			List<IPEndPoint> list = new List<IPEndPoint>();
			foreach (NetworkInterface networkInterface in NetworkInterface.GetAllNetworkInterfaces())
			{
				if (NetworkInterfaceType.Loopback != networkInterface.NetworkInterfaceType)
				{
					foreach (IPAddress ipaddress in networkInterface.GetIPProperties().DnsAddresses)
					{
						if (AddressFamily.InterNetworkV6 != ipaddress.AddressFamily)
						{
							IPEndPoint ipendPoint = new IPEndPoint(ipaddress, 53);
							if (!list.Contains(ipendPoint))
							{
								list.Add(ipendPoint);
							}
						}
					}
				}
			}
			this.endpoints = list.ToArray();
		}

		// Token: 0x040002C8 RID: 712
		private static string[] EmptyStrings = new string[0];

		// Token: 0x040002C9 RID: 713
		private static IPAddress[] EmptyAddresses = new IPAddress[0];

		// Token: 0x040002CA RID: 714
		private IPEndPoint[] endpoints;

		// Token: 0x040002CB RID: 715
		private Socket client;

		// Token: 0x040002CC RID: 716
		private Dictionary<int, SimpleResolverEventArgs> queries;

		// Token: 0x040002CD RID: 717
		private AsyncCallback receive_cb;

		// Token: 0x040002CE RID: 718
		private TimerCallback timeout_cb;

		// Token: 0x040002CF RID: 719
		private bool disposed;
	}
}
