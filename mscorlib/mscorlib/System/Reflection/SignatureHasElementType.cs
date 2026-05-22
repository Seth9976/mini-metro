using System;

namespace System.Reflection
{
	// Token: 0x02000616 RID: 1558
	internal abstract class SignatureHasElementType : SignatureType
	{
		// Token: 0x06002DFC RID: 11772 RVA: 0x000B1B64 File Offset: 0x000AFD64
		protected SignatureHasElementType(SignatureType elementType)
		{
			this._elementType = elementType;
		}

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x06002DFD RID: 11773 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public sealed override bool IsGenericTypeDefinition
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002DFE RID: 11774 RVA: 0x0000C9CD File Offset: 0x0000ABCD
		protected sealed override bool HasElementTypeImpl()
		{
			return true;
		}

		// Token: 0x06002DFF RID: 11775
		protected abstract override bool IsArrayImpl();

		// Token: 0x06002E00 RID: 11776
		protected abstract override bool IsByRefImpl();

		// Token: 0x06002E01 RID: 11777
		protected abstract override bool IsPointerImpl();

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x06002E02 RID: 11778
		public abstract override bool IsSZArray { get; }

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x06002E03 RID: 11779
		public abstract override bool IsVariableBoundArray { get; }

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x06002E04 RID: 11780 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public sealed override bool IsConstructedGenericType
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x06002E05 RID: 11781 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public sealed override bool IsGenericParameter
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x06002E06 RID: 11782 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public sealed override bool IsGenericMethodParameter
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x06002E07 RID: 11783 RVA: 0x000B1B73 File Offset: 0x000AFD73
		public sealed override bool ContainsGenericParameters
		{
			get
			{
				return this._elementType.ContainsGenericParameters;
			}
		}

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x06002E08 RID: 11784 RVA: 0x000B1B80 File Offset: 0x000AFD80
		internal sealed override SignatureType ElementType
		{
			get
			{
				return this._elementType;
			}
		}

		// Token: 0x06002E09 RID: 11785
		public abstract override int GetArrayRank();

		// Token: 0x06002E0A RID: 11786 RVA: 0x000B1B88 File Offset: 0x000AFD88
		public sealed override Type GetGenericTypeDefinition()
		{
			throw new InvalidOperationException("This operation is only valid on generic types.");
		}

		// Token: 0x06002E0B RID: 11787 RVA: 0x000B1B94 File Offset: 0x000AFD94
		public sealed override Type[] GetGenericArguments()
		{
			return Array.Empty<Type>();
		}

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x06002E0C RID: 11788 RVA: 0x000B1B94 File Offset: 0x000AFD94
		public sealed override Type[] GenericTypeArguments
		{
			get
			{
				return Array.Empty<Type>();
			}
		}

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x06002E0D RID: 11789 RVA: 0x00032BE4 File Offset: 0x00030DE4
		public sealed override int GenericParameterPosition
		{
			get
			{
				throw new InvalidOperationException("Method may only be called on a Type for which Type.IsGenericParameter is true.");
			}
		}

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x06002E0E RID: 11790 RVA: 0x000B1B9B File Offset: 0x000AFD9B
		public sealed override string Name
		{
			get
			{
				return this._elementType.Name + this.Suffix;
			}
		}

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x06002E0F RID: 11791 RVA: 0x000B1BB3 File Offset: 0x000AFDB3
		public sealed override string Namespace
		{
			get
			{
				return this._elementType.Namespace;
			}
		}

		// Token: 0x06002E10 RID: 11792 RVA: 0x000B1BC0 File Offset: 0x000AFDC0
		public sealed override string ToString()
		{
			return this._elementType.ToString() + this.Suffix;
		}

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x06002E11 RID: 11793
		protected abstract string Suffix { get; }

		// Token: 0x0400185F RID: 6239
		private readonly SignatureType _elementType;
	}
}
