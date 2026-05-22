using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x0200000D RID: 13
	[NativeConditional("PLATFORM_ANDROID")]
	[NativeHeader("Modules/AndroidJNI/Public/AndroidJNIBindingsHelpers.h")]
	[StaticAccessor("AndroidJNIBindingsHelpers", StaticAccessorType.DoubleColon)]
	public static class AndroidJNI
	{
		// Token: 0x0600005D RID: 93
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern IntPtr FindClass(string name);

		// Token: 0x0600005E RID: 94
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern IntPtr FromReflectedMethod(IntPtr refMethod);

		// Token: 0x0600005F RID: 95
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern IntPtr ExceptionOccurred();

		// Token: 0x06000060 RID: 96
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void ExceptionClear();

		// Token: 0x06000061 RID: 97
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern IntPtr NewGlobalRef(IntPtr obj);

		// Token: 0x06000062 RID: 98
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern void QueueDeleteGlobalRef(IntPtr obj);

		// Token: 0x06000063 RID: 99
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern IntPtr NewWeakGlobalRef(IntPtr obj);

		// Token: 0x06000064 RID: 100
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void DeleteWeakGlobalRef(IntPtr obj);

		// Token: 0x06000065 RID: 101
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern IntPtr NewLocalRef(IntPtr obj);

		// Token: 0x06000066 RID: 102
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void DeleteLocalRef(IntPtr obj);

		// Token: 0x06000067 RID: 103
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern bool IsSameObject(IntPtr obj1, IntPtr obj2);

		// Token: 0x06000068 RID: 104 RVA: 0x000054E4 File Offset: 0x000036E4
		public unsafe static IntPtr NewObject(IntPtr clazz, IntPtr methodID, Span<jvalue> args)
		{
			fixed (jvalue* pinnableReference = args.GetPinnableReference())
			{
				jvalue* ptr = pinnableReference;
				return AndroidJNI.NewObjectA(clazz, methodID, ptr);
			}
		}

		// Token: 0x06000069 RID: 105
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern IntPtr NewObjectA(IntPtr clazz, IntPtr methodID, jvalue* args);

		// Token: 0x0600006A RID: 106
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern IntPtr GetObjectClass(IntPtr obj);

		// Token: 0x0600006B RID: 107
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern IntPtr GetMethodID(IntPtr clazz, string name, string sig);

		// Token: 0x0600006C RID: 108
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern IntPtr GetStaticMethodID(IntPtr clazz, string name, string sig);

		// Token: 0x0600006D RID: 109
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern IntPtr GetStaticFieldID(IntPtr clazz, string name, string sig);

		// Token: 0x0600006E RID: 110 RVA: 0x0000550C File Offset: 0x0000370C
		public static IntPtr NewString(string chars)
		{
			return AndroidJNI.NewStringFromStr(chars);
		}

		// Token: 0x0600006F RID: 111
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern IntPtr NewStringFromStr(string chars);

		// Token: 0x06000070 RID: 112
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern string GetStringChars(IntPtr str);

		// Token: 0x06000071 RID: 113 RVA: 0x00005524 File Offset: 0x00003724
		public static string CallStringMethod(IntPtr obj, IntPtr methodID, jvalue[] args)
		{
			return AndroidJNI.CallStringMethod(obj, methodID, new Span<jvalue>(args));
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00005544 File Offset: 0x00003744
		public unsafe static string CallStringMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args)
		{
			fixed (jvalue* pinnableReference = args.GetPinnableReference())
			{
				jvalue* ptr = pinnableReference;
				return AndroidJNI.CallStringMethodUnsafe(obj, methodID, ptr);
			}
		}

		// Token: 0x06000073 RID: 115
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern string CallStringMethodUnsafe(IntPtr obj, IntPtr methodID, jvalue* args);

		// Token: 0x06000074 RID: 116 RVA: 0x0000556C File Offset: 0x0000376C
		public static IntPtr CallObjectMethod(IntPtr obj, IntPtr methodID, jvalue[] args)
		{
			return AndroidJNI.CallObjectMethod(obj, methodID, new Span<jvalue>(args));
		}

		// Token: 0x06000075 RID: 117 RVA: 0x0000558C File Offset: 0x0000378C
		public unsafe static IntPtr CallObjectMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args)
		{
			fixed (jvalue* pinnableReference = args.GetPinnableReference())
			{
				jvalue* ptr = pinnableReference;
				return AndroidJNI.CallObjectMethodUnsafe(obj, methodID, ptr);
			}
		}

		// Token: 0x06000076 RID: 118
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern IntPtr CallObjectMethodUnsafe(IntPtr obj, IntPtr methodID, jvalue* args);

		// Token: 0x06000077 RID: 119 RVA: 0x000055B4 File Offset: 0x000037B4
		public unsafe static int CallIntMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args)
		{
			fixed (jvalue* pinnableReference = args.GetPinnableReference())
			{
				jvalue* ptr = pinnableReference;
				return AndroidJNI.CallIntMethodUnsafe(obj, methodID, ptr);
			}
		}

		// Token: 0x06000078 RID: 120
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern int CallIntMethodUnsafe(IntPtr obj, IntPtr methodID, jvalue* args);

		// Token: 0x06000079 RID: 121 RVA: 0x000055DC File Offset: 0x000037DC
		public unsafe static bool CallBooleanMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args)
		{
			fixed (jvalue* pinnableReference = args.GetPinnableReference())
			{
				jvalue* ptr = pinnableReference;
				return AndroidJNI.CallBooleanMethodUnsafe(obj, methodID, ptr);
			}
		}

		// Token: 0x0600007A RID: 122
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern bool CallBooleanMethodUnsafe(IntPtr obj, IntPtr methodID, jvalue* args);

		// Token: 0x0600007B RID: 123 RVA: 0x00005604 File Offset: 0x00003804
		public unsafe static short CallShortMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args)
		{
			fixed (jvalue* pinnableReference = args.GetPinnableReference())
			{
				jvalue* ptr = pinnableReference;
				return AndroidJNI.CallShortMethodUnsafe(obj, methodID, ptr);
			}
		}

		// Token: 0x0600007C RID: 124
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern short CallShortMethodUnsafe(IntPtr obj, IntPtr methodID, jvalue* args);

		// Token: 0x0600007D RID: 125 RVA: 0x0000562C File Offset: 0x0000382C
		public unsafe static sbyte CallSByteMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args)
		{
			fixed (jvalue* pinnableReference = args.GetPinnableReference())
			{
				jvalue* ptr = pinnableReference;
				return AndroidJNI.CallSByteMethodUnsafe(obj, methodID, ptr);
			}
		}

		// Token: 0x0600007E RID: 126
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern sbyte CallSByteMethodUnsafe(IntPtr obj, IntPtr methodID, jvalue* args);

		// Token: 0x0600007F RID: 127 RVA: 0x00005654 File Offset: 0x00003854
		public unsafe static char CallCharMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args)
		{
			fixed (jvalue* pinnableReference = args.GetPinnableReference())
			{
				jvalue* ptr = pinnableReference;
				return AndroidJNI.CallCharMethodUnsafe(obj, methodID, ptr);
			}
		}

		// Token: 0x06000080 RID: 128
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern char CallCharMethodUnsafe(IntPtr obj, IntPtr methodID, jvalue* args);

		// Token: 0x06000081 RID: 129 RVA: 0x0000567C File Offset: 0x0000387C
		public unsafe static float CallFloatMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args)
		{
			fixed (jvalue* pinnableReference = args.GetPinnableReference())
			{
				jvalue* ptr = pinnableReference;
				return AndroidJNI.CallFloatMethodUnsafe(obj, methodID, ptr);
			}
		}

		// Token: 0x06000082 RID: 130
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern float CallFloatMethodUnsafe(IntPtr obj, IntPtr methodID, jvalue* args);

		// Token: 0x06000083 RID: 131 RVA: 0x000056A4 File Offset: 0x000038A4
		public unsafe static double CallDoubleMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args)
		{
			fixed (jvalue* pinnableReference = args.GetPinnableReference())
			{
				jvalue* ptr = pinnableReference;
				return AndroidJNI.CallDoubleMethodUnsafe(obj, methodID, ptr);
			}
		}

		// Token: 0x06000084 RID: 132
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern double CallDoubleMethodUnsafe(IntPtr obj, IntPtr methodID, jvalue* args);

		// Token: 0x06000085 RID: 133 RVA: 0x000056CC File Offset: 0x000038CC
		public unsafe static long CallLongMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args)
		{
			fixed (jvalue* pinnableReference = args.GetPinnableReference())
			{
				jvalue* ptr = pinnableReference;
				return AndroidJNI.CallLongMethodUnsafe(obj, methodID, ptr);
			}
		}

		// Token: 0x06000086 RID: 134
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern long CallLongMethodUnsafe(IntPtr obj, IntPtr methodID, jvalue* args);

		// Token: 0x06000087 RID: 135 RVA: 0x000056F4 File Offset: 0x000038F4
		public unsafe static void CallVoidMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args)
		{
			fixed (jvalue* pinnableReference = args.GetPinnableReference())
			{
				jvalue* ptr = pinnableReference;
				AndroidJNI.CallVoidMethodUnsafe(obj, methodID, ptr);
			}
		}

		// Token: 0x06000088 RID: 136
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern void CallVoidMethodUnsafe(IntPtr obj, IntPtr methodID, jvalue* args);

		// Token: 0x06000089 RID: 137 RVA: 0x00005720 File Offset: 0x00003920
		public static string CallStaticStringMethod(IntPtr clazz, IntPtr methodID, jvalue[] args)
		{
			return AndroidJNI.CallStaticStringMethod(clazz, methodID, new Span<jvalue>(args));
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00005740 File Offset: 0x00003940
		public unsafe static string CallStaticStringMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args)
		{
			fixed (jvalue* pinnableReference = args.GetPinnableReference())
			{
				jvalue* ptr = pinnableReference;
				return AndroidJNI.CallStaticStringMethodUnsafe(clazz, methodID, ptr);
			}
		}

		// Token: 0x0600008B RID: 139
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern string CallStaticStringMethodUnsafe(IntPtr clazz, IntPtr methodID, jvalue* args);

		// Token: 0x0600008C RID: 140 RVA: 0x00005768 File Offset: 0x00003968
		public unsafe static IntPtr CallStaticObjectMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args)
		{
			fixed (jvalue* pinnableReference = args.GetPinnableReference())
			{
				jvalue* ptr = pinnableReference;
				return AndroidJNI.CallStaticObjectMethodUnsafe(clazz, methodID, ptr);
			}
		}

		// Token: 0x0600008D RID: 141
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern IntPtr CallStaticObjectMethodUnsafe(IntPtr clazz, IntPtr methodID, jvalue* args);

		// Token: 0x0600008E RID: 142 RVA: 0x00005790 File Offset: 0x00003990
		public unsafe static int CallStaticIntMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args)
		{
			fixed (jvalue* pinnableReference = args.GetPinnableReference())
			{
				jvalue* ptr = pinnableReference;
				return AndroidJNI.CallStaticIntMethodUnsafe(clazz, methodID, ptr);
			}
		}

		// Token: 0x0600008F RID: 143
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern int CallStaticIntMethodUnsafe(IntPtr clazz, IntPtr methodID, jvalue* args);

		// Token: 0x06000090 RID: 144 RVA: 0x000057B8 File Offset: 0x000039B8
		public unsafe static bool CallStaticBooleanMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args)
		{
			fixed (jvalue* pinnableReference = args.GetPinnableReference())
			{
				jvalue* ptr = pinnableReference;
				return AndroidJNI.CallStaticBooleanMethodUnsafe(clazz, methodID, ptr);
			}
		}

		// Token: 0x06000091 RID: 145
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern bool CallStaticBooleanMethodUnsafe(IntPtr clazz, IntPtr methodID, jvalue* args);

		// Token: 0x06000092 RID: 146 RVA: 0x000057E0 File Offset: 0x000039E0
		public unsafe static short CallStaticShortMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args)
		{
			fixed (jvalue* pinnableReference = args.GetPinnableReference())
			{
				jvalue* ptr = pinnableReference;
				return AndroidJNI.CallStaticShortMethodUnsafe(clazz, methodID, ptr);
			}
		}

		// Token: 0x06000093 RID: 147
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern short CallStaticShortMethodUnsafe(IntPtr clazz, IntPtr methodID, jvalue* args);

		// Token: 0x06000094 RID: 148 RVA: 0x00005808 File Offset: 0x00003A08
		public unsafe static sbyte CallStaticSByteMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args)
		{
			fixed (jvalue* pinnableReference = args.GetPinnableReference())
			{
				jvalue* ptr = pinnableReference;
				return AndroidJNI.CallStaticSByteMethodUnsafe(clazz, methodID, ptr);
			}
		}

		// Token: 0x06000095 RID: 149
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern sbyte CallStaticSByteMethodUnsafe(IntPtr clazz, IntPtr methodID, jvalue* args);

		// Token: 0x06000096 RID: 150 RVA: 0x00005830 File Offset: 0x00003A30
		public unsafe static char CallStaticCharMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args)
		{
			fixed (jvalue* pinnableReference = args.GetPinnableReference())
			{
				jvalue* ptr = pinnableReference;
				return AndroidJNI.CallStaticCharMethodUnsafe(clazz, methodID, ptr);
			}
		}

		// Token: 0x06000097 RID: 151
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern char CallStaticCharMethodUnsafe(IntPtr clazz, IntPtr methodID, jvalue* args);

		// Token: 0x06000098 RID: 152 RVA: 0x00005858 File Offset: 0x00003A58
		public unsafe static float CallStaticFloatMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args)
		{
			fixed (jvalue* pinnableReference = args.GetPinnableReference())
			{
				jvalue* ptr = pinnableReference;
				return AndroidJNI.CallStaticFloatMethodUnsafe(clazz, methodID, ptr);
			}
		}

		// Token: 0x06000099 RID: 153
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern float CallStaticFloatMethodUnsafe(IntPtr clazz, IntPtr methodID, jvalue* args);

		// Token: 0x0600009A RID: 154 RVA: 0x00005880 File Offset: 0x00003A80
		public unsafe static double CallStaticDoubleMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args)
		{
			fixed (jvalue* pinnableReference = args.GetPinnableReference())
			{
				jvalue* ptr = pinnableReference;
				return AndroidJNI.CallStaticDoubleMethodUnsafe(clazz, methodID, ptr);
			}
		}

		// Token: 0x0600009B RID: 155
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern double CallStaticDoubleMethodUnsafe(IntPtr clazz, IntPtr methodID, jvalue* args);

		// Token: 0x0600009C RID: 156 RVA: 0x000058A8 File Offset: 0x00003AA8
		public unsafe static long CallStaticLongMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args)
		{
			fixed (jvalue* pinnableReference = args.GetPinnableReference())
			{
				jvalue* ptr = pinnableReference;
				return AndroidJNI.CallStaticLongMethodUnsafe(clazz, methodID, ptr);
			}
		}

		// Token: 0x0600009D RID: 157
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern long CallStaticLongMethodUnsafe(IntPtr clazz, IntPtr methodID, jvalue* args);

		// Token: 0x0600009E RID: 158
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern IntPtr GetStaticObjectField(IntPtr clazz, IntPtr fieldID);

		// Token: 0x0600009F RID: 159
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern IntPtr ConvertToBooleanArray(bool[] array);

		// Token: 0x060000A0 RID: 160 RVA: 0x000058D0 File Offset: 0x00003AD0
		public static IntPtr ToBooleanArray(bool[] array)
		{
			return (array == null) ? IntPtr.Zero : AndroidJNI.ConvertToBooleanArray(array);
		}

		// Token: 0x060000A1 RID: 161
		[Obsolete("AndroidJNI.ToByteArray is obsolete. Use AndroidJNI.ToSByteArray method instead")]
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern IntPtr ToByteArray(byte[] array);

		// Token: 0x060000A2 RID: 162 RVA: 0x000058F4 File Offset: 0x00003AF4
		public unsafe static IntPtr ToSByteArray(sbyte[] array)
		{
			bool flag = array == null;
			IntPtr intPtr;
			if (flag)
			{
				intPtr = IntPtr.Zero;
			}
			else
			{
				sbyte* ptr;
				if (array == null || array.Length == 0)
				{
					ptr = null;
				}
				else
				{
					ptr = &array[0];
				}
				intPtr = AndroidJNI.ToSByteArray(ptr, array.Length);
			}
			return intPtr;
		}

		// Token: 0x060000A3 RID: 163
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern IntPtr ToSByteArray(sbyte* array, int length);

		// Token: 0x060000A4 RID: 164 RVA: 0x0000593C File Offset: 0x00003B3C
		public unsafe static IntPtr ToCharArray(char[] array)
		{
			bool flag = array == null;
			IntPtr intPtr;
			if (flag)
			{
				intPtr = IntPtr.Zero;
			}
			else
			{
				char* ptr;
				if (array == null || array.Length == 0)
				{
					ptr = null;
				}
				else
				{
					ptr = &array[0];
				}
				intPtr = AndroidJNI.ToCharArray(ptr, array.Length);
			}
			return intPtr;
		}

		// Token: 0x060000A5 RID: 165
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern IntPtr ToCharArray(char* array, int length);

		// Token: 0x060000A6 RID: 166 RVA: 0x00005984 File Offset: 0x00003B84
		public unsafe static IntPtr ToShortArray(short[] array)
		{
			bool flag = array == null;
			IntPtr intPtr;
			if (flag)
			{
				intPtr = IntPtr.Zero;
			}
			else
			{
				short* ptr;
				if (array == null || array.Length == 0)
				{
					ptr = null;
				}
				else
				{
					ptr = &array[0];
				}
				intPtr = AndroidJNI.ToShortArray(ptr, array.Length);
			}
			return intPtr;
		}

		// Token: 0x060000A7 RID: 167
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern IntPtr ToShortArray(short* array, int length);

		// Token: 0x060000A8 RID: 168 RVA: 0x000059CC File Offset: 0x00003BCC
		public unsafe static IntPtr ToIntArray(int[] array)
		{
			bool flag = array == null;
			IntPtr intPtr;
			if (flag)
			{
				intPtr = IntPtr.Zero;
			}
			else
			{
				int* ptr;
				if (array == null || array.Length == 0)
				{
					ptr = null;
				}
				else
				{
					ptr = &array[0];
				}
				intPtr = AndroidJNI.ToIntArray(ptr, array.Length);
			}
			return intPtr;
		}

		// Token: 0x060000A9 RID: 169
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern IntPtr ToIntArray(int* array, int length);

		// Token: 0x060000AA RID: 170 RVA: 0x00005A14 File Offset: 0x00003C14
		public unsafe static IntPtr ToLongArray(long[] array)
		{
			bool flag = array == null;
			IntPtr intPtr;
			if (flag)
			{
				intPtr = IntPtr.Zero;
			}
			else
			{
				long* ptr;
				if (array == null || array.Length == 0)
				{
					ptr = null;
				}
				else
				{
					ptr = &array[0];
				}
				intPtr = AndroidJNI.ToLongArray(ptr, array.Length);
			}
			return intPtr;
		}

		// Token: 0x060000AB RID: 171
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern IntPtr ToLongArray(long* array, int length);

		// Token: 0x060000AC RID: 172 RVA: 0x00005A5C File Offset: 0x00003C5C
		public unsafe static IntPtr ToFloatArray(float[] array)
		{
			bool flag = array == null;
			IntPtr intPtr;
			if (flag)
			{
				intPtr = IntPtr.Zero;
			}
			else
			{
				float* ptr;
				if (array == null || array.Length == 0)
				{
					ptr = null;
				}
				else
				{
					ptr = &array[0];
				}
				intPtr = AndroidJNI.ToFloatArray(ptr, array.Length);
			}
			return intPtr;
		}

		// Token: 0x060000AD RID: 173
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern IntPtr ToFloatArray(float* array, int length);

		// Token: 0x060000AE RID: 174 RVA: 0x00005AA4 File Offset: 0x00003CA4
		public unsafe static IntPtr ToDoubleArray(double[] array)
		{
			bool flag = array == null;
			IntPtr intPtr;
			if (flag)
			{
				intPtr = IntPtr.Zero;
			}
			else
			{
				double* ptr;
				if (array == null || array.Length == 0)
				{
					ptr = null;
				}
				else
				{
					ptr = &array[0];
				}
				intPtr = AndroidJNI.ToDoubleArray(ptr, array.Length);
			}
			return intPtr;
		}

		// Token: 0x060000AF RID: 175
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern IntPtr ToDoubleArray(double* array, int length);

		// Token: 0x060000B0 RID: 176
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public unsafe static extern IntPtr ToObjectArray(IntPtr* array, int length, IntPtr arrayClass);

		// Token: 0x060000B1 RID: 177 RVA: 0x00005AEC File Offset: 0x00003CEC
		public unsafe static IntPtr ToObjectArray(IntPtr[] array, IntPtr arrayClass)
		{
			bool flag = array == null;
			IntPtr intPtr;
			if (flag)
			{
				intPtr = IntPtr.Zero;
			}
			else
			{
				IntPtr* ptr;
				if (array == null || array.Length == 0)
				{
					ptr = null;
				}
				else
				{
					ptr = &array[0];
				}
				intPtr = AndroidJNI.ToObjectArray(ptr, array.Length, arrayClass);
			}
			return intPtr;
		}

		// Token: 0x060000B2 RID: 178
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern bool[] FromBooleanArray(IntPtr array);

		// Token: 0x060000B3 RID: 179
		[Obsolete("AndroidJNI.FromByteArray is obsolete. Use AndroidJNI.FromSByteArray method instead")]
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern byte[] FromByteArray(IntPtr array);

		// Token: 0x060000B4 RID: 180
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern sbyte[] FromSByteArray(IntPtr array);

		// Token: 0x060000B5 RID: 181
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern char[] FromCharArray(IntPtr array);

		// Token: 0x060000B6 RID: 182
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern short[] FromShortArray(IntPtr array);

		// Token: 0x060000B7 RID: 183
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern int[] FromIntArray(IntPtr array);

		// Token: 0x060000B8 RID: 184
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern long[] FromLongArray(IntPtr array);

		// Token: 0x060000B9 RID: 185
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern float[] FromFloatArray(IntPtr array);

		// Token: 0x060000BA RID: 186
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern double[] FromDoubleArray(IntPtr array);

		// Token: 0x060000BB RID: 187
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern int GetArrayLength(IntPtr array);

		// Token: 0x060000BC RID: 188
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern IntPtr NewObjectArray(int size, IntPtr clazz, IntPtr obj);

		// Token: 0x060000BD RID: 189
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern IntPtr GetObjectArrayElement(IntPtr array, int index);

		// Token: 0x060000BE RID: 190
		[ThreadSafe]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void SetObjectArrayElement(IntPtr array, int index, IntPtr obj);
	}
}
