using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;

namespace Mono.Unity
{
	// Token: 0x0200005F RID: 95
	internal class X509ChainImplUnityTls : X509ChainImpl
	{
		// Token: 0x060000E8 RID: 232 RVA: 0x00003FFC File Offset: 0x000021FC
		internal X509ChainImplUnityTls(UnityTls.unitytls_x509list_ref nativeCertificateChain, bool reverseOrder = false)
		{
			this.elements = null;
			this.ownedList = null;
			this.nativeCertificateChain = nativeCertificateChain;
			this.reverseOrder = reverseOrder;
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x0000402C File Offset: 0x0000222C
		internal unsafe X509ChainImplUnityTls(UnityTls.unitytls_x509list* ownedList, UnityTls.unitytls_errorstate* errorState, bool reverseOrder = false)
		{
			this.elements = null;
			this.ownedList = ownedList;
			this.nativeCertificateChain = UnityTls.NativeInterface.unitytls_x509list_get_ref(ownedList, errorState);
			this.reverseOrder = reverseOrder;
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060000EA RID: 234 RVA: 0x0000406B File Offset: 0x0000226B
		public override bool IsValid
		{
			get
			{
				return this.nativeCertificateChain.handle != UnityTls.NativeInterface.UNITYTLS_INVALID_HANDLE;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000EB RID: 235 RVA: 0x00004087 File Offset: 0x00002287
		internal UnityTls.unitytls_x509list_ref NativeCertificateChain
		{
			get
			{
				return this.nativeCertificateChain;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000EC RID: 236 RVA: 0x00004090 File Offset: 0x00002290
		public unsafe override X509ChainElementCollection ChainElements
		{
			get
			{
				base.ThrowIfContextInvalid();
				if (this.elements != null)
				{
					return this.elements;
				}
				this.elements = new X509ChainElementCollection();
				UnityTls.unitytls_errorstate unitytls_errorstate = UnityTls.NativeInterface.unitytls_errorstate_create();
				UnityTls.unitytls_x509_ref unitytls_x509_ref = UnityTls.NativeInterface.unitytls_x509list_get_x509(this.nativeCertificateChain, (IntPtr)0, &unitytls_errorstate);
				int num = 1;
				while (unitytls_x509_ref.handle != UnityTls.NativeInterface.UNITYTLS_INVALID_HANDLE)
				{
					IntPtr intPtr = UnityTls.NativeInterface.unitytls_x509_export_der(unitytls_x509_ref, null, (IntPtr)0, &unitytls_errorstate);
					byte[] array = new byte[(int)intPtr];
					byte[] array2;
					byte* ptr;
					if ((array2 = array) == null || array2.Length == 0)
					{
						ptr = null;
					}
					else
					{
						ptr = &array2[0];
					}
					UnityTls.NativeInterface.unitytls_x509_export_der(unitytls_x509_ref, ptr, intPtr, &unitytls_errorstate);
					array2 = null;
					this.elements.Add(new X509Certificate2(array));
					unitytls_x509_ref = UnityTls.NativeInterface.unitytls_x509list_get_x509(this.nativeCertificateChain, (IntPtr)num, &unitytls_errorstate);
					num++;
				}
				if (this.reverseOrder)
				{
					X509ChainElementCollection x509ChainElementCollection = new X509ChainElementCollection();
					for (int i = this.elements.Count - 1; i >= 0; i--)
					{
						x509ChainElementCollection.Add(this.elements[i].Certificate);
					}
					this.elements = x509ChainElementCollection;
				}
				return this.elements;
			}
		}

		// Token: 0x060000ED RID: 237 RVA: 0x000041F0 File Offset: 0x000023F0
		public override void AddStatus(X509ChainStatusFlags error)
		{
			if (this.chainStatusList == null)
			{
				this.chainStatusList = new List<X509ChainStatus>();
			}
			this.chainStatusList.Add(new X509ChainStatus(error));
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000EE RID: 238 RVA: 0x00004216 File Offset: 0x00002416
		public override X509ChainPolicy ChainPolicy
		{
			get
			{
				return this.policy;
			}
		}

		// Token: 0x060000EF RID: 239 RVA: 0x0000297A File Offset: 0x00000B7A
		public override bool Build(X509Certificate2 certificate)
		{
			return false;
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00004220 File Offset: 0x00002420
		public override void Reset()
		{
			if (this.elements != null)
			{
				this.nativeCertificateChain.handle = UnityTls.NativeInterface.UNITYTLS_INVALID_HANDLE;
				this.elements.Clear();
				this.elements = null;
			}
			if (this.ownedList != null)
			{
				UnityTls.NativeInterface.unitytls_x509list_free(this.ownedList);
				this.ownedList = null;
			}
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00004283 File Offset: 0x00002483
		protected override void Dispose(bool disposing)
		{
			this.Reset();
			base.Dispose(disposing);
		}

		// Token: 0x0400011C RID: 284
		private X509ChainElementCollection elements;

		// Token: 0x0400011D RID: 285
		private unsafe UnityTls.unitytls_x509list* ownedList;

		// Token: 0x0400011E RID: 286
		private UnityTls.unitytls_x509list_ref nativeCertificateChain;

		// Token: 0x0400011F RID: 287
		private X509ChainPolicy policy = new X509ChainPolicy();

		// Token: 0x04000120 RID: 288
		private List<X509ChainStatus> chainStatusList;

		// Token: 0x04000121 RID: 289
		private bool reverseOrder;
	}
}
