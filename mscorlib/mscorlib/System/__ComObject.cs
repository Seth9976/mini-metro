using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Mono.Interop;

namespace System
{
	// Token: 0x020001F3 RID: 499
	[StructLayout(0)]
	internal class __ComObject : MarshalByRefObject
	{
		// Token: 0x060012B2 RID: 4786
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern __ComObject CreateRCW(Type t);

		// Token: 0x060012B3 RID: 4787
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void ReleaseInterfaces();

		// Token: 0x060012B4 RID: 4788 RVA: 0x0004CDBC File Offset: 0x0004AFBC
		~__ComObject()
		{
			if (this.hash_table != IntPtr.Zero)
			{
				if (this.synchronization_context != null)
				{
					this.synchronization_context.Post(delegate(object state)
					{
						this.ReleaseInterfaces();
					}, this);
				}
				else
				{
					this.ReleaseInterfaces();
				}
			}
			this.proxy = null;
		}

		// Token: 0x060012B5 RID: 4789 RVA: 0x0004CE24 File Offset: 0x0004B024
		public __ComObject()
		{
			this.Initialize(base.GetType());
		}

		// Token: 0x060012B6 RID: 4790 RVA: 0x0004CE38 File Offset: 0x0004B038
		internal __ComObject(Type t)
		{
			this.Initialize(t);
		}

		// Token: 0x060012B7 RID: 4791 RVA: 0x0004CE48 File Offset: 0x0004B048
		internal __ComObject(IntPtr pItf, ComInteropProxy p)
		{
			this.proxy = p;
			this.InitializeApartmentDetails();
			Guid iid_IUnknown = __ComObject.IID_IUnknown;
			Marshal.ThrowExceptionForHR(Marshal.QueryInterface(pItf, ref iid_IUnknown, out this.iunknown));
		}

		// Token: 0x060012B8 RID: 4792 RVA: 0x0004CE81 File Offset: 0x0004B081
		internal void Initialize(IntPtr pUnk, ComInteropProxy p)
		{
			this.proxy = p;
			this.InitializeApartmentDetails();
			this.iunknown = pUnk;
		}

		// Token: 0x060012B9 RID: 4793 RVA: 0x0004CE97 File Offset: 0x0004B097
		internal void Initialize(Type t)
		{
			this.InitializeApartmentDetails();
			if (this.iunknown != IntPtr.Zero)
			{
				return;
			}
			this.iunknown = __ComObject.CreateIUnknown(t);
		}

		// Token: 0x060012BA RID: 4794 RVA: 0x0004CEC0 File Offset: 0x0004B0C0
		internal static IntPtr CreateIUnknown(Type t)
		{
			RuntimeHelpers.RunClassConstructor(t.TypeHandle);
			ObjectCreationDelegate objectCreationCallback = ExtensibleClassFactory.GetObjectCreationCallback(t);
			IntPtr intPtr;
			if (objectCreationCallback != null)
			{
				intPtr = objectCreationCallback(IntPtr.Zero);
				if (intPtr == IntPtr.Zero)
				{
					throw new COMException(string.Format("ObjectCreationDelegate for type {0} failed to return a valid COM object", t));
				}
			}
			else
			{
				Marshal.ThrowExceptionForHR(__ComObject.CoCreateInstance(__ComObject.GetCLSID(t), IntPtr.Zero, 21U, __ComObject.IID_IUnknown, out intPtr));
			}
			return intPtr;
		}

		// Token: 0x060012BB RID: 4795 RVA: 0x0004CF2C File Offset: 0x0004B12C
		private void InitializeApartmentDetails()
		{
			if (Thread.CurrentThread.GetApartmentState() != ApartmentState.STA)
			{
				return;
			}
			this.synchronization_context = SynchronizationContext.Current;
			if (this.synchronization_context != null && this.synchronization_context.GetType() == typeof(SynchronizationContext))
			{
				this.synchronization_context = null;
			}
		}

