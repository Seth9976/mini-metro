using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	/// <summary>Represents an exception handler in a byte array of IL to be passed to a method such as <see cref="M:System.Reflection.Emit.MethodBuilder.SetMethodBody(System.Byte[],System.Int32,System.Byte[],System.Collections.Generic.IEnumerable{System.Reflection.Emit.ExceptionHandler},System.Collections.Generic.IEnumerable{System.Int32})" />.</summary>
	// Token: 0x02000647 RID: 1607
	[ComVisible(false)]
	public readonly struct ExceptionHandler : IEquatable<ExceptionHandler>
	{
		/// <summary>Gets the token of the exception type handled by this handler.</summary>
		/// <returns>The token of the exception type handled by this handler, or 0 if none exists.</returns>
		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x060030E4 RID: 12516 RVA: 0x000B706B File Offset: 0x000B526B
		public int ExceptionTypeToken
		{
			get
			{
				return this.m_exceptionClass;
			}
		}

		/// <summary>Gets the byte offset at which the code that is protected by this exception handler begins.</summary>
		/// <returns>The byte offset at which the code that is protected by this exception handler begins.</returns>
		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x060030E5 RID: 12517 RVA: 0x000B7073 File Offset: 0x000B5273
		public int TryOffset
		{
			get
			{
				return this.m_tryStartOffset;
			}
		}

		/// <summary>Gets the length, in bytes, of the code protected by this exception handler.</summary>
		/// <returns>The length, in bytes, of the code protected by this exception handler.</returns>
		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x060030E6 RID: 12518 RVA: 0x000B707B File Offset: 0x000B527B
		public int TryLength
		{
			get
			{
				return this.m_tryEndOffset - this.m_tryStartOffset;
			}
		}

		/// <summary>Gets the byte offset at which the filter code for the exception handler begins.</summary>
		/// <returns>The byte offset at which the filter code begins, or 0 if no filter  is present.</returns>
		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x060030E7 RID: 12519 RVA: 0x000B708A File Offset: 0x000B528A
		public int FilterOffset
		{
			get
			{
				return this.m_filterOffset;
			}
		}

		/// <summary>Gets the byte offset of the first instruction of the exception handler.</summary>
		/// <returns>The byte offset of the first instruction of the exception handler.</returns>
		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x060030E8 RID: 12520 RVA: 0x000B7092 File Offset: 0x000B5292
		public int HandlerOffset
		{
			get
			{
				return this.m_handlerStartOffset;
			}
		}

		/// <summary>Gets the length, in bytes, of the exception handler.</summary>
		/// <returns>The length, in bytes, of the exception handler.</returns>
		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x060030E9 RID: 12521 RVA: 0x000B709A File Offset: 0x000B529A
		public int HandlerLength
		{
			get
			{
				return this.m_handlerEndOffset - this.m_handlerStartOffset;
			}
		}

		/// <summary>Gets a value that represents the kind of exception handler this object represents.</summary>
		/// <returns>One of the enumeration values that specifies the kind of exception handler.</returns>
		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x060030EA RID: 12522 RVA: 0x000B70A9 File Offset: 0x000B52A9
		public ExceptionHandlingClauseOptions Kind
		{
			get
			{
				return this.m_kind;
			}
		}

		// Token: 0x060030EB RID: 12523 RVA: 0x000B70B1 File Offset: 0x000B52B1
		public override int GetHashCode()
		{
			return this.m_exceptionClass ^ this.m_tryStartOffset ^ this.m_tryEndOffset ^ this.m_filterOffset ^ this.m_handlerStartOffset ^ this.m_handlerEndOffset ^ (int)this.m_kind;
		}

		/// <summary>Indicates whether this instance of the <see cref="T:System.Reflection.Emit.ExceptionHandler" /> object is equal to a specified object.</summary>
		/// <returns>true if <paramref name="obj" /> and this instance are equal; otherwise, false.</returns>
		/// <param name="obj">The object to compare this instance to.</param>
		// Token: 0x060030EC RID: 12524 RVA: 0x000B70E3 File Offset: 0x000B52E3
		public override bool Equals(object obj)
		{
			return obj is ExceptionHandler && this.Equals((ExceptionHandler)obj);
		}

		/// <summary>Indicates whether this instance of the <see cref="T:System.Reflection.Emit.ExceptionHandler" /> object is equal to another <see cref="T:System.Reflection.Emit.ExceptionHandler" /> object.</summary>
		/// <returns>true if <paramref name="other" /> and this instance are equal; otherwise, false.</returns>
		/// <param name="other">The exception handler object to compare this instance to.</param>
		// Token: 0x060030ED RID: 12525 RVA: 0x000B70FC File Offset: 0x000B52FC
		public bool Equals(ExceptionHandler other)
		{
			return other.m_exceptionClass == this.m_exceptionClass && other.m_tryStartOffset == this.m_tryStartOffset && other.m_tryEndOffset == this.m_tryEndOffset && other.m_filterOffset == this.m_filterOffset && other.m_handlerStartOffset == this.m_handlerStartOffset && other.m_handlerEndOffset == this.m_handlerEndOffset && other.m_kind == this.m_kind;
		}

		// Token: 0x040019A2 RID: 6562
		internal readonly int m_exceptionClass;

		// Token: 0x040019A3 RID: 6563
		internal readonly int m_tryStartOffset;

		// Token: 0x040019A4 RID: 6564
		internal readonly int m_tryEndOffset;

		// Token: 0x040019A5 RID: 6565
		internal readonly int m_filterOffset;

		// Token: 0x040019A6 RID: 6566
		internal readonly int m_handlerStartOffset;

		// Token: 0x040019A7 RID: 6567
		internal readonly int m_handlerEndOffset;

		// Token: 0x040019A8 RID: 6568
		internal readonly ExceptionHandlingClauseOptions m_kind;
	}
}
