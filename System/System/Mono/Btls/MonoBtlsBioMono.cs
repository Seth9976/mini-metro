using System;
using System.IO;
using System.Runtime.InteropServices;
using Mono.Util;

namespace Mono.Btls
{
	// Token: 0x020000AB RID: 171
	internal class MonoBtlsBioMono : MonoBtlsBio
	{
		// Token: 0x06000294 RID: 660 RVA: 0x0000A030 File Offset: 0x00008230
		public MonoBtlsBioMono(IMonoBtlsBioMono backend)
			: base(new MonoBtlsBio.BoringBioHandle(MonoBtlsBioMono.mono_btls_bio_mono_new()))
		{
			this.backend = backend;
			this.handle = GCHandle.Alloc(this);
			this.instance = GCHandle.ToIntPtr(this.handle);
			this.readFunc = new MonoBtlsBioMono.BioReadFunc(MonoBtlsBioMono.OnRead);
			this.writeFunc = new MonoBtlsBioMono.BioWriteFunc(MonoBtlsBioMono.OnWrite);
			this.controlFunc = new MonoBtlsBioMono.BioControlFunc(MonoBtlsBioMono.Control);
			this.readFuncPtr = Marshal.GetFunctionPointerForDelegate<MonoBtlsBioMono.BioReadFunc>(this.readFunc);
			this.writeFuncPtr = Marshal.GetFunctionPointerForDelegate<MonoBtlsBioMono.BioWriteFunc>(this.writeFunc);
			this.controlFuncPtr = Marshal.GetFunctionPointerForDelegate<MonoBtlsBioMono.BioControlFunc>(this.controlFunc);
			MonoBtlsBioMono.mono_btls_bio_mono_initialize(base.Handle.DangerousGetHandle(), this.instance, this.readFuncPtr, this.writeFuncPtr, this.controlFuncPtr);
		}

		// Token: 0x06000295 RID: 661 RVA: 0x0000A102 File Offset: 0x00008302
		public static MonoBtlsBioMono CreateStream(Stream stream, bool ownsStream)
		{
			return new MonoBtlsBioMono(new MonoBtlsBioMono.StreamBackend(stream, ownsStream));
		}

		// Token: 0x06000296 RID: 662
		[DllImport("libmono-btls-shared")]
		private static extern IntPtr mono_btls_bio_mono_new();

		// Token: 0x06000297 RID: 663
		[DllImport("libmono-btls-shared")]
		private static extern void mono_btls_bio_mono_initialize(IntPtr handle, IntPtr instance, IntPtr readFunc, IntPtr writeFunc, IntPtr controlFunc);

