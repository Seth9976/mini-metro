using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Mono.Security.Cryptography;

namespace Mono.Btls
{
	// Token: 0x020000B4 RID: 180
	internal class MonoBtlsKey : MonoBtlsObject
	{
		// Token: 0x060002D4 RID: 724
		[DllImport("libmono-btls-shared")]
		private static extern IntPtr mono_btls_key_new();

		// Token: 0x060002D5 RID: 725
		[DllImport("libmono-btls-shared")]
		private static extern void mono_btls_key_free(IntPtr handle);

		// Token: 0x060002D6 RID: 726
		[DllImport("libmono-btls-shared")]
		private static extern IntPtr mono_btls_key_up_ref(IntPtr handle);

		// Token: 0x060002D7 RID: 727
		[DllImport("libmono-btls-shared")]
		private static extern int mono_btls_key_get_bytes(IntPtr handle, out IntPtr data, out int size, int include_private_bits);

		// Token: 0x060002D8 RID: 728
		[DllImport("libmono-btls-shared")]
		private static extern int mono_btls_key_assign_rsa_private_key(IntPtr handle, byte[] der, int der_length);

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060002D9 RID: 729 RVA: 0x0000AD97 File Offset: 0x00008F97
		internal new MonoBtlsKey.BoringKeyHandle Handle
		{
			get
			{
				return (MonoBtlsKey.BoringKeyHandle)base.Handle;
			}
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00009ED2 File Offset: 0x000080D2
		internal MonoBtlsKey(MonoBtlsKey.BoringKeyHandle handle)
			: base(handle)
		{
		}

		// Token: 0x060002DB RID: 731 RVA: 0x0000ADA4 File Offset: 0x00008FA4
		public byte[] GetBytes(bool include_private_bits)
		{
			IntPtr intPtr;
			int num2;
			int num = MonoBtlsKey.mono_btls_key_get_bytes(this.Handle.DangerousGetHandle(), out intPtr, out num2, include_private_bits ? 1 : 0);
			base.CheckError(num, "GetBytes");
			byte[] array = new byte[num2];
			Marshal.Copy(intPtr, array, 0, num2);
			base.FreeDataPtr(intPtr);
			return array;
		}

		// Token: 0x060002DC RID: 732 RVA: 0x0000ADF4 File Offset: 0x00008FF4
		public MonoBtlsKey Copy()
		{
			base.CheckThrow();
			IntPtr intPtr = MonoBtlsKey.mono_btls_key_up_ref(this.Handle.DangerousGetHandle());
			base.CheckError(intPtr != IntPtr.Zero, "Copy");
			return new MonoBtlsKey(new MonoBtlsKey.BoringKeyHandle(intPtr));
		}

		// Token: 0x060002DD RID: 733 RVA: 0x0000AE3C File Offset: 0x0000903C
		public static MonoBtlsKey CreateFromRSAPrivateKey(RSA privateKey)
		{
			byte[] array = PKCS8.PrivateKeyInfo.Encode(privateKey);
			MonoBtlsKey monoBtlsKey = new MonoBtlsKey(new MonoBtlsKey.BoringKeyHandle(MonoBtlsKey.mono_btls_key_new()));
			if (MonoBtlsKey.mono_btls_key_assign_rsa_private_key(monoBtlsKey.Handle.DangerousGetHandle(), array, array.Length) == 0)
			{
				throw new MonoBtlsException("Assigning private key failed.");
			}
			return monoBtlsKey;
		}

		// Token: 0x020000B5 RID: 181
		internal class BoringKeyHandle : MonoBtlsObject.MonoBtlsHandle
		{
			// Token: 0x060002DE RID: 734 RVA: 0x00009F74 File Offset: 0x00008174
			internal BoringKeyHandle(IntPtr handle)
				: base(handle, true)
			{
			}

			// Token: 0x060002DF RID: 735 RVA: 0x0000AE80 File Offset: 0x00009080
			protected override bool ReleaseHandle()
			{
				MonoBtlsKey.mono_btls_key_free(this.handle);
				return true;
			}
		}
	}
}
