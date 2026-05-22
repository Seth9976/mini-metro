using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Authentication.ExtendedProtection;

namespace System.Net.Security
{
	// Token: 0x020005FC RID: 1532
	internal class SecurityBuffer
	{
		// Token: 0x060028C9 RID: 10441 RVA: 0x000A1738 File Offset: 0x0009F938
		public SecurityBuffer(byte[] data, int offset, int size, SecurityBufferType tokentype)
		{
			if (offset < 0 || offset > ((data == null) ? 0 : data.Length))
			{
				NetEventSource.Fail(this, FormattableStringFactory.Create("'offset' out of range.  [{0}]", new object[] { offset }), ".ctor");
			}
			if (size < 0 || size > ((data == null) ? 0 : (data.Length - offset)))
			{
				NetEventSource.Fail(this, FormattableStringFactory.Create("'size' out of range.  [{0}]", new object[] { size }), ".ctor");
			}
			this.offset = ((data == null || offset < 0) ? 0 : Math.Min(offset, data.Length));
			this.size = ((data == null || size < 0) ? 0 : Math.Min(size, data.Length - this.offset));
			this.type = tokentype;
			this.token = ((size == 0) ? null : data);
		}

		// Token: 0x060028CA RID: 10442 RVA: 0x000A1803 File Offset: 0x0009FA03
		public SecurityBuffer(byte[] data, SecurityBufferType tokentype)
		{
			this.size = ((data == null) ? 0 : data.Length);
			this.type = tokentype;
			this.token = ((this.size == 0) ? null : data);
		}

		// Token: 0x060028CB RID: 10443 RVA: 0x000A1834 File Offset: 0x0009FA34
		public SecurityBuffer(int size, SecurityBufferType tokentype)
		{
			if (size < 0)
			{
				NetEventSource.Fail(this, FormattableStringFactory.Create("'size' out of range.  [{0}]", new object[] { size }), ".ctor");
			}
			this.size = size;
			this.type = tokentype;
			this.token = ((size == 0) ? null : new byte[size]);
		}

		// Token: 0x060028CC RID: 10444 RVA: 0x000A188F File Offset: 0x0009FA8F
		public SecurityBuffer(ChannelBinding binding)
		{
			this.size = ((binding == null) ? 0 : binding.Size);
			this.type = SecurityBufferType.SECBUFFER_CHANNEL_BINDINGS;
			this.unmanagedToken = binding;
		}

		// Token: 0x04001AE2 RID: 6882
		public int size;

		// Token: 0x04001AE3 RID: 6883
		public SecurityBufferType type;

		// Token: 0x04001AE4 RID: 6884
		public byte[] token;

		// Token: 0x04001AE5 RID: 6885
		public SafeHandle unmanagedToken;

		// Token: 0x04001AE6 RID: 6886
		public int offset;
	}
}
