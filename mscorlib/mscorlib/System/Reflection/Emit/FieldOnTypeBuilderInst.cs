using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	// Token: 0x0200065C RID: 1628
	[StructLayout(0)]
	internal class FieldOnTypeBuilderInst : FieldInfo
	{
		// Token: 0x06003237 RID: 12855 RVA: 0x000BA510 File Offset: 0x000B8710
		public FieldOnTypeBuilderInst(TypeBuilderInstantiation instantiation, FieldInfo fb)
		{
			this.instantiation = instantiation;
			this.fb = fb;
		}

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x06003238 RID: 12856 RVA: 0x000BA526 File Offset: 0x000B8726
		public override Type DeclaringType
		{
			get
			{
				return this.instantiation;
			}
		}

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x06003239 RID: 12857 RVA: 0x000BA52E File Offset: 0x000B872E
		public override string Name
		{
			get
			{
				return this.fb.Name;
			}
		}

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x0600323A RID: 12858 RVA: 0x000BA526 File Offset: 0x000B8726
		public override Type ReflectedType
		{
			get
			{
				return this.instantiation;
			}
		}

		// Token: 0x0600323B RID: 12859 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600323C RID: 12860 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public override object[] GetCustomAttributes(bool inherit)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600323D RID: 12861 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600323E RID: 12862 RVA: 0x000BA53B File Offset: 0x000B873B
		public override string ToString()
		{
			return this.fb.FieldType.ToString() + " " + this.Name;
		}

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x0600323F RID: 12863 RVA: 0x000BA55D File Offset: 0x000B875D
		public override FieldAttributes Attributes
		{
			get
			{
				return this.fb.Attributes;
			}
		}

		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x06003240 RID: 12864 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public override RuntimeFieldHandle FieldHandle
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x06003241 RID: 12865 RVA: 0x000B1041 File Offset: 0x000AF241
		public override int MetadataToken
		{
			get
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x06003242 RID: 12866 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public override Type FieldType
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x06003243 RID: 12867 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public override object GetValue(object obj)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003244 RID: 12868 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public override void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003245 RID: 12869 RVA: 0x000BA56A File Offset: 0x000B876A
		internal FieldInfo RuntimeResolve()
		{
			return this.instantiation.RuntimeResolve().GetField(this.fb);
		}

		// Token: 0x04001A35 RID: 6709
		internal TypeBuilderInstantiation instantiation;

		// Token: 0x04001A36 RID: 6710
		internal FieldInfo fb;
	}
}
