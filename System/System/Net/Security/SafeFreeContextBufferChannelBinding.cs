using System;
using System.Runtime.InteropServices;
using System.Security.Authentication.ExtendedProtection;

namespace System.Net.Security
{
	// Token: 0x020005F8 RID: 1528
	internal abstract class SafeFreeContextBufferChannelBinding : ChannelBinding
	{
		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x060028B3 RID: 10419 RVA: 0x000A1280 File Offset: 0x0009F480
		public override int Size
		{
			get
			{
				return this._size;
			}
		}

		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x060028B4 RID: 10420 RVA: 0x000A1288 File Offset: 0x0009F488
		public override bool IsInvalid
		{
			get
			{
				return this.handle == new IntPtr(0) || this.handle == new IntPtr(-1);
			}
		}

		// Token: 0x060028B5 RID: 10421 RVA: 0x000A0EEF File Offset: 0x0009F0EF
		internal void Set(IntPtr value)
		{
			this.handle = value;
		}

		// Token: 0x060028B6 RID: 10422 RVA: 0x000A12B0 File Offset: 0x0009F4B0
		internal static SafeFreeContextBufferChannelBinding CreateEmptyHandle()
		{
			return new SafeFreeContextBufferChannelBinding_SECURITY();
		}

		// Token: 0x060028B7 RID: 10423 RVA: 0x000A12B8 File Offset: 0x0009F4B8
		public unsafe static int QueryContextChannelBinding(SafeDeleteContext phContext, global::Interop.SspiCli.ContextAttribute contextAttribute, SecPkgContext_Bindings* buffer, SafeFreeContextBufferChannelBinding refHandle)
		{
			int num = -2146893055;
			if (contextAttribute != global::Interop.SspiCli.ContextAttribute.SECPKG_ATTR_ENDPOINT_BINDINGS && contextAttribute != global::Interop.SspiCli.ContextAttribute.SECPKG_ATTR_UNIQUE_BINDINGS)
			{
				return num;
			}
			try
			{
				bool flag = false;
				phContext.DangerousAddRef(ref flag);
				num = global::Interop.SspiCli.QueryContextAttributesW(ref phContext._handle, contextAttribute, (void*)buffer);
			}
			finally
			{
				phContext.DangerousRelease();
			}
			if (num == 0 && refHandle != null)
			{
				refHandle.Set(buffer->Bindings);
				refHandle._size = buffer->BindingsLength;
			}
			if (num != 0 && refHandle != null)
			{
				refHandle.SetHandleAsInvalid();
			}
			return num;
		}

		// Token: 0x060028B8 RID: 10424 RVA: 0x000A1334 File Offset: 0x0009F534
		public override string ToString()
		{
			if (this.IsInvalid)
			{
				return null;
			}
			byte[] array = new byte[this._size];
			Marshal.Copy(this.handle, array, 0, array.Length);
			return BitConverter.ToString(array).Replace('-', ' ');
		}

		// Token: 0x04001ADF RID: 6879
		private int _size;
	}
}
