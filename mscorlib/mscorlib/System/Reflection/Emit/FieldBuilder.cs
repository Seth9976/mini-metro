using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Unity;

namespace System.Reflection.Emit
{
	/// <summary>Defines and represents a field. This class cannot be inherited.</summary>
	// Token: 0x0200065B RID: 1627
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.None)]
	[ComDefaultInterface(typeof(_FieldBuilder))]
	[StructLayout(0)]
	public sealed class FieldBuilder : FieldInfo, _FieldBuilder
	{
		// Token: 0x06003222 RID: 12834 RVA: 0x000BA368 File Offset: 0x000B8568
		internal FieldBuilder(TypeBuilder tb, string fieldName, Type type, FieldAttributes attributes, Type[] modReq, Type[] modOpt)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			this.attrs = attributes;
			this.name = fieldName;
			this.type = type;
			this.modReq = modReq;
			this.modOpt = modOpt;
			this.offset = -1;
			this.typeb = tb;
			((ModuleBuilder)tb.Module).RegisterToken(this, this.GetToken().Token);
		}

		/// <summary>Indicates the attributes of this field. This property is read-only.</summary>
		/// <returns>The attributes of this field.</returns>
		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x06003223 RID: 12835 RVA: 0x000BA3E2 File Offset: 0x000B85E2
		public override FieldAttributes Attributes
		{
			get
			{
				return this.attrs;
			}
		}

		/// <summary>Indicates a reference to the <see cref="T:System.Type" /> object for the type that declares this field. This property is read-only.</summary>
		/// <returns>A reference to the <see cref="T:System.Type" /> object for the type that declares this field.</returns>
		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x06003224 RID: 12836 RVA: 0x000BA3EA File Offset: 0x000B85EA
		public override Type DeclaringType
		{
			get
			{
				return this.typeb;
			}
		}

		/// <summary>Indicates the internal metadata handle for this field. This property is read-only.</summary>
		/// <returns>The internal metadata handle for this field.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not supported. </exception>
		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x06003225 RID: 12837 RVA: 0x000BA3F2 File Offset: 0x000B85F2
		public override RuntimeFieldHandle FieldHandle
		{
			get
			{
				throw this.CreateNotSupportedException();
			}
		}

		/// <summary>Indicates the <see cref="T:System.Type" /> object that represents the type of this field. This property is read-only.</summary>
		/// <returns>The <see cref="T:System.Type" /> object that represents the type of this field.</returns>
		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x06003226 RID: 12838 RVA: 0x000BA3FA File Offset: 0x000B85FA
		public override Type FieldType
		{
			get
			{
				return this.type;
			}
		}

		/// <summary>Indicates the name of this field. This property is read-only.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the name of this field.</returns>
		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x06003227 RID: 12839 RVA: 0x000BA402 File Offset: 0x000B8602
		public override string Name
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>Indicates the reference to the <see cref="T:System.Type" /> object from which this object was obtained. This property is read-only.</summary>
		/// <returns>A reference to the <see cref="T:System.Type" /> object from which this instance was obtained.</returns>
		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x06003228 RID: 12840 RVA: 0x000BA3EA File Offset: 0x000B85EA
		public override Type ReflectedType
		{
			get
			{
				return this.typeb;
			}
		}

		/// <summary>Returns all the custom attributes defined for this field.</summary>
		/// <returns>An array of type <see cref="T:System.Object" /> representing all the custom attributes of the constructor represented by this <see cref="T:System.Reflection.Emit.FieldBuilder" /> instance.</returns>
		/// <param name="inherit">Controls inheritance of custom attributes from base classes. </param>
		/// <exception cref="T:System.NotSupportedException">This method is not supported. </exception>
		// Token: 0x06003229 RID: 12841 RVA: 0x000BA40A File Offset: 0x000B860A
		public override object[] GetCustomAttributes(bool inherit)
		{
			if (this.typeb.is_created)
			{
				return MonoCustomAttrs.GetCustomAttributes(this, inherit);
			}
			throw this.CreateNotSupportedException();
		}

		/// <summary>Returns all the custom attributes defined for this field identified by the given type.</summary>
		/// <returns>An array of type <see cref="T:System.Object" /> representing all the custom attributes of the constructor represented by this <see cref="T:System.Reflection.Emit.FieldBuilder" /> instance.</returns>
		/// <param name="attributeType">The custom attribute type. </param>
		/// <param name="inherit">Controls inheritance of custom attributes from base classes. </param>
		/// <exception cref="T:System.NotSupportedException">This method is not supported. </exception>
		// Token: 0x0600322A RID: 12842 RVA: 0x000BA427 File Offset: 0x000B8627
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			if (this.typeb.is_created)
			{
				return MonoCustomAttrs.GetCustomAttributes(this, attributeType, inherit);
			}
			throw this.CreateNotSupportedException();
		}

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x0600322B RID: 12843 RVA: 0x000BA445 File Offset: 0x000B8645
		public override int MetadataToken
		{
			get
			{
				return ((ModuleBuilder)this.typeb.Module).GetToken(this);
			}
		}

		/// <summary>Returns the token representing this field.</summary>
		/// <returns>Returns the <see cref="T:System.Reflection.Emit.FieldToken" /> object that represents the token for this field.</returns>
		// Token: 0x0600322C RID: 12844 RVA: 0x000BA45D File Offset: 0x000B865D
		public FieldToken GetToken()
		{
			return new FieldToken(this.MetadataToken);
		}

		/// <summary>Retrieves the value of the field supported by the given object.</summary>
		/// <returns>An <see cref="T:System.Object" /> containing the value of the field reflected by this instance.</returns>
		/// <param name="obj">The object on which to access the field. </param>
		/// <exception cref="T:System.NotSupportedException">This method is not supported. </exception>
		// Token: 0x0600322D RID: 12845 RVA: 0x000BA3F2 File Offset: 0x000B85F2
		public override object GetValue(object obj)
		{
			throw this.CreateNotSupportedException();
		}

		/// <summary>Indicates whether an attribute having the specified type is defined on a field.</summary>
		/// <returns>true if one or more instance of <paramref name="attributeType" /> is defined on this field; otherwise, false.</returns>
		/// <param name="attributeType">The type of the attribute. </param>
		/// <param name="inherit">Controls inheritance of custom attributes from base classes. </param>
		/// <exception cref="T:System.NotSupportedException">This method is not currently supported. Retrieve the field using <see cref="M:System.Type.GetField(System.String,System.Reflection.BindingFlags)" /> and call <see cref="M:System.Reflection.MemberInfo.IsDefined(System.Type,System.Boolean)" /> on the returned <see cref="T:System.Reflection.FieldInfo" />. </exception>
		// Token: 0x0600322E RID: 12846 RVA: 0x000BA3F2 File Offset: 0x000B85F2
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			throw this.CreateNotSupportedException();
		}

		// Token: 0x0600322F RID: 12847 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		internal override int GetFieldOffset()
		{
			return 0;
		}

		// Token: 0x06003230 RID: 12848 RVA: 0x000BA46A File Offset: 0x000B866A
		internal void SetRVAData(byte[] data)
		{
			this.rva_data = (byte[])data.Clone();
		}

		/// <summary>Sets the value of the field supported by the given object.</summary>
		/// <param name="obj">The object on which to access the field. </param>
		/// <param name="val">The value to assign to the field. </param>
		/// <param name="invokeAttr">A member of IBinder that specifies the type of binding that is desired (for example, IBinder.CreateInstance, IBinder.ExactBinding). </param>
		/// <param name="binder">A set of properties and enabling for binding, coercion of argument types, and invocation of members using reflection. If binder is null, then IBinder.DefaultBinding is used. </param>
		/// <param name="culture">The software preferences of a particular culture. </param>
		/// <exception cref="T:System.NotSupportedException">This method is not supported. </exception>
		// Token: 0x06003231 RID: 12849 RVA: 0x000BA3F2 File Offset: 0x000B85F2
		public override void SetValue(object obj, object val, BindingFlags invokeAttr, Binder binder, CultureInfo culture)
		{
			throw this.CreateNotSupportedException();
		}

		// Token: 0x06003232 RID: 12850 RVA: 0x000B84C2 File Offset: 0x000B66C2
		private Exception CreateNotSupportedException()
		{
			return new NotSupportedException("The invoked member is not supported in a dynamic module.");
		}

		// Token: 0x06003233 RID: 12851 RVA: 0x000BA480 File Offset: 0x000B8680
		internal void ResolveUserTypes()
		{
			this.type = TypeBuilder.ResolveUserType(this.type);
			TypeBuilder.ResolveUserTypes(this.modReq);
			TypeBuilder.ResolveUserTypes(this.modOpt);
			if (this.marshal_info != null)
			{
				this.marshal_info.marshaltyperef = TypeBuilder.ResolveUserType(this.marshal_info.marshaltyperef);
			}
		}

		// Token: 0x06003234 RID: 12852 RVA: 0x000BA4D8 File Offset: 0x000B86D8
		internal FieldInfo RuntimeResolve()
		{
			RuntimeTypeHandle runtimeTypeHandle = new RuntimeTypeHandle(this.typeb.CreateType() as RuntimeType);
			return FieldInfo.GetFieldFromHandle(this.handle, runtimeTypeHandle);
		}

		/// <summary>Gets the module in which the type that contains this field is being defined.</summary>
		/// <returns>A <see cref="T:System.Reflection.Module" /> that represents the dynamic module in which this field is being defined.</returns>
		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x06003235 RID: 12853 RVA: 0x000BA508 File Offset: 0x000B8708
		public override Module Module
		{
			get
			{
				return base.Module;
			}
		}

		// Token: 0x06003236 RID: 12854 RVA: 0x00017FA9 File Offset: 0x000161A9
		internal FieldBuilder()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04001A29 RID: 6697
		private FieldAttributes attrs;

		// Token: 0x04001A2A RID: 6698
		private Type type;

		// Token: 0x04001A2B RID: 6699
		private string name;

		// Token: 0x04001A2C RID: 6700
		private object def_value;

		// Token: 0x04001A2D RID: 6701
		private int offset;

		// Token: 0x04001A2E RID: 6702
		internal TypeBuilder typeb;

		// Token: 0x04001A2F RID: 6703
		private byte[] rva_data;

		// Token: 0x04001A30 RID: 6704
		private CustomAttributeBuilder[] cattrs;

		// Token: 0x04001A31 RID: 6705
		private UnmanagedMarshal marshal_info;

		// Token: 0x04001A32 RID: 6706
		private RuntimeFieldHandle handle;

		// Token: 0x04001A33 RID: 6707
		private Type[] modReq;

		// Token: 0x04001A34 RID: 6708
		private Type[] modOpt;
	}
}
