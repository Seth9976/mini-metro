using System;
using System.Runtime.InteropServices;

namespace System
{
	// Token: 0x020001E9 RID: 489
	[StructLayout(2)]
	internal struct Variant
	{
		// Token: 0x06001297 RID: 4759 RVA: 0x0004C388 File Offset: 0x0004A588
		public void SetValue(object obj)
		{
			this.vt = 0;
			if (obj == null)
			{
				return;
			}
			Type type = obj.GetType();
			if (type.IsEnum)
			{
				type = Enum.GetUnderlyingType(type);
			}
			if (type == typeof(sbyte))
			{
				this.vt = 16;
				this.cVal = (sbyte)obj;
				return;
			}
			if (type == typeof(byte))
			{
				this.vt = 17;
				this.bVal = (byte)obj;
				return;
			}
			if (type == typeof(short))
			{
				this.vt = 2;
				this.iVal = (short)obj;
				return;
			}
			if (type == typeof(ushort))
			{
				this.vt = 18;
				this.uiVal = (ushort)obj;
				return;
			}
			if (type == typeof(int))
			{
				this.vt = 3;
				this.lVal = (int)obj;
				return;
			}
			if (type == typeof(uint))
			{
				this.vt = 19;
				this.ulVal = (uint)obj;
				return;
			}
			if (type == typeof(long))
			{
				this.vt = 20;
				this.llVal = (long)obj;
				return;
			}
			if (type == typeof(ulong))
			{
				this.vt = 21;
				this.ullVal = (ulong)obj;
				return;
			}
			if (type == typeof(float))
			{
				this.vt = 4;
				this.fltVal = (float)obj;
				return;
			}
			if (type == typeof(double))
			{
				this.vt = 5;
				this.dblVal = (double)obj;
				return;
			}
			if (type == typeof(string))
			{
				this.vt = 8;
				this.bstrVal = Marshal.StringToBSTR((string)obj);
				return;
			}
			if (type == typeof(bool))
			{
				this.vt = 11;
				this.lVal = (((bool)obj) ? (-1) : 0);
				return;
			}
			if (type == typeof(BStrWrapper))
			{
				this.vt = 8;
				this.bstrVal = Marshal.StringToBSTR(((BStrWrapper)obj).WrappedObject);
				return;
			}
			if (type == typeof(UnknownWrapper))
			{
				this.vt = 13;
				this.pdispVal = Marshal.GetIUnknownForObject(((UnknownWrapper)obj).WrappedObject);
				return;
			}
			if (type == typeof(DispatchWrapper))
			{
				this.vt = 9;
				this.pdispVal = Marshal.GetIDispatchForObject(((DispatchWrapper)obj).WrappedObject);
				return;
			}
			try
			{
				this.pdispVal = Marshal.GetIDispatchForObject(obj);
				this.vt = 9;
				return;
			}
			catch
			{
			}
			try
			{
				this.vt = 13;
				this.pdispVal = Marshal.GetIUnknownForObject(obj);
			}
			catch (Exception ex)
			{
				throw new NotImplementedException(string.Format("Variant couldn't handle object of type {0}", obj.GetType()), ex);
			}
		}

		// Token: 0x06001298 RID: 4760 RVA: 0x0004C688 File Offset: 0x0004A888
		public static object GetValueAt(int vt, IntPtr addr)
		{
			object obj = null;
			switch (vt)
			{
			case 2:
				obj = Marshal.ReadInt16(addr);
				break;
			case 3:
				obj = Marshal.ReadInt32(addr);
				break;
			case 4:
				obj = Marshal.PtrToStructure(addr, typeof(float));
				break;
			case 5:
				obj = Marshal.PtrToStructure(addr, typeof(double));
				break;
			case 8:
				obj = Marshal.PtrToStringBSTR(Marshal.ReadIntPtr(addr));
				break;
			case 9:
			case 13:
			{
				IntPtr intPtr = Marshal.ReadIntPtr(addr);
				if (intPtr != IntPtr.Zero)
				{
					obj = Marshal.GetObjectForIUnknown(intPtr);
				}
				break;
			}
			case 11:
				obj = Marshal.ReadInt16(addr) != 0;
				break;
			case 16:
				obj = (sbyte)Marshal.ReadByte(addr);
				break;
			case 17:
				obj = Marshal.ReadByte(addr);
				break;
			case 18:
				obj = (ushort)Marshal.ReadInt16(addr);
				break;
			case 19:
				obj = (uint)Marshal.ReadInt32(addr);
				break;
			case 20:
				obj = Marshal.ReadInt64(addr);
				break;
			case 21:
				obj = (ulong)Marshal.ReadInt64(addr);
				break;
			}
			return obj;
		}