		// Token: 0x060012BC RID: 4796 RVA: 0x0004CF7C File Offset: 0x0004B17C
		private static Guid GetCLSID(Type t)
		{
			if (t.IsImport)
			{
				return t.GUID;
			}
			Type type = t.BaseType;
			while (type != typeof(object))
			{
				if (type.IsImport)
				{
					return type.GUID;
				}
				type = type.BaseType;
			}
			throw new COMException("Could not find base COM type for type " + t.ToString());
		}

		// Token: 0x060012BD RID: 4797
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern IntPtr GetInterfaceInternal(Type t, bool throwException);

		// Token: 0x060012BE RID: 4798 RVA: 0x0004CFDE File Offset: 0x0004B1DE
		internal IntPtr GetInterface(Type t, bool throwException)
		{
			this.CheckIUnknown();
			return this.GetInterfaceInternal(t, throwException);
		}

		// Token: 0x060012BF RID: 4799 RVA: 0x0004CFEE File Offset: 0x0004B1EE
		internal IntPtr GetInterface(Type t)
		{
			return this.GetInterface(t, true);
		}

		// Token: 0x060012C0 RID: 4800 RVA: 0x0004CFF8 File Offset: 0x0004B1F8
		private void CheckIUnknown()
		{
			if (this.iunknown == IntPtr.Zero)
			{
				throw new InvalidComObjectException("COM object that has been separated from its underlying RCW cannot be used.");
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x060012C1 RID: 4801 RVA: 0x0004D017 File Offset: 0x0004B217
		internal IntPtr IUnknown
		{
			get
			{
				if (this.iunknown == IntPtr.Zero)
				{
					throw new InvalidComObjectException("COM object that has been separated from its underlying RCW cannot be used.");
				}
				return this.iunknown;
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x060012C2 RID: 4802 RVA: 0x0004D03C File Offset: 0x0004B23C
		internal IntPtr IDispatch
		{
			get
			{
				IntPtr @interface = this.GetInterface(typeof(IDispatch));
				if (@interface == IntPtr.Zero)
				{
					throw new InvalidComObjectException("COM object that has been separated from its underlying RCW cannot be used.");
				}
				return @interface;
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x060012C3 RID: 4803 RVA: 0x0004D066 File Offset: 0x0004B266
		internal static Guid IID_IUnknown
		{
			get
			{
				return new Guid("00000000-0000-0000-C000-000000000046");
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060012C4 RID: 4804 RVA: 0x0004D072 File Offset: 0x0004B272
		internal static Guid IID_IDispatch
		{
			get
			{
				return new Guid("00020400-0000-0000-C000-000000000046");
			}
		}

		// Token: 0x060012C5 RID: 4805 RVA: 0x0004D080 File Offset: 0x0004B280
		public override bool Equals(object obj)
		{
			this.CheckIUnknown();
			if (obj == null)
			{
				return false;
			}
			__ComObject _ComObject = obj as __ComObject;
			return _ComObject != null && this.iunknown == _ComObject.IUnknown;
		}

		// Token: 0x060012C6 RID: 4806 RVA: 0x0004D0B5 File Offset: 0x0004B2B5
		public override int GetHashCode()
		{
			this.CheckIUnknown();
			return this.iunknown.ToInt32();
		}

		// Token: 0x060012C7 RID: 4807
		[DllImport("ole32.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true)]
		private static extern int CoCreateInstance([MarshalAs(UnmanagedType.LPStruct)] [In] Guid rclsid, IntPtr pUnkOuter, uint dwClsContext, [MarshalAs(UnmanagedType.LPStruct)] [In] Guid riid, out IntPtr pUnk);

		// Token: 0x040009CD RID: 2509
		private IntPtr iunknown;

		// Token: 0x040009CE RID: 2510
		private IntPtr hash_table;

		// Token: 0x040009CF RID: 2511
		private SynchronizationContext synchronization_context;

		// Token: 0x040009D0 RID: 2512
		private ComInteropProxy proxy;
	}
}