		// Token: 0x06000298 RID: 664 RVA: 0x0000A110 File Offset: 0x00008310
		private long Control(MonoBtlsBioMono.ControlCommand command, long arg)
		{
			if (command == MonoBtlsBioMono.ControlCommand.Flush)
			{
				this.backend.Flush();
				return 1L;
			}
			throw new NotImplementedException();
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0000A12C File Offset: 0x0000832C
		private int OnRead(IntPtr data, int dataLength, out int wantMore)
		{
			byte[] array = new byte[dataLength];
			bool flag;
			int num = this.backend.Read(array, 0, dataLength, out flag);
			wantMore = (flag ? 1 : 0);
			if (num <= 0)
			{
				return num;
			}
			Marshal.Copy(array, 0, data, num);
			return num;
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0000A16C File Offset: 0x0000836C
		[MonoPInvokeCallback(typeof(MonoBtlsBioMono.BioReadFunc))]
		private static int OnRead(IntPtr instance, IntPtr data, int dataLength, out int wantMore)
		{
			MonoBtlsBioMono monoBtlsBioMono = (MonoBtlsBioMono)GCHandle.FromIntPtr(instance).Target;
			int num;
			try
			{
				num = monoBtlsBioMono.OnRead(data, dataLength, out wantMore);
			}
			catch (Exception ex)
			{
				monoBtlsBioMono.SetException(ex);
				wantMore = 0;
				num = -1;
			}
			return num;
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0000A1BC File Offset: 0x000083BC
		private int OnWrite(IntPtr data, int dataLength)
		{
			byte[] array = new byte[dataLength];
			Marshal.Copy(data, array, 0, dataLength);
			if (!this.backend.Write(array, 0, dataLength))
			{
				return -1;
			}
			return dataLength;
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0000A1EC File Offset: 0x000083EC
		[MonoPInvokeCallback(typeof(MonoBtlsBioMono.BioWriteFunc))]
		private static int OnWrite(IntPtr instance, IntPtr data, int dataLength)
		{
			MonoBtlsBioMono monoBtlsBioMono = (MonoBtlsBioMono)GCHandle.FromIntPtr(instance).Target;
			int num;
			try
			{
				num = monoBtlsBioMono.OnWrite(data, dataLength);
			}
			catch (Exception ex)
			{
				monoBtlsBioMono.SetException(ex);
				num = -1;
			}
			return num;
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0000A238 File Offset: 0x00008438
		[MonoPInvokeCallback(typeof(MonoBtlsBioMono.BioControlFunc))]
		private static long Control(IntPtr instance, MonoBtlsBioMono.ControlCommand command, long arg)
		{
			MonoBtlsBioMono monoBtlsBioMono = (MonoBtlsBioMono)GCHandle.FromIntPtr(instance).Target;
			long num;
			try
			{
				num = monoBtlsBioMono.Control(command, arg);
			}
			catch (Exception ex)
			{
				monoBtlsBioMono.SetException(ex);
				num = -1L;
			}
			return num;
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0000A284 File Offset: 0x00008484
		protected override void Close()
		{
			try
			{
				if (this.backend != null)
				{
					this.backend.Close();
					this.backend = null;
				}
				if (this.handle.IsAllocated)
				{
					this.handle.Free();
				}
			}
			finally
			{
				base.Close();
			}
		}

		// Token: 0x040002DF RID: 735
		private GCHandle handle;

		// Token: 0x040002E0 RID: 736
		private IntPtr instance;

		// Token: 0x040002E1 RID: 737
		private MonoBtlsBioMono.BioReadFunc readFunc;

		// Token: 0x040002E2 RID: 738
		private MonoBtlsBioMono.BioWriteFunc writeFunc;

		// Token: 0x040002E3 RID: 739
		private MonoBtlsBioMono.BioControlFunc controlFunc;

		// Token: 0x040002E4 RID: 740
		private IntPtr readFuncPtr;

		// Token: 0x040002E5 RID: 741
		private IntPtr writeFuncPtr;

		// Token: 0x040002E6 RID: 742
		private IntPtr controlFuncPtr;

		// Token: 0x040002E7 RID: 743
		private IMonoBtlsBioMono backend;

		// Token: 0x020000AC RID: 172
		private enum ControlCommand
		{
			// Token: 0x040002E9 RID: 745
			Flush = 1
		}

		// Token: 0x020000AD RID: 173
		// (Invoke) Token: 0x060002A0 RID: 672
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate int BioReadFunc(IntPtr bio, IntPtr data, int dataLength, out int wantMore);

		// Token: 0x020000AE RID: 174
		// (Invoke) Token: 0x060002A2 RID: 674
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate int BioWriteFunc(IntPtr bio, IntPtr data, int dataLength);

		// Token: 0x020000AF RID: 175
		// (Invoke) Token: 0x060002A4 RID: 676
		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate long BioControlFunc(IntPtr bio, MonoBtlsBioMono.ControlCommand command, long arg);

		// Token: 0x020000B0 RID: 176
		private class StreamBackend : IMonoBtlsBioMono
		{
			// Token: 0x060002A5 RID: 677 RVA: 0x0000A2DC File Offset: 0x000084DC
			public StreamBackend(Stream stream, bool ownsStream)
			{
				this.stream = stream;
				this.ownsStream = ownsStream;
			}

			// Token: 0x060002A6 RID: 678 RVA: 0x0000A2F2 File Offset: 0x000084F2
			public int Read(byte[] buffer, int offset, int size, out bool wantMore)
			{
				wantMore = false;
				return this.stream.Read(buffer, offset, size);
			}

			// Token: 0x060002A7 RID: 679 RVA: 0x0000A306 File Offset: 0x00008506
			public bool Write(byte[] buffer, int offset, int size)
			{
				this.stream.Write(buffer, offset, size);
				return true;
			}

			// Token: 0x060002A8 RID: 680 RVA: 0x0000A317 File Offset: 0x00008517
			public void Flush()
			{
				this.stream.Flush();
			}

			// Token: 0x060002A9 RID: 681 RVA: 0x0000A324 File Offset: 0x00008524
			public void Close()
			{
				if (this.ownsStream && this.stream != null)
				{
					this.stream.Dispose();
				}
				this.stream = null;
			}

			// Token: 0x040002EA RID: 746
			private Stream stream;

			// Token: 0x040002EB RID: 747
			private bool ownsStream;
		}
	}
}