		// Token: 0x06001299 RID: 4761 RVA: 0x0004C7D8 File Offset: 0x0004A9D8
		public object GetValue()
		{
			object obj = null;
			switch (this.vt)
			{
			case 2:
				return this.iVal;
			case 3:
				return this.lVal;
			case 4:
				return this.fltVal;
			case 5:
				return this.dblVal;
			case 8:
				return Marshal.PtrToStringBSTR(this.bstrVal);
			case 9:
			case 13:
				if (this.pdispVal != IntPtr.Zero)
				{
					return Marshal.GetObjectForIUnknown(this.pdispVal);
				}
				return obj;
			case 11:
				return this.boolVal != 0;
			case 16:
				return this.cVal;
			case 17:
				return this.bVal;
			case 18:
				return this.uiVal;
			case 19:
				return this.ulVal;
			case 20:
				return this.llVal;
			case 21:
				return this.ullVal;
			}
			if ((this.vt & 16384) == 16384 && this.pdispVal != IntPtr.Zero)
			{
				obj = Variant.GetValueAt((int)(this.vt & -16385), this.pdispVal);
			}
			return obj;
		}

		// Token: 0x0600129A RID: 4762 RVA: 0x0004C970 File Offset: 0x0004AB70
		public void Clear()
		{
			if (this.vt == 8)
			{
				Marshal.FreeBSTR(this.bstrVal);
				return;
			}
			if ((this.vt == 9 || this.vt == 13) && this.pdispVal != IntPtr.Zero)
			{
				Marshal.Release(this.pdispVal);
			}
		}

		// Token: 0x04000998 RID: 2456
		[FieldOffset(0)]
		public short vt;

		// Token: 0x04000999 RID: 2457
		[FieldOffset(2)]
		public ushort wReserved1;

		// Token: 0x0400099A RID: 2458
		[FieldOffset(4)]
		public ushort wReserved2;

		// Token: 0x0400099B RID: 2459
		[FieldOffset(6)]
		public ushort wReserved3;

		// Token: 0x0400099C RID: 2460
		[FieldOffset(8)]
		public long llVal;

		// Token: 0x0400099D RID: 2461
		[FieldOffset(8)]
		public int lVal;

		// Token: 0x0400099E RID: 2462
		[FieldOffset(8)]
		public byte bVal;

		// Token: 0x0400099F RID: 2463
		[FieldOffset(8)]
		public short iVal;

		// Token: 0x040009A0 RID: 2464
		[FieldOffset(8)]
		public float fltVal;

		// Token: 0x040009A1 RID: 2465
		[FieldOffset(8)]
		public double dblVal;

		// Token: 0x040009A2 RID: 2466
		[FieldOffset(8)]
		public short boolVal;

		// Token: 0x040009A3 RID: 2467
		[FieldOffset(8)]
		public IntPtr bstrVal;

		// Token: 0x040009A4 RID: 2468
		[FieldOffset(8)]
		public sbyte cVal;

		// Token: 0x040009A5 RID: 2469
		[FieldOffset(8)]
		public ushort uiVal;

		// Token: 0x040009A6 RID: 2470
		[FieldOffset(8)]
		public uint ulVal;

		// Token: 0x040009A7 RID: 2471
		[FieldOffset(8)]
		public ulong ullVal;

		// Token: 0x040009A8 RID: 2472
		[FieldOffset(8)]
		public int intVal;

		// Token: 0x040009A9 RID: 2473
		[FieldOffset(8)]
		public uint uintVal;

		// Token: 0x040009AA RID: 2474
		[FieldOffset(8)]
		public IntPtr pdispVal;

		// Token: 0x040009AB RID: 2475
		[FieldOffset(8)]
		public BRECORD bRecord;
	}
}
