using System;
using System.Runtime.InteropServices;
using Mono.Util;

namespace Mono.Btls
{
	// Token: 0x020000D3 RID: 211
	internal abstract class MonoBtlsX509LookupMono : MonoBtlsObject
	{
		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060003B8 RID: 952 RVA: 0x0000CDBE File Offset: 0x0000AFBE
		internal new MonoBtlsX509LookupMono.BoringX509LookupMonoHandle Handle
		{
			get
			{
				return (MonoBtlsX509LookupMono.BoringX509LookupMonoHandle)base.Handle;
			}
		}

		// Token: 0x060003B9 RID: 953
		[DllImport("libmono-btls-shared")]
		private static extern IntPtr mono_btls_x509_lookup_mono_new();

		// Token: 0x060003BA RID: 954
		[DllImport("libmono-btls-shared")]
		private static extern void mono_btls_x509_lookup_mono_init(IntPtr handle, IntPtr instance, IntPtr by_subject_func);

		// Token: 0x060003BB RID: 955
		[DllImport("libmono-btls-shared")]
		private static extern int mono_btls_x509_lookup_mono_free(IntPtr handle);

		// Token: 0x060003BC RID: 956 RVA: 0x0000CDCC File Offset: 0x0000AFCC
		internal MonoBtlsX509LookupMono()
			: base(new MonoBtlsX509LookupMono.BoringX509LookupMonoHandle(MonoBtlsX509LookupMono.mono_btls_x509_lookup_mono_new()))
		{
			this.gch = GCHandle.Alloc(this);
			this.instance = GCHandle.ToIntPtr(this.gch);
			this.bySubjectFunc = new MonoBtlsX509LookupMono.BySubjectFunc(MonoBtlsX509LookupMono.OnGetBySubject);
			this.bySubjectFuncPtr = Marshal.GetFunctionPointerForDelegate<MonoBtlsX509LookupMono.BySubjectFunc>(this.bySubjectFunc);
			MonoBtlsX509LookupMono.mono_btls_x509_lookup_mono_init(this.Handle.DangerousGetHandle(), this.instance, this.bySubjectFuncPtr);
		}

		// Token: 0x060003BD RID: 957 RVA: 0x0000CE45 File Offset: 0x0000B045
		internal void Install(MonoBtlsX509Lookup lookup)
		{
			if (this.lookup != null)
			{
				throw new InvalidOperationException();
			}
			this.lookup = lookup;
		}

		// Token: 0x060003BE RID: 958 RVA: 0x0000CE5C File Offset: 0x0000B05C
		protected void AddCertificate(MonoBtlsX509 certificate)
		{
			this.lookup.AddCertificate(certificate);
		}

		// Token: 0x060003BF RID: 959
		protected abstract MonoBtlsX509 OnGetBySubject(MonoBtlsX509Name name);

		// Token: 0x060003C0 RID: 960 RVA: 0x0000CE6C File Offset: 0x0000B06C
		[MonoPInvokeCallback(typeof(MonoBtlsX509LookupMono.BySubjectFunc))]
		private static int OnGetBySubject(IntPtr instance, IntPtr name_ptr, out IntPtr x509_ptr)
		{
			int num;
			try
			{
				MonoBtlsX509Name.BoringX509NameHandle boringX509NameHandle = null;
				try
				{
					MonoBtlsX509LookupMono monoBtlsX509LookupMono = (MonoBtlsX509LookupMono)GCHandle.FromIntPtr(instance).Target;
					boringX509NameHandle = new MonoBtlsX509Name.BoringX509NameHandle(name_ptr, false);
					MonoBtlsX509Name monoBtlsX509Name = new MonoBtlsX509Name(boringX509NameHandle);
					MonoBtlsX509 monoBtlsX = monoBtlsX509LookupMono.OnGetBySubject(monoBtlsX509Name);
					if (monoBtlsX != null)
					{
						x509_ptr = monoBtlsX.Handle.StealHandle();
						num = 1;
					}
					else
					{
						x509_ptr = IntPtr.Zero;
						num = 0;
					}
				}
				finally
				{
					if (boringX509NameHandle != null)
					{
						boringX509NameHandle.Dispose();
					}
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine("LOOKUP METHOD - GET BY SUBJECT EX: {0}", ex);
				x509_ptr = IntPtr.Zero;
				num = 0;
			}
			return num;
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x0000CF08 File Offset: 0x0000B108
		protected override void Close()
		{
			try
			{
				if (this.gch.IsAllocated)
				{
					this.gch.Free();
				}
			}
			finally
			{
				this.instance = IntPtr.Zero;
				this.bySubjectFunc = null;
				this.bySubjectFuncPtr = IntPtr.Zero;
				base.Close();
			}
		}

		// Token: 0x04000368 RID: 872
		private GCHandle gch;

		// Token: 0x04000369 RID: 873
		private IntPtr instance;

		// Token: 0x0400036A RID: 874
		private MonoBtlsX509LookupMono.BySubjectFunc bySubjectFunc;

		// Token: 0x0400036B RID: 875
		private IntPtr bySubjectFuncPtr;

		// Token: 0x0400036C RID: 876
		private MonoBtlsX509Lookup lookup;

		// Token: 0x020000D4 RID: 212
		internal class BoringX509LookupMonoHandle : MonoBtlsObject.MonoBtlsHandle
		{
			// Token: 0x060003C2 RID: 962 RVA: 0x00009F74 File Offset: 0x00008174
			public BoringX509LookupMonoHandle(IntPtr handle)
				: base(handle, true)
			{
			}

			// Token: 0x060003C3 RID: 963 RVA: 0x0000CF64 File Offset: 0x0000B164
			protected override bool ReleaseHandle()
			{
				MonoBtlsX509LookupMono.mono_btls_x509_lookup_mono_free(this.handle);
				return true;
			}
		}

		// Token: 0x020000D5 RID: 213
		// (Invoke) Token: 0x060003C5 RID: 965
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate int BySubjectFunc(IntPtr instance, IntPtr name, out IntPtr x509_ptr);
	}
}
