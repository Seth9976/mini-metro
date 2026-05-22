using System;
using System.Globalization;
using System.Reflection;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x020004FD RID: 1277
	internal sealed class Converter
	{
		// Token: 0x06002823 RID: 10275 RVA: 0x0009F59C File Offset: 0x0009D79C
		internal static InternalPrimitiveTypeE ToCode(Type type)
		{
			InternalPrimitiveTypeE internalPrimitiveTypeE;
			if (type != null && !type.IsPrimitive)
			{
				if (type == Converter.typeofDateTime)
				{
					internalPrimitiveTypeE = InternalPrimitiveTypeE.DateTime;
				}
				else if (type == Converter.typeofTimeSpan)
				{
					internalPrimitiveTypeE = InternalPrimitiveTypeE.TimeSpan;
				}
				else if (type == Converter.typeofDecimal)
				{
					internalPrimitiveTypeE = InternalPrimitiveTypeE.Decimal;
				}
				else
				{
					internalPrimitiveTypeE = InternalPrimitiveTypeE.Invalid;
				}
			}
			else
			{
				internalPrimitiveTypeE = Converter.ToPrimitiveTypeEnum(Type.GetTypeCode(type));
			}
			return internalPrimitiveTypeE;
		}

		// Token: 0x06002824 RID: 10276 RVA: 0x0009F5EC File Offset: 0x0009D7EC
		internal static bool IsWriteAsByteArray(InternalPrimitiveTypeE code)
		{
			bool flag = false;
			switch (code)
			{
			case InternalPrimitiveTypeE.Boolean:
			case InternalPrimitiveTypeE.Byte:
			case InternalPrimitiveTypeE.Char:
			case InternalPrimitiveTypeE.Double:
			case InternalPrimitiveTypeE.Int16:
			case InternalPrimitiveTypeE.Int32:
			case InternalPrimitiveTypeE.Int64:
			case InternalPrimitiveTypeE.SByte:
			case InternalPrimitiveTypeE.Single:
			case InternalPrimitiveTypeE.UInt16:
			case InternalPrimitiveTypeE.UInt32:
			case InternalPrimitiveTypeE.UInt64:
				flag = true;
				break;
			}
			return flag;
		}

		// Token: 0x06002825 RID: 10277 RVA: 0x0009F648 File Offset: 0x0009D848
		internal static int TypeLength(InternalPrimitiveTypeE code)
		{
			int num = 0;
			switch (code)
			{
			case InternalPrimitiveTypeE.Boolean:
				num = 1;
				break;
			case InternalPrimitiveTypeE.Byte:
				num = 1;
				break;
			case InternalPrimitiveTypeE.Char:
				num = 2;
				break;
			case InternalPrimitiveTypeE.Double:
				num = 8;
				break;
			case InternalPrimitiveTypeE.Int16:
				num = 2;
				break;
			case InternalPrimitiveTypeE.Int32:
				num = 4;
				break;
			case InternalPrimitiveTypeE.Int64:
				num = 8;
				break;
			case InternalPrimitiveTypeE.SByte:
				num = 1;
				break;
			case InternalPrimitiveTypeE.Single:
				num = 4;
				break;
			case InternalPrimitiveTypeE.UInt16:
				num = 2;
				break;
			case InternalPrimitiveTypeE.UInt32:
				num = 4;
				break;
			case InternalPrimitiveTypeE.UInt64:
				num = 8;
				break;
			}
			return num;
		}

		// Token: 0x06002826 RID: 10278 RVA: 0x0009F6D0 File Offset: 0x0009D8D0
		internal static Type ToArrayType(InternalPrimitiveTypeE code)
		{
			if (Converter.arrayTypeA == null)
			{
				Converter.InitArrayTypeA();
			}
			return Converter.arrayTypeA[(int)code];
		}

		// Token: 0x06002827 RID: 10279 RVA: 0x0009F6EC File Offset: 0x0009D8EC
		private static void InitTypeA()
		{
			Type[] array = new Type[Converter.primitiveTypeEnumLength];
			array[0] = null;
			array[1] = Converter.typeofBoolean;
			array[2] = Converter.typeofByte;
			array[3] = Converter.typeofChar;
			array[5] = Converter.typeofDecimal;
			array[6] = Converter.typeofDouble;
			array[7] = Converter.typeofInt16;
			array[8] = Converter.typeofInt32;
			array[9] = Converter.typeofInt64;
			array[10] = Converter.typeofSByte;
			array[11] = Converter.typeofSingle;
			array[12] = Converter.typeofTimeSpan;
			array[13] = Converter.typeofDateTime;
			array[14] = Converter.typeofUInt16;
			array[15] = Converter.typeofUInt32;
			array[16] = Converter.typeofUInt64;
			Converter.typeA = array;
		}

		// Token: 0x06002828 RID: 10280 RVA: 0x0009F790 File Offset: 0x0009D990
		private static void InitArrayTypeA()
		{
			Type[] array = new Type[Converter.primitiveTypeEnumLength];
			array[0] = null;
			array[1] = Converter.typeofBooleanArray;
			array[2] = Converter.typeofByteArray;
			array[3] = Converter.typeofCharArray;
			array[5] = Converter.typeofDecimalArray;
			array[6] = Converter.typeofDoubleArray;
			array[7] = Converter.typeofInt16Array;
			array[8] = Converter.typeofInt32Array;
			array[9] = Converter.typeofInt64Array;
			array[10] = Converter.typeofSByteArray;
			array[11] = Converter.typeofSingleArray;
			array[12] = Converter.typeofTimeSpanArray;
			array[13] = Converter.typeofDateTimeArray;
			array[14] = Converter.typeofUInt16Array;
			array[15] = Converter.typeofUInt32Array;
			array[16] = Converter.typeofUInt64Array;
			Converter.arrayTypeA = array;
		}

		// Token: 0x06002829 RID: 10281 RVA: 0x0009F832 File Offset: 0x0009DA32
		internal static Type ToType(InternalPrimitiveTypeE code)
		{
			if (Converter.typeA == null)
			{
				Converter.InitTypeA();
			}
			return Converter.typeA[(int)code];
		}

		// Token: 0x0600282A RID: 10282 RVA: 0x0009F84C File Offset: 0x0009DA4C
		internal static Array CreatePrimitiveArray(InternalPrimitiveTypeE code, int length)
		{
			Array array = null;
			switch (code)
			{
			case InternalPrimitiveTypeE.Boolean:
				array = new bool[length];
				break;
			case InternalPrimitiveTypeE.Byte:
				array = new byte[length];
				break;
			case InternalPrimitiveTypeE.Char:
				array = new char[length];
				break;
			case InternalPrimitiveTypeE.Decimal:
				array = new decimal[length];
				break;
			case InternalPrimitiveTypeE.Double:
				array = new double[length];
				break;
			case InternalPrimitiveTypeE.Int16:
				array = new short[length];
				break;
			case InternalPrimitiveTypeE.Int32:
				array = new int[length];
				break;
			case InternalPrimitiveTypeE.Int64:
				array = new long[length];
				break;
			case InternalPrimitiveTypeE.SByte:
				array = new sbyte[length];
				break;
			case InternalPrimitiveTypeE.Single:
				array = new float[length];
				break;
			case InternalPrimitiveTypeE.TimeSpan:
				array = new TimeSpan[length];
				break;
			case InternalPrimitiveTypeE.DateTime:
				array = new DateTime[length];
				break;
			case InternalPrimitiveTypeE.UInt16:
				array = new ushort[length];
				break;
			case InternalPrimitiveTypeE.UInt32:
				array = new uint[length];
				break;
			case InternalPrimitiveTypeE.UInt64:
				array = new ulong[length];
				break;
			}
			return array;
		}

		// Token: 0x0600282B RID: 10283 RVA: 0x0009F930 File Offset: 0x0009DB30
		internal static bool IsPrimitiveArray(Type type, out object typeInformation)
		{
			typeInformation = null;
			bool flag = true;
			if (type == Converter.typeofBooleanArray)
			{
				typeInformation = InternalPrimitiveTypeE.Boolean;
			}
			else if (type == Converter.typeofByteArray)
			{
				typeInformation = InternalPrimitiveTypeE.Byte;
			}
			else if (type == Converter.typeofCharArray)
			{
				typeInformation = InternalPrimitiveTypeE.Char;
			}
			else if (type == Converter.typeofDoubleArray)
			{
				typeInformation = InternalPrimitiveTypeE.Double;
			}
			else if (type == Converter.typeofInt16Array)
			{
				typeInformation = InternalPrimitiveTypeE.Int16;
			}
			else if (type == Converter.typeofInt32Array)
			{
				typeInformation = InternalPrimitiveTypeE.Int32;
			}
			else if (type == Converter.typeofInt64Array)
			{
				typeInformation = InternalPrimitiveTypeE.Int64;
			}
			else if (type == Converter.typeofSByteArray)
			{
				typeInformation = InternalPrimitiveTypeE.SByte;
			}
			else if (type == Converter.typeofSingleArray)
			{
				typeInformation = InternalPrimitiveTypeE.Single;
			}
			else if (type == Converter.typeofUInt16Array)
			{
				typeInformation = InternalPrimitiveTypeE.UInt16;
			}
			else if (type == Converter.typeofUInt32Array)
			{
				typeInformation = InternalPrimitiveTypeE.UInt32;
			}
			else if (type == Converter.typeofUInt64Array)
			{
				typeInformation = InternalPrimitiveTypeE.UInt64;
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600282C RID: 10284 RVA: 0x0009FA34 File Offset: 0x0009DC34
		private static void InitValueA()
		{
			string[] array = new string[Converter.primitiveTypeEnumLength];
			array[0] = null;
			array[1] = "Boolean";
			array[2] = "Byte";
			array[3] = "Char";
			array[5] = "Decimal";
			array[6] = "Double";
			array[7] = "Int16";
			array[8] = "Int32";
			array[9] = "Int64";
			array[10] = "SByte";
			array[11] = "Single";
			array[12] = "TimeSpan";
			array[13] = "DateTime";
			array[14] = "UInt16";
			array[15] = "UInt32";
			array[16] = "UInt64";
			Converter.valueA = array;
		}

		// Token: 0x0600282D RID: 10285 RVA: 0x0009FAD6 File Offset: 0x0009DCD6
		internal static string ToComType(InternalPrimitiveTypeE code)
		{
			if (Converter.valueA == null)
			{
				Converter.InitValueA();
			}
			return Converter.valueA[(int)code];
		}

		// Token: 0x0600282E RID: 10286 RVA: 0x0009FAF0 File Offset: 0x0009DCF0
		private static void InitTypeCodeA()
		{
			TypeCode[] array = new TypeCode[Converter.primitiveTypeEnumLength];
			array[0] = TypeCode.Object;
			array[1] = TypeCode.Boolean;
			array[2] = TypeCode.Byte;
			array[3] = TypeCode.Char;
			array[5] = TypeCode.Decimal;
			array[6] = TypeCode.Double;
			array[7] = TypeCode.Int16;
			array[8] = TypeCode.Int32;
			array[9] = TypeCode.Int64;
			array[10] = TypeCode.SByte;
			array[11] = TypeCode.Single;
			array[12] = TypeCode.Object;
			array[13] = TypeCode.DateTime;
			array[14] = TypeCode.UInt16;
			array[15] = TypeCode.UInt32;
			array[16] = TypeCode.UInt64;
			Converter.typeCodeA = array;
		}

		// Token: 0x0600282F RID: 10287 RVA: 0x0009FB5E File Offset: 0x0009DD5E
		internal static TypeCode ToTypeCode(InternalPrimitiveTypeE code)
		{
			if (Converter.typeCodeA == null)
			{
				Converter.InitTypeCodeA();
			}
			return Converter.typeCodeA[(int)code];
		}

		// Token: 0x06002830 RID: 10288 RVA: 0x0009FB78 File Offset: 0x0009DD78
		private static void InitCodeA()
		{
			Converter.codeA = new InternalPrimitiveTypeE[]
			{
				InternalPrimitiveTypeE.Invalid,
				InternalPrimitiveTypeE.Invalid,
				InternalPrimitiveTypeE.Invalid,
				InternalPrimitiveTypeE.Boolean,
				InternalPrimitiveTypeE.Char,
				InternalPrimitiveTypeE.SByte,
				InternalPrimitiveTypeE.Byte,
				InternalPrimitiveTypeE.Int16,
				InternalPrimitiveTypeE.UInt16,
				InternalPrimitiveTypeE.Int32,
				InternalPrimitiveTypeE.UInt32,
				InternalPrimitiveTypeE.Int64,
				InternalPrimitiveTypeE.UInt64,
				InternalPrimitiveTypeE.Single,
				InternalPrimitiveTypeE.Double,
				InternalPrimitiveTypeE.Decimal,
				InternalPrimitiveTypeE.DateTime,
				InternalPrimitiveTypeE.Invalid,
				InternalPrimitiveTypeE.Invalid
			};
		}

		// Token: 0x06002831 RID: 10289 RVA: 0x0009FBF0 File Offset: 0x0009DDF0
		internal static InternalPrimitiveTypeE ToPrimitiveTypeEnum(TypeCode typeCode)
		{
			if (Converter.codeA == null)
			{
				Converter.InitCodeA();
			}
			return Converter.codeA[(int)typeCode];
		}

		// Token: 0x06002832 RID: 10290 RVA: 0x0009FC0C File Offset: 0x0009DE0C
		internal static object FromString(string value, InternalPrimitiveTypeE code)
		{
			object obj;
			if (code != InternalPrimitiveTypeE.Invalid)
			{
				obj = Convert.ChangeType(value, Converter.ToTypeCode(code), CultureInfo.InvariantCulture);
			}
			else
			{
				obj = value;
			}
			return obj;
		}

		// Token: 0x0400148B RID: 5259
		private static int primitiveTypeEnumLength = 17;

		// Token: 0x0400148C RID: 5260
		private static volatile Type[] typeA;

		// Token: 0x0400148D RID: 5261
		private static volatile Type[] arrayTypeA;

		// Token: 0x0400148E RID: 5262
		private static volatile string[] valueA;

		// Token: 0x0400148F RID: 5263
		private static volatile TypeCode[] typeCodeA;

		// Token: 0x04001490 RID: 5264
		private static volatile InternalPrimitiveTypeE[] codeA;

		// Token: 0x04001491 RID: 5265
		internal static Type typeofISerializable = typeof(ISerializable);

		// Token: 0x04001492 RID: 5266
		internal static Type typeofString = typeof(string);

		// Token: 0x04001493 RID: 5267
		internal static Type typeofConverter = typeof(Converter);

		// Token: 0x04001494 RID: 5268
		internal static Type typeofBoolean = typeof(bool);

		// Token: 0x04001495 RID: 5269
		internal static Type typeofByte = typeof(byte);

		// Token: 0x04001496 RID: 5270
		internal static Type typeofChar = typeof(char);

		// Token: 0x04001497 RID: 5271
		internal static Type typeofDecimal = typeof(decimal);

		// Token: 0x04001498 RID: 5272
		internal static Type typeofDouble = typeof(double);

		// Token: 0x04001499 RID: 5273
		internal static Type typeofInt16 = typeof(short);

		// Token: 0x0400149A RID: 5274
		internal static Type typeofInt32 = typeof(int);

		// Token: 0x0400149B RID: 5275
		internal static Type typeofInt64 = typeof(long);

		// Token: 0x0400149C RID: 5276
		internal static Type typeofSByte = typeof(sbyte);

		// Token: 0x0400149D RID: 5277
		internal static Type typeofSingle = typeof(float);

		// Token: 0x0400149E RID: 5278
		internal static Type typeofTimeSpan = typeof(TimeSpan);

		// Token: 0x0400149F RID: 5279
		internal static Type typeofDateTime = typeof(DateTime);

		// Token: 0x040014A0 RID: 5280
		internal static Type typeofUInt16 = typeof(ushort);

		// Token: 0x040014A1 RID: 5281
		internal static Type typeofUInt32 = typeof(uint);

		// Token: 0x040014A2 RID: 5282
		internal static Type typeofUInt64 = typeof(ulong);

		// Token: 0x040014A3 RID: 5283
		internal static Type typeofObject = typeof(object);

		// Token: 0x040014A4 RID: 5284
		internal static Type typeofSystemVoid = typeof(void);

		// Token: 0x040014A5 RID: 5285
		internal static Assembly urtAssembly = Assembly.GetAssembly(Converter.typeofString);

		// Token: 0x040014A6 RID: 5286
		internal static string urtAssemblyString = Converter.urtAssembly.FullName;

		// Token: 0x040014A7 RID: 5287
		internal static Type typeofTypeArray = typeof(Type[]);

		// Token: 0x040014A8 RID: 5288
		internal static Type typeofObjectArray = typeof(object[]);

		// Token: 0x040014A9 RID: 5289
		internal static Type typeofStringArray = typeof(string[]);

		// Token: 0x040014AA RID: 5290
		internal static Type typeofBooleanArray = typeof(bool[]);

		// Token: 0x040014AB RID: 5291
		internal static Type typeofByteArray = typeof(byte[]);

		// Token: 0x040014AC RID: 5292
		internal static Type typeofCharArray = typeof(char[]);

		// Token: 0x040014AD RID: 5293
		internal static Type typeofDecimalArray = typeof(decimal[]);

		// Token: 0x040014AE RID: 5294
		internal static Type typeofDoubleArray = typeof(double[]);

		// Token: 0x040014AF RID: 5295
		internal static Type typeofInt16Array = typeof(short[]);

		// Token: 0x040014B0 RID: 5296
		internal static Type typeofInt32Array = typeof(int[]);

		// Token: 0x040014B1 RID: 5297
		internal static Type typeofInt64Array = typeof(long[]);

		// Token: 0x040014B2 RID: 5298
		internal static Type typeofSByteArray = typeof(sbyte[]);

		// Token: 0x040014B3 RID: 5299
		internal static Type typeofSingleArray = typeof(float[]);

		// Token: 0x040014B4 RID: 5300
		internal static Type typeofTimeSpanArray = typeof(TimeSpan[]);

		// Token: 0x040014B5 RID: 5301
		internal static Type typeofDateTimeArray = typeof(DateTime[]);

		// Token: 0x040014B6 RID: 5302
		internal static Type typeofUInt16Array = typeof(ushort[]);

		// Token: 0x040014B7 RID: 5303
		internal static Type typeofUInt32Array = typeof(uint[]);

		// Token: 0x040014B8 RID: 5304
		internal static Type typeofUInt64Array = typeof(ulong[]);

		// Token: 0x040014B9 RID: 5305
		internal static Type typeofMarshalByRefObject = typeof(MarshalByRefObject);
	}
}
