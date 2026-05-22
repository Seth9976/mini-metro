using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200008A RID: 138
	[NativeHeader("Runtime/Geometry/AABB.h")]
	[NativeHeader("Runtime/Math/MathScripting.h")]
	[NativeHeader("Runtime/Geometry/Intersection.h")]
	[RequiredByNativeCode(Optional = true, GenerateProxy = true)]
	[NativeType(Header = "Runtime/Geometry/AABB.h")]
	[NativeClass("AABB")]
	[NativeHeader("Runtime/Geometry/Ray.h")]
	public struct Bounds : IEquatable<Bounds>, IFormattable
	{
		// Token: 0x0600018A RID: 394 RVA: 0x0000505D File Offset: 0x0000325D
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Bounds(Vector3 center, Vector3 size)
		{
			this.m_Center = center;
			this.m_Extents = size * 0.5f;
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00005078 File Offset: 0x00003278
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public override int GetHashCode()
		{
			return this.center.GetHashCode() ^ (this.extents.GetHashCode() << 2);
		}

		// Token: 0x0600018C RID: 396 RVA: 0x000050B8 File Offset: 0x000032B8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public override bool Equals(object other)
		{
			bool flag = !(other is Bounds);
			return !flag && this.Equals((Bounds)other);
		}

		// Token: 0x0600018D RID: 397 RVA: 0x000050EC File Offset: 0x000032EC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool Equals(Bounds other)
		{
			return this.center.Equals(other.center) && this.extents.Equals(other.extents);
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600018E RID: 398 RVA: 0x00005130 File Offset: 0x00003330
		// (set) Token: 0x0600018F RID: 399 RVA: 0x00005148 File Offset: 0x00003348
		public Vector3 center
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.m_Center;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this.m_Center = value;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000190 RID: 400 RVA: 0x00005154 File Offset: 0x00003354
		// (set) Token: 0x06000191 RID: 401 RVA: 0x00005176 File Offset: 0x00003376
		public Vector3 size
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.m_Extents * 2f;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this.m_Extents = value * 0.5f;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000192 RID: 402 RVA: 0x0000518C File Offset: 0x0000338C
		// (set) Token: 0x06000193 RID: 403 RVA: 0x000051A4 File Offset: 0x000033A4
		public Vector3 extents
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.m_Extents;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this.m_Extents = value;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000194 RID: 404 RVA: 0x000051B0 File Offset: 0x000033B0
		public Vector3 min
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.center - this.extents;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000195 RID: 405 RVA: 0x000051D4 File Offset: 0x000033D4
		public Vector3 max
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this.center + this.extents;
			}
		}

		// Token: 0x06000196 RID: 406 RVA: 0x000051F8 File Offset: 0x000033F8
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool operator ==(Bounds lhs, Bounds rhs)
		{
			return lhs.center == rhs.center && lhs.extents == rhs.extents;
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00005238 File Offset: 0x00003438
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool operator !=(Bounds lhs, Bounds rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00005254 File Offset: 0x00003454
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void SetMinMax(Vector3 min, Vector3 max)
		{
			this.extents = (max - min) * 0.5f;
			this.center = min + this.extents;
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00005282 File Offset: 0x00003482
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Encapsulate(Vector3 point)
		{
			this.SetMinMax(Vector3.Min(this.min, point), Vector3.Max(this.max, point));
		}

		// Token: 0x0600019A RID: 410 RVA: 0x000052A4 File Offset: 0x000034A4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public override string ToString()
		{
			return this.ToString(null, null);
		}

		// Token: 0x0600019B RID: 411 RVA: 0x000052C0 File Offset: 0x000034C0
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
			return UnityString.Format("Center: {0}, Extents: {1}", new object[]
			{
				this.m_Center.ToString(format, formatProvider),
				this.m_Extents.ToString(format, formatProvider)
			});
		}

		// Token: 0x0400019E RID: 414
		private Vector3 m_Center;

		// Token: 0x0400019F RID: 415
		[NativeName("m_Extent")]
		private Vector3 m_Extents;
	}
}
