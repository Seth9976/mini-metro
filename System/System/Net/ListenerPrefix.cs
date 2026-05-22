using System;

namespace System.Net
{
	// Token: 0x02000525 RID: 1317
	internal sealed class ListenerPrefix
	{
		// Token: 0x0600235C RID: 9052 RVA: 0x0008D4EB File Offset: 0x0008B6EB
		public ListenerPrefix(string prefix)
		{
			this.original = prefix;
			this.Parse(prefix);
		}

		// Token: 0x0600235D RID: 9053 RVA: 0x0008D501 File Offset: 0x0008B701
		public override string ToString()
		{
			return this.original;
		}

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x0600235E RID: 9054 RVA: 0x0008D509 File Offset: 0x0008B709
		// (set) Token: 0x0600235F RID: 9055 RVA: 0x0008D511 File Offset: 0x0008B711
		public IPAddress[] Addresses
		{
			get
			{
				return this.addresses;
			}
			set
			{
				this.addresses = value;
			}
		}

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x06002360 RID: 9056 RVA: 0x0008D51A File Offset: 0x0008B71A
		public bool Secure
		{
			get
			{
				return this.secure;
			}
		}

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x06002361 RID: 9057 RVA: 0x0008D522 File Offset: 0x0008B722
		public string Host
		{
			get
			{
				return this.host;
			}
		}

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x06002362 RID: 9058 RVA: 0x0008D52A File Offset: 0x0008B72A
		public int Port
		{
			get
			{
				return (int)this.port;
			}
		}

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x06002363 RID: 9059 RVA: 0x0008D532 File Offset: 0x0008B732
		public string Path
		{
			get
			{
				return this.path;
			}
		}

		// Token: 0x06002364 RID: 9060 RVA: 0x0008D53C File Offset: 0x0008B73C
		public override bool Equals(object o)
		{
			ListenerPrefix listenerPrefix = o as ListenerPrefix;
			return listenerPrefix != null && this.original == listenerPrefix.original;
		}

		// Token: 0x06002365 RID: 9061 RVA: 0x0008D566 File Offset: 0x0008B766
		public override int GetHashCode()
		{
			return this.original.GetHashCode();
		}

		// Token: 0x06002366 RID: 9062 RVA: 0x0008D574 File Offset: 0x0008B774
		private void Parse(string uri)
		{
			ushort num = 80;
			if (uri.StartsWith("https://"))
			{
				num = 443;
				this.secure = true;
			}
			int length = uri.Length;
			int num2 = uri.IndexOf(':') + 3;
			if (num2 >= length)
			{
				throw new ArgumentException("No host specified.");
			}
			int num3 = uri.IndexOf(':', num2, length - num2);
			if (uri[num2] == '[')
			{
				num3 = uri.IndexOf("]:") + 1;
			}
			if (num2 == num3)
			{
				throw new ArgumentException("No host specified.");
			}
			int num4 = uri.IndexOf('/', num2, length - num2);
			if (num4 == -1)
			{
				throw new ArgumentException("No path specified.");
			}
			if (num3 > 0)
			{
				this.host = uri.Substring(num2, num3 - num2).Trim(new char[] { '[', ']' });
				this.port = ushort.Parse(uri.Substring(num3 + 1, num4 - num3 - 1));
			}
			else
			{
				this.host = uri.Substring(num2, num4 - num2).Trim(new char[] { '[', ']' });
				this.port = num;
			}
			this.path = uri.Substring(num4);
			if (this.path.Length != 1)
			{
				this.path = this.path.Substring(0, this.path.Length - 1);
			}
		}

		// Token: 0x06002367 RID: 9063 RVA: 0x0008D6C0 File Offset: 0x0008B8C0
		public static void CheckUri(string uri)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uriPrefix");
			}
			if (!uri.StartsWith("http://") && !uri.StartsWith("https://"))
			{
				throw new ArgumentException("Only 'http' and 'https' schemes are supported.");
			}
			int length = uri.Length;
			int num = uri.IndexOf(':') + 3;
			if (num >= length)
			{
				throw new ArgumentException("No host specified.");
			}
			int num2 = uri.IndexOf(':', num, length - num);
			if (uri[num] == '[')
			{
				num2 = uri.IndexOf("]:") + 1;
			}
			if (num == num2)
			{
				throw new ArgumentException("No host specified.");
			}
			int num3 = uri.IndexOf('/', num, length - num);
			if (num3 == -1)
			{
				throw new ArgumentException("No path specified.");
			}
			if (num2 > 0)
			{
				try
				{
					int num4 = int.Parse(uri.Substring(num2 + 1, num3 - num2 - 1));
					if (num4 <= 0 || num4 >= 65536)
					{
						throw new Exception();
					}
				}
				catch
				{
					throw new ArgumentException("Invalid port.");
				}
			}
			if (uri[uri.Length - 1] != '/')
			{
				throw new ArgumentException("The prefix must end with '/'");
			}
		}

		// Token: 0x0400163C RID: 5692
		private string original;

		// Token: 0x0400163D RID: 5693
		private string host;

		// Token: 0x0400163E RID: 5694
		private ushort port;

		// Token: 0x0400163F RID: 5695
		private string path;

		// Token: 0x04001640 RID: 5696
		private bool secure;

		// Token: 0x04001641 RID: 5697
		private IPAddress[] addresses;

		// Token: 0x04001642 RID: 5698
		public HttpListener Listener;
	}
}
