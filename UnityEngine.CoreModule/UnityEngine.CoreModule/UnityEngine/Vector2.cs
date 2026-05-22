using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using Unity.IL2CPP.CompilerServices;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000DE RID: 222
	[RequiredByNativeCode(Optional = true, GenerateProxy = true)]
	[NativeClass("Vector2f")]
	[Il2CppEagerStaticClassConstruction]
	public struct Vector2 : IEquatable<Vector2>, IFormattable
	{
		// Token: 0x170000F8 RID: 248
		public float this[int index]
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				float num;
				if (index != 0)
				{
					if (index != 1)
					{
						throw new IndexOutOfRangeException("Invalid Vector2 index!");
					}
					num = this.y;
				}
				else
				{
					num = this.x;
				}
				return num;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				if (index != 0)
				{
					if (index != 1)
					{
						throw new IndexOutOfRangeException("Invalid Vector2 index!");
					}
					this.y = value;
				}
				else
				{
					this.x = value;
				}
			}
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x0000C782 File Offset: 0x0000A982
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Vector2(float x, float y)
		{
			this.x = x;
			this.y = y;
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x0000C782 File Offset: 0x0000A982
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Set(float newX, float newY)
		{
			this.x = newX;
			this.y = newY;
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x0000C794 File Offset: 0x0000A994
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2 Lerp(Vector2 a, Vector2 b, float t)
		{
			t = Mathf.Clamp01(t);
			return new Vector2(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t);
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x0000C7E0 File Offset: 0x0000A9E0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2 LerpUnclamped(Vector2 a, Vector2 b, float t)
		{
			return new Vector2(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t);
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x0000C824 File Offset: 0x0000AA24
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2 Scale(Vector2 a, Vector2 b)
		{
			return new Vector2(a.x * b.x, a.y * b.y);
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x0000C858 File Offset: 0x0000AA58
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Normalize()
		{
			float magnitude = this.magnitude;
			bool flag = magnitude > 1E-05f;
			if (flag)
			{
				this /= magnitude;
			}
			else
			{
				this = Vector2.zero;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060004EF RID: 1263 RVA: 0x0000C898 File Offset: 0x0000AA98
		public Vector2 normalized
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				Vector2 vector = new Vector2(this.x, this.y);
				vector.Normalize();
				return vector;
			}
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x0000C8C8 File Offset: 0x0000AAC8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public override string ToString()
		{
			return this.ToString(null, null);
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x0000C8E4 File Offset: 0x0000AAE4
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
			return UnityString.Format("({0}, {1})", new object[]
			{
				this.x.ToString(format, formatProvider),
				this.y.ToString(format, formatProvider)
			});
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x0000C94C File Offset: 0x0000AB4C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public override int GetHashCode()
		{
			return this.x.GetHashCode() ^ (this.y.GetHashCode() << 2);
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x0000C978 File Offset: 0x0000AB78
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public override bool Equals(object other)
		{
			bool flag = !(other is Vector2);
			return !flag && this.Equals((Vector2)other);
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x0000C9AC File Offset: 0x0000ABAC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool Equals(Vector2 other)
		{
			return this.x == other.x && this.y == other.y;
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x0000C9E0 File Offset: 0x0000ABE0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float Dot(Vector2 lhs, Vector2 rhs)
		{
			return lhs.x * rhs.x + lhs.y * rhs.y;
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060004F6 RID: 1270 RVA: 0x0000CA10 File Offset: 0x0000AC10
		public float magnitude
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return (float)Math.Sqrt((double)(this.x * this.x + this.y * this.y));
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060004F7 RID: 1271 RVA: 0x0000CA44 File Offset: 0x0000AC44
		public float sqrMagnitude
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.x * this.x + this.y * this.y;
			}
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x0000CA74 File Offset: 0x0000AC74
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float Angle(Vector2 from, Vector2 to)
		{
			float num = (float)Math.Sqrt((double)(from.sqrMagnitude * to.sqrMagnitude));
			bool flag = num < 1E-15f;
			float num2;
			if (flag)
			{
				num2 = 0f;
			}
			else
			{
				float num3 = Mathf.Clamp(Vector2.Dot(from, to) / num, -1f, 1f);
				num2 = (float)Math.Acos((double)num3) * 57.29578f;
			}
			return num2;
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x0000CAD8 File Offset: 0x0000ACD8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float SignedAngle(Vector2 from, Vector2 to)
		{
			float num = Vector2.Angle(from, to);
			float num2 = Mathf.Sign(from.x * to.y - from.y * to.x);
			return num * num2;
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x0000CB18 File Offset: 0x0000AD18
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float Distance(Vector2 a, Vector2 b)
		{
			float num = a.x - b.x;
			float num2 = a.y - b.y;
			return (float)Math.Sqrt((double)(num * num + num2 * num2));
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x0000CB54 File Offset: 0x0000AD54
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public float SqrMagnitude()
		{
			return this.x * this.x + this.y * this.y;
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x0000CB84 File Offset: 0x0000AD84
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2 Min(Vector2 lhs, Vector2 rhs)
		{
			return new Vector2(Mathf.Min(lhs.x, rhs.x), Mathf.Min(lhs.y, rhs.y));
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x0000CBC0 File Offset: 0x0000ADC0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2 Max(Vector2 lhs, Vector2 rhs)
		{
			return new Vector2(Mathf.Max(lhs.x, rhs.x), Mathf.Max(lhs.y, rhs.y));
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x0000CBFC File Offset: 0x0000ADFC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2 operator +(Vector2 a, Vector2 b)
		{
			return new Vector2(a.x + b.x, a.y + b.y);
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x0000CC30 File Offset: 0x0000AE30
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2 operator -(Vector2 a, Vector2 b)
		{
			return new Vector2(a.x - b.x, a.y - b.y);
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x0000CC64 File Offset: 0x0000AE64
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2 operator *(Vector2 a, Vector2 b)
		{
			return new Vector2(a.x * b.x, a.y * b.y);
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x0000CC98 File Offset: 0x0000AE98
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2 operator /(Vector2 a, Vector2 b)
		{
			return new Vector2(a.x / b.x, a.y / b.y);
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x0000CCCC File Offset: 0x0000AECC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2 operator -(Vector2 a)
		{
			return new Vector2(-a.x, -a.y);
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x0000CCF4 File Offset: 0x0000AEF4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2 operator *(Vector2 a, float d)
		{
			return new Vector2(a.x * d, a.y * d);
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x0000CD1C File Offset: 0x0000AF1C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2 operator *(float d, Vector2 a)
		{
			return new Vector2(a.x * d, a.y * d);
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x0000CD44 File Offset: 0x0000AF44
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Vector2 operator /(Vector2 a, float d)
		{
			return new Vector2(a.x / d, a.y / d);
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x0000CD6C File Offset: 0x0000AF6C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool operator ==(Vector2 lhs, Vector2 rhs)
		{
			float num = lhs.x - rhs.x;
			float num2 = lhs.y - rhs.y;
			return num * num + num2 * num2 < 9.9999994E-11f;
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x0000CDA8 File Offset: 0x0000AFA8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool operator !=(Vector2 lhs, Vector2 rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x0000CDC4 File Offset: 0x0000AFC4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static implicit operator Vector2(Vector3 v)
		{
			return new Vector2(v.x, v.y);
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x0000CDE8 File Offset: 0x0000AFE8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static implicit operator Vector3(Vector2 v)
		{
			return new Vector3(v.x, v.y, 0f);
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x0600050A RID: 1290 RVA: 0x0000CE10 File Offset: 0x0000B010
		public static Vector2 zero
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return Vector2.zeroVector;
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x0600050B RID: 1291 RVA: 0x0000CE28 File Offset: 0x0000B028
		public static Vector2 one
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return Vector2.oneVector;
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x0600050C RID: 1292 RVA: 0x0000CE40 File Offset: 0x0000B040
		public static Vector2 up
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return Vector2.upVector;
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x0600050D RID: 1293 RVA: 0x0000CE58 File Offset: 0x0000B058
		public static Vector2 down
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return Vector2.downVector;
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x0600050E RID: 1294 RVA: 0x0000CE70 File Offset: 0x0000B070
		public static Vector2 left
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return Vector2.leftVector;
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x0600050F RID: 1295 RVA: 0x0000CE88 File Offset: 0x0000B088
		public static Vector2 right
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return Vector2.rightVector;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000510 RID: 1296 RVA: 0x0000CEA0 File Offset: 0x0000B0A0
		public static Vector2 negativeInfinity
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return Vector2.negativeInfinityVector;
			}
		}

		// Token: 0x0400044F RID: 1103
		public float x;

		// Token: 0x04000450 RID: 1104
		public float y;

		// Token: 0x04000451 RID: 1105
		private static readonly Vector2 zeroVector = new Vector2(0f, 0f);

		// Token: 0x04000452 RID: 1106
		private static readonly Vector2 oneVector = new Vector2(1f, 1f);

		// Token: 0x04000453 RID: 1107
		private static readonly Vector2 upVector = new Vector2(0f, 1f);

		// Token: 0x04000454 RID: 1108
		private static readonly Vector2 downVector = new Vector2(0f, -1f);

		// Token: 0x04000455 RID: 1109
		private static readonly Vector2 leftVector = new Vector2(-1f, 0f);

		// Token: 0x04000456 RID: 1110
		private static readonly Vector2 rightVector = new Vector2(1f, 0f);

		// Token: 0x04000457 RID: 1111
		private static readonly Vector2 positiveInfinityVector = new Vector2(float.PositiveInfinity, float.PositiveInfinity);

		// Token: 0x04000458 RID: 1112
		private static readonly Vector2 negativeInfinityVector = new Vector2(float.NegativeInfinity, float.NegativeInfinity);

		// Token: 0x04000459 RID: 1113
		public const float kEpsilon = 1E-05f;

		// Token: 0x0400045A RID: 1114
		public const float kEpsilonNormalSqrt = 1E-15f;
	}
}
