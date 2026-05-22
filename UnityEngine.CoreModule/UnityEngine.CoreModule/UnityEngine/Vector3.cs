using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using Unity.IL2CPP.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000DB RID: 219
	[NativeHeader("Runtime/Math/Vector3.h")]
	[NativeClass("Vector3f")]
	[NativeType(Header = "Runtime/Math/Vector3.h")]
	[Il2CppEagerStaticClassConstruction]
	[RequiredByNativeCode(Optional = true, GenerateProxy = true)]
	[NativeHeader("Runtime/Math/MathScripting.h")]
	public struct Vector3 : IEquatable<Vector3>, IFormattable
	{
		// Token: 0x0600046B RID: 1131 RVA: 0x0000AF30 File Offset: 0x00009130
		[FreeFunction("VectorScripting::Slerp", IsThreadSafe = true)]
		public static Vector3 Slerp(Vector3 a, Vector3 b, float t)
		{
			Vector3 vector;
			Vector3.Slerp_Injected(ref a, ref b, t, out vector);
			return vector;
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x0000AF4C File Offset: 0x0000914C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3 Lerp(Vector3 a, Vector3 b, float t)
		{
			t = Mathf.Clamp01(t);
			return new Vector3(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t, a.z + (b.z - a.z) * t);
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x0000AFB0 File Offset: 0x000091B0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3 LerpUnclamped(Vector3 a, Vector3 b, float t)
		{
			return new Vector3(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t, a.z + (b.z - a.z) * t);
		}

		// Token: 0x170000EA RID: 234
		public float this[int index]
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				float num;
				switch (index)
				{
				case 0:
					num = this.x;
					break;
				case 1:
					num = this.y;
					break;
				case 2:
					num = this.z;
					break;
				default:
					throw new IndexOutOfRangeException("Invalid Vector3 index!");
				}
				return num;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				switch (index)
				{
				case 0:
					this.x = value;
					break;
				case 1:
					this.y = value;
					break;
				case 2:
					this.z = value;
					break;
				default:
					throw new IndexOutOfRangeException("Invalid Vector3 index!");
				}
			}
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x0000B0A8 File Offset: 0x000092A8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Vector3(float x, float y, float z)
		{
			this.x = x;
			this.y = y;
			this.z = z;
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x0000B0C0 File Offset: 0x000092C0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Vector3(float x, float y)
		{
			this.x = x;
			this.y = y;
			this.z = 0f;
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x0000B0A8 File Offset: 0x000092A8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Set(float newX, float newY, float newZ)
		{
			this.x = newX;
			this.y = newY;
			this.z = newZ;
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x0000B0DC File Offset: 0x000092DC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3 Cross(Vector3 lhs, Vector3 rhs)
		{
			return new Vector3(lhs.y * rhs.z - lhs.z * rhs.y, lhs.z * rhs.x - lhs.x * rhs.z, lhs.x * rhs.y - lhs.y * rhs.x);
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x0000B144 File Offset: 0x00009344
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public override int GetHashCode()
		{
			return this.x.GetHashCode() ^ (this.y.GetHashCode() << 2) ^ (this.z.GetHashCode() >> 2);
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x0000B180 File Offset: 0x00009380
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public override bool Equals(object other)
		{
			bool flag = !(other is Vector3);
			return !flag && this.Equals((Vector3)other);
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x0000B1B4 File Offset: 0x000093B4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool Equals(Vector3 other)
		{
			return this.x == other.x && this.y == other.y && this.z == other.z;
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x0000B1F4 File Offset: 0x000093F4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3 Normalize(Vector3 value)
		{
			float num = Vector3.Magnitude(value);
			bool flag = num > 1E-05f;
			Vector3 vector;
			if (flag)
			{
				vector = value / num;
			}
			else
			{
				vector = Vector3.zero;
			}
			return vector;
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000478 RID: 1144 RVA: 0x0000B228 File Offset: 0x00009428
		public Vector3 normalized
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return Vector3.Normalize(this);
			}
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x0000B248 File Offset: 0x00009448
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float Dot(Vector3 lhs, Vector3 rhs)
		{
			return lhs.x * rhs.x + lhs.y * rhs.y + lhs.z * rhs.z;
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x0000B284 File Offset: 0x00009484
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float Distance(Vector3 a, Vector3 b)
		{
			float num = a.x - b.x;
			float num2 = a.y - b.y;
			float num3 = a.z - b.z;
			return (float)Math.Sqrt((double)(num * num + num2 * num2 + num3 * num3));
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x0000B2D4 File Offset: 0x000094D4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float Magnitude(Vector3 vector)
		{
			return (float)Math.Sqrt((double)(vector.x * vector.x + vector.y * vector.y + vector.z * vector.z));
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x0000B318 File Offset: 0x00009518
		public float magnitude
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return (float)Math.Sqrt((double)(this.x * this.x + this.y * this.y + this.z * this.z));
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x0600047D RID: 1149 RVA: 0x0000B35C File Offset: 0x0000955C
		public float sqrMagnitude
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.x * this.x + this.y * this.y + this.z * this.z;
			}
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x0000B398 File Offset: 0x00009598
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3 Min(Vector3 lhs, Vector3 rhs)
		{
			return new Vector3(Mathf.Min(lhs.x, rhs.x), Mathf.Min(lhs.y, rhs.y), Mathf.Min(lhs.z, rhs.z));
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x0000B3E4 File Offset: 0x000095E4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3 Max(Vector3 lhs, Vector3 rhs)
		{
			return new Vector3(Mathf.Max(lhs.x, rhs.x), Mathf.Max(lhs.y, rhs.y), Mathf.Max(lhs.z, rhs.z));
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000480 RID: 1152 RVA: 0x0000B430 File Offset: 0x00009630
		public static Vector3 zero
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return Vector3.zeroVector;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000481 RID: 1153 RVA: 0x0000B448 File Offset: 0x00009648
		public static Vector3 one
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return Vector3.oneVector;
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000482 RID: 1154 RVA: 0x0000B460 File Offset: 0x00009660
		public static Vector3 forward
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return Vector3.forwardVector;
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000483 RID: 1155 RVA: 0x0000B478 File Offset: 0x00009678
		public static Vector3 back
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return Vector3.backVector;
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000484 RID: 1156 RVA: 0x0000B490 File Offset: 0x00009690
		public static Vector3 up
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return Vector3.upVector;
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000485 RID: 1157 RVA: 0x0000B4A8 File Offset: 0x000096A8
		public static Vector3 down
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return Vector3.downVector;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000486 RID: 1158 RVA: 0x0000B4C0 File Offset: 0x000096C0
		public static Vector3 left
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return Vector3.leftVector;
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x0000B4D8 File Offset: 0x000096D8
		public static Vector3 right
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return Vector3.rightVector;
			}
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x0000B4F0 File Offset: 0x000096F0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3 operator +(Vector3 a, Vector3 b)
		{
			return new Vector3(a.x + b.x, a.y + b.y, a.z + b.z);
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x0000B530 File Offset: 0x00009730
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3 operator -(Vector3 a, Vector3 b)
		{
			return new Vector3(a.x - b.x, a.y - b.y, a.z - b.z);
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x0000B570 File Offset: 0x00009770
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3 operator -(Vector3 a)
		{
			return new Vector3(-a.x, -a.y, -a.z);
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x0000B59C File Offset: 0x0000979C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3 operator *(Vector3 a, float d)
		{
			return new Vector3(a.x * d, a.y * d, a.z * d);
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x0000B5CC File Offset: 0x000097CC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3 operator *(float d, Vector3 a)
		{
			return new Vector3(a.x * d, a.y * d, a.z * d);
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x0000B5FC File Offset: 0x000097FC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector3 operator /(Vector3 a, float d)
		{
			return new Vector3(a.x / d, a.y / d, a.z / d);
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x0000B62C File Offset: 0x0000982C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool operator ==(Vector3 lhs, Vector3 rhs)
		{
			float num = lhs.x - rhs.x;
			float num2 = lhs.y - rhs.y;
			float num3 = lhs.z - rhs.z;
			float num4 = num * num + num2 * num2 + num3 * num3;
			return num4 < 9.9999994E-11f;
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x0000B680 File Offset: 0x00009880
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool operator !=(Vector3 lhs, Vector3 rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x0000B69C File Offset: 0x0000989C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public override string ToString()
		{
			return this.ToString(null, null);
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x0000B6B8 File Offset: 0x000098B8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public string ToString(string format, IFormatProvider formatProvider)
		{
			bool flag = string.IsNullOrEmpty(format);
			if (flag)
			{
				format = "F2";
			}
			bool flag2 = formatProvider == null;
			if (flag2)
			{
				formatProvider = CultureInfo.InvariantCulture.NumberFormat;
			}
			return UnityString.Format("({0}, {1}, {2})", new object[]
			{
				this.x.ToString(format, formatProvider),
				this.y.ToString(format, formatProvider),
				this.z.ToString(format, formatProvider)
			});
		}

		// Token: 0x06000493 RID: 1171
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void Slerp_Injected(ref Vector3 a, ref Vector3 b, float t, out Vector3 ret);

		// Token: 0x0400043A RID: 1082
		public const float kEpsilon = 1E-05f;

		// Token: 0x0400043B RID: 1083
		public const float kEpsilonNormalSqrt = 1E-15f;

		// Token: 0x0400043C RID: 1084
		public float x;

		// Token: 0x0400043D RID: 1085
		public float y;

		// Token: 0x0400043E RID: 1086
		public float z;

		// Token: 0x0400043F RID: 1087
		private static readonly Vector3 zeroVector = new Vector3(0f, 0f, 0f);

		// Token: 0x04000440 RID: 1088
		private static readonly Vector3 oneVector = new Vector3(1f, 1f, 1f);

		// Token: 0x04000441 RID: 1089
		private static readonly Vector3 upVector = new Vector3(0f, 1f, 0f);

		// Token: 0x04000442 RID: 1090
		private static readonly Vector3 downVector = new Vector3(0f, -1f, 0f);

		// Token: 0x04000443 RID: 1091
		private static readonly Vector3 leftVector = new Vector3(-1f, 0f, 0f);

		// Token: 0x04000444 RID: 1092
		private static readonly Vector3 rightVector = new Vector3(1f, 0f, 0f);

		// Token: 0x04000445 RID: 1093
		private static readonly Vector3 forwardVector = new Vector3(0f, 0f, 1f);

		// Token: 0x04000446 RID: 1094
		private static readonly Vector3 backVector = new Vector3(0f, 0f, -1f);

		// Token: 0x04000447 RID: 1095
		private static readonly Vector3 positiveInfinityVector = new Vector3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity);

		// Token: 0x04000448 RID: 1096
		private static readonly Vector3 negativeInfinityVector = new Vector3(float.NegativeInfinity, float.NegativeInfinity, float.NegativeInfinity);
	}
}
