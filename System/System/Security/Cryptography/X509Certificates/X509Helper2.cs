using System;
using System.IO;
using Mono.Btls;
using Mono.Security.X509;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x0200021A RID: 538
	internal static class X509Helper2
	{
		// Token: 0x06000D0C RID: 3340 RVA: 0x0003D8F4 File Offset: 0x0003BAF4
		[MonoTODO("Investigate replacement; see comments in source.")]
		internal static X509Certificate GetMonoCertificate(X509Certificate2 certificate)
		{
			X509Certificate2ImplMono x509Certificate2ImplMono = certificate.Impl as X509Certificate2ImplMono;
			if (x509Certificate2ImplMono != null)
			{
				return x509Certificate2ImplMono.MonoCertificate;
			}
			return new X509Certificate(certificate.RawData);
		}

		// Token: 0x06000D0D RID: 3341 RVA: 0x0003D922 File Offset: 0x0003BB22
		internal static X509ChainImpl CreateChainImpl(bool useMachineContext)
		{
			return new X509ChainImplMono(useMachineContext);
		}

		// Token: 0x06000D0E RID: 3342 RVA: 0x0003D92A File Offset: 0x0003BB2A
		public static bool IsValid(X509ChainImpl impl)
		{
			return impl != null && impl.IsValid;
		}

		// Token: 0x06000D0F RID: 3343 RVA: 0x0003D937 File Offset: 0x0003BB37
		internal static void ThrowIfContextInvalid(X509ChainImpl impl)
		{
			if (!X509Helper2.IsValid(impl))
			{
				throw X509Helper2.GetInvalidChainContextException();
			}
		}

		// Token: 0x06000D10 RID: 3344 RVA: 0x0003D947 File Offset: 0x0003BB47
		internal static Exception GetInvalidChainContextException()
		{
			return new CryptographicException(global::Locale.GetText("Chain instance is empty."));
		}

		// Token: 0x06000D11 RID: 3345 RVA: 0x0003D958 File Offset: 0x0003BB58
		[Obsolete("This is only used by Mono.Security's X509Store and will be replaced shortly.")]
		internal static long GetSubjectNameHash(X509Certificate certificate)
		{
			X509Helper.ThrowIfContextInvalid(certificate.Impl);
			long hash;
			using (MonoBtlsX509 nativeInstance = X509Helper2.GetNativeInstance(certificate.Impl))
			{
				using (MonoBtlsX509Name subjectName = nativeInstance.GetSubjectName())
				{
					hash = subjectName.GetHash();
				}
			}
			return hash;
		}

		// Token: 0x06000D12 RID: 3346 RVA: 0x0003D9C0 File Offset: 0x0003BBC0
		[Obsolete("This is only used by Mono.Security's X509Store and will be replaced shortly.")]
		internal static void ExportAsPEM(X509Certificate certificate, Stream stream, bool includeHumanReadableForm)
		{
			X509Helper.ThrowIfContextInvalid(certificate.Impl);
			using (MonoBtlsX509 nativeInstance = X509Helper2.GetNativeInstance(certificate.Impl))
			{
				using (MonoBtlsBio monoBtlsBio = MonoBtlsBio.CreateMonoStream(stream))
				{
					nativeInstance.ExportAsPEM(monoBtlsBio, includeHumanReadableForm);
				}
			}
		}

		// Token: 0x06000D13 RID: 3347 RVA: 0x0003DA28 File Offset: 0x0003BC28
		private static MonoBtlsX509 GetNativeInstance(X509CertificateImpl impl)
		{
			X509Helper.ThrowIfContextInvalid(impl);
			X509CertificateImplBtls x509CertificateImplBtls = impl as X509CertificateImplBtls;
			if (x509CertificateImplBtls != null)
			{
				return x509CertificateImplBtls.X509.Copy();
			}
			return MonoBtlsX509.LoadFromData(impl.RawData, MonoBtlsX509Format.DER);
		}
	}
}
