using System;
using System.Text;

namespace System.Reflection
{
	// Token: 0x02000615 RID: 1557
	internal sealed class SignatureConstructedGenericType : SignatureType
	{
		// Token: 0x06002DE7 RID: 11751 RVA: 0x000B1A10 File Offset: 0x000AFC10
		internal SignatureConstructedGenericType(Type genericTypeDefinition, Type[] typeArguments)
		{
			if (genericTypeDefinition == null)
			{
				throw new ArgumentNullException("genericTypeDefinition");
			}
			if (typeArguments == null)
			{
				throw new ArgumentNullException("typeArguments");
			}
			typeArguments = (Type[])typeArguments.Clone();
			for (int i = 0; i < typeArguments.Length; i++)
			{
				if (typeArguments[i] == null)
				{
					throw new ArgumentNullException("typeArguments");
				}
			}
			this._genericTypeDefinition = genericTypeDefinition;
			this._genericTypeArguments = typeArguments;
		}

		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x06002DE8 RID: 11752 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public sealed override bool IsGenericTypeDefinition
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002DE9 RID: 11753 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		protected sealed override bool HasElementTypeImpl()
		{
			return false;
		}

		// Token: 0x06002DEA RID: 11754 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		protected sealed override bool IsArrayImpl()
		{
			return false;
		}

		// Token: 0x06002DEB RID: 11755 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		protected sealed override bool IsByRefImpl()
		{
			return false;
		}

		// Token: 0x06002DEC RID: 11756 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		protected sealed override bool IsPointerImpl()
		{
			return false;
		}

		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x06002DED RID: 11757 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public sealed override bool IsSZArray
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x06002DEE RID: 11758 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public sealed override bool IsVariableBoundArray
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x06002DEF RID: 11759 RVA: 0x0000C9CD File Offset: 0x0000ABCD
		public sealed override bool IsConstructedGenericType
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x06002DF0 RID: 11760 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public sealed override bool IsGenericParameter
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x06002DF1 RID: 11761 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public sealed override bool IsGenericMethodParameter
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x06002DF2 RID: 11762 RVA: 0x000B1A84 File Offset: 0x000AFC84
		public sealed override bool ContainsGenericParameters
		{
			get
			{
				for (int i = 0; i < this._genericTypeArguments.Length; i++)
				{
					if (this._genericTypeArguments[i].ContainsGenericParameters)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x06002DF3 RID: 11763 RVA: 0x0000823E File Offset: 0x0000643E
		internal sealed override SignatureType ElementType
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06002DF4 RID: 11764 RVA: 0x000B19FB File Offset: 0x000AFBFB
		public sealed override int GetArrayRank()
		{
			throw new ArgumentException("Must be an array type.");
		}

		// Token: 0x06002DF5 RID: 11765 RVA: 0x000B1AB6 File Offset: 0x000AFCB6
		public sealed override Type GetGenericTypeDefinition()
		{
			return this._genericTypeDefinition;
		}

		// Token: 0x06002DF6 RID: 11766 RVA: 0x000B1ABE File Offset: 0x000AFCBE
		public sealed override Type[] GetGenericArguments()
		{
			return this.GenericTypeArguments;
		}

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x06002DF7 RID: 11767 RVA: 0x000B1AC6 File Offset: 0x000AFCC6
		public sealed override Type[] GenericTypeArguments
		{
			get
			{
				return (Type[])this._genericTypeArguments.Clone();
			}
		}

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x06002DF8 RID: 11768 RVA: 0x00032BE4 File Offset: 0x00030DE4
		public sealed override int GenericParameterPosition
		{
			get
			{
				throw new InvalidOperationException("Method may only be called on a Type for which Type.IsGenericParameter is true.");
			}
		}

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x06002DF9 RID: 11769 RVA: 0x000B1AD8 File Offset: 0x000AFCD8
		public sealed override string Name
		{
			get
			{
				return this._genericTypeDefinition.Name;
			}
		}

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x06002DFA RID: 11770 RVA: 0x000B1AE5 File Offset: 0x000AFCE5
		public sealed override string Namespace
		{
			get
			{
				return this._genericTypeDefinition.Namespace;
			}
		}

		// Token: 0x06002DFB RID: 11771 RVA: 0x000B1AF4 File Offset: 0x000AFCF4
		public sealed override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(this._genericTypeDefinition.ToString());
			stringBuilder.Append('[');
			for (int i = 0; i < this._genericTypeArguments.Length; i++)
			{
				if (i != 0)
				{
					stringBuilder.Append(',');
				}
				stringBuilder.Append(this._genericTypeArguments[i].ToString());
			}
			stringBuilder.Append(']');
			return stringBuilder.ToString();
		}

		// Token: 0x0400185D RID: 6237
		private readonly Type _genericTypeDefinition;

		// Token: 0x0400185E RID: 6238
		private readonly Type[] _genericTypeArguments;
	}
}
