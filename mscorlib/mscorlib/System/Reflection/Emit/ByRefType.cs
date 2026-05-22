using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	// Token: 0x02000653 RID: 1619
	[StructLayout(0)]
	internal class ByRefType : SymbolType
	{
		// Token: 0x060031BE RID: 12734 RVA: 0x000B9A25 File Offset: 0x000B7C25
		internal ByRefType(Type elementType)
			: base(elementType)
		{
		}

		// Token: 0x060031BF RID: 12735 RVA: 0x000B9A2E File Offset: 0x000B7C2E
		internal override Type InternalResolve()
		{
			return this.m_baseType.InternalResolve().MakeByRefType();
		}

		// Token: 0x060031C0 RID: 12736 RVA: 0x0000C9CD File Offset: 0x0000ABCD
		protected override bool IsByRefImpl()
		{
			return true;
		}

		// Token: 0x060031C1 RID: 12737 RVA: 0x000B9A40 File Offset: 0x000B7C40
		internal override string FormatName(string elementName)
		{
			if (elementName == null)
			{
				return null;
			}
			return elementName + "&";
		}

		// Token: 0x060031C2 RID: 12738 RVA: 0x000B9A52 File Offset: 0x000B7C52
		public override Type MakeArrayType()
		{
			throw new ArgumentException("Cannot create an array type of a byref type");
		}

		// Token: 0x060031C3 RID: 12739 RVA: 0x000B9A52 File Offset: 0x000B7C52
		public override Type MakeArrayType(int rank)
		{
			throw new ArgumentException("Cannot create an array type of a byref type");
		}

		// Token: 0x060031C4 RID: 12740 RVA: 0x000B9A5E File Offset: 0x000B7C5E
		public override Type MakeByRefType()
		{
			throw new ArgumentException("Cannot create a byref type of an already byref type");
		}

		// Token: 0x060031C5 RID: 12741 RVA: 0x000B9A6A File Offset: 0x000B7C6A
		public override Type MakePointerType()
		{
			throw new ArgumentException("Cannot create a pointer type of a byref type");
		}
	}
}
