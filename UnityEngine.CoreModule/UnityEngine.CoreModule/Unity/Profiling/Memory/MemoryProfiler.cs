using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace Unity.Profiling.Memory
{
	// Token: 0x0200002C RID: 44
	[NativeHeader("Modules/Profiler/Runtime/MemorySnapshotManager.h")]
	public static class MemoryProfiler
	{
		// Token: 0x06000060 RID: 96 RVA: 0x000026F8 File Offset: 0x000008F8
		[RequiredByNativeCode]
		private unsafe static byte[] PrepareMetadata()
		{
			bool flag = MemoryProfiler.CreatingMetadata == null;
			byte[] array;
			if (flag)
			{
				array = new byte[0];
			}
			else
			{
				MemorySnapshotMetadata memorySnapshotMetadata = new MemorySnapshotMetadata();
				memorySnapshotMetadata.Description = string.Empty;
				MemoryProfiler.CreatingMetadata(memorySnapshotMetadata);
				bool flag2 = memorySnapshotMetadata.Description == null;
				if (flag2)
				{
					memorySnapshotMetadata.Description = "";
				}
				int num = 2 * memorySnapshotMetadata.Description.Length;
				int num2 = ((memorySnapshotMetadata.Data == null) ? 0 : memorySnapshotMetadata.Data.Length);
				int num3 = num + num2 + 12;
				byte[] array2 = new byte[num3];
				int num4 = 0;
				num4 = MemoryProfiler.WriteIntToByteArray(array2, num4, memorySnapshotMetadata.Description.Length);
				num4 = MemoryProfiler.WriteStringToByteArray(array2, num4, memorySnapshotMetadata.Description);
				num4 = MemoryProfiler.WriteIntToByteArray(array2, num4, num2);
				byte[] array3;
				byte* ptr;
				if ((array3 = memorySnapshotMetadata.Data) == null || array3.Length == 0)
				{
					ptr = null;
				}
				else
				{
					ptr = &array3[0];
				}
				byte[] array4;
				byte* ptr2;
				if ((array4 = array2) == null || array4.Length == 0)
				{
					ptr2 = null;
				}
				else
				{
					ptr2 = &array4[0];
				}
				byte* ptr3 = ptr2 + num4;
				UnsafeUtility.MemCpy((void*)ptr3, (void*)ptr, (long)num2);
				array3 = null;
				array4 = null;
				array = array2;
			}
			return array;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00002828 File Offset: 0x00000A28
		internal unsafe static int WriteIntToByteArray(byte[] array, int offset, int value)
		{
			byte* ptr = (byte*)(&value);
			array[offset++] = *ptr;
			array[offset++] = ptr[1];
			array[offset++] = ptr[2];
			array[offset++] = ptr[3];
			return offset;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00002870 File Offset: 0x00000A70
		internal unsafe static int WriteStringToByteArray(byte[] array, int offset, string value)
		{
			bool flag = value.Length != 0;
			if (flag)
			{
				fixed (string text = value)
				{
					char* ptr = text;
					if (ptr != null)
					{
						ptr += RuntimeHelpers.OffsetToStringData / 2;
					}
					char* ptr2 = ptr;
					char* ptr3 = ptr + value.Length;
					while (ptr2 != ptr3)
					{
						for (int i = 0; i < 2; i++)
						{
							array[offset++] = *(byte*)(ptr2 + i / 2);
						}
						ptr2++;
					}
				}
			}
			return offset;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x000028F4 File Offset: 0x00000AF4
		[RequiredByNativeCode]
		private static void FinalizeSnapshot(string path, bool result)
		{
			bool flag = MemoryProfiler.m_SnapshotFinished != null;
			if (flag)
			{
				Action<string, bool> snapshotFinished = MemoryProfiler.m_SnapshotFinished;
				MemoryProfiler.m_SnapshotFinished = null;
				snapshotFinished(path, result);
			}
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00002928 File Offset: 0x00000B28
		[RequiredByNativeCode]
		private static void SaveScreenshotToDisk(string path, bool result, IntPtr pixelsPtr, int pixelsCount, TextureFormat format, int width, int height)
		{
			bool flag = MemoryProfiler.m_SaveScreenshotToDisk != null;
			if (flag)
			{
				Action<string, bool, DebugScreenCapture> saveScreenshotToDisk = MemoryProfiler.m_SaveScreenshotToDisk;
				MemoryProfiler.m_SaveScreenshotToDisk = null;
				DebugScreenCapture debugScreenCapture = default(DebugScreenCapture);
				if (result)
				{
					NativeArray<byte> nativeArray = NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<byte>(pixelsPtr.ToPointer(), pixelsCount, Allocator.Persistent);
					debugScreenCapture.RawImageDataReference = nativeArray;
					debugScreenCapture.Height = height;
					debugScreenCapture.Width = width;
					debugScreenCapture.ImageFormat = format;
				}
				saveScreenshotToDisk(path, result, debugScreenCapture);
			}
		}

		// Token: 0x04000077 RID: 119
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private static Action<string, bool> m_SnapshotFinished;

		// Token: 0x04000078 RID: 120
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private static Action<string, bool, DebugScreenCapture> m_SaveScreenshotToDisk;

		// Token: 0x04000079 RID: 121
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static Action<MemorySnapshotMetadata> CreatingMetadata;
	}
}
