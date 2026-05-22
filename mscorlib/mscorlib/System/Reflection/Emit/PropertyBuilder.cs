using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Unity;

namespace System.Reflection.Emit
{
	/// <summary>Defines the properties for a type.</summary>
	// Token: 0x02000674 RID: 1652
	[ComDefaultInterface(typeof(_PropertyBuilder))]
	[ClassInterface(ClassInterfaceType.None)]
	[ComVisible(true)]
	[StructLayout(0)]
	public sealed class PropertyBuilder : PropertyInfo, _PropertyBuilder
	{
		// Token: 0x060033CE RID: 13262 RVA: 0x000C10A8 File Offset: 0x000BF2A8
		internal PropertyBuilder(TypeBuilder tb, string name, PropertyAttributes attributes, CallingConventions callingConvention, Type returnType, Type[] returnModReq, Type[] returnModOpt, Type[] parameterTypes, Type[][] paramModReq, Type[][] paramModOpt)
		{
			this.name = name;
			this.attrs = attributes;
			this.callingConvention = callingConvention;
			this.type = returnType;
			this.returnModReq = returnModReq;
			this.returnModOpt = returnModOpt;
			this.paramModReq = paramModReq;
			this.paramModOpt = paramModOpt;
			if (parameterTypes != null)
			{
				this.parameters = new Type[parameterTypes.Length];
				Array.Copy(parameterTypes, this.parameters, this.parameters.Length);
			}
			this.typeb = tb;
			this.table_idx = tb.get_next_table_index(this, 23, 1);
		}

		/// <summary>Gets a value indicating whether the property can be read.</summary>
		/// <returns>true if this property can be read; otherwise, false.</returns>
		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x060033CF RID: 13263 RVA: 0x000C1138 File Offset: 0x000BF338
		public override bool CanRead
		{
			get
			{
				return this.get_method != null;
			}
		}

		/// <summary>Gets a value indicating whether the property can be written to.</summary>
		/// <returns>true if this property can be written to; otherwise, false.</returns>
		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x060033D0 RID: 13264 RVA: 0x000C1146 File Offset: 0x000BF346
		public override bool CanWrite
		{
			get
			{
				return this.set_method != null;
			}
		}

		/// <summary>Gets the class that declares this member.</summary>
		/// <returns>The Type object for the class that declares this member.</returns>
		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x060033D1 RID: 13265 RVA: 0x000C1154 File Offset: 0x000BF354
		public override Type DeclaringType
		{
			get
			{
				return this.typeb;
			}
		}

		/// <summary>Gets the name of this member.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the name of this member.</returns>
		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x060033D2 RID: 13266 RVA: 0x000C115C File Offset: 0x000BF35C
		public override string Name
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>Gets the type of the field of this property.</summary>
		/// <returns>The type of this property.</returns>
		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x060033D3 RID: 13267 RVA: 0x000C1164 File Offset: 0x000BF364
		public override Type PropertyType
		{
			get
			{
				return this.type;
			}
		}

		/// <summary>Gets the class object that was used to obtain this instance of MemberInfo.</summary>
		/// <returns>The Type object through which this MemberInfo object was obtained.</returns>
		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x060033D4 RID: 13268 RVA: 0x000C1154 File Offset: 0x000BF354
		public override Type ReflectedType
		{
			get
			{
				return this.typeb;
			}
		}

		/// <summary>Returns an array of all the custom attributes for this property.</summary>
		/// <returns>An array of all the custom attributes.</returns>
		/// <param name="inherit">If true, walks up this property's inheritance chain to find the custom attributes </param>
		/// <exception cref="T:System.NotSupportedException">This method is not supported. </exception>
		// Token: 0x060033D5 RID: 13269 RVA: 0x000C116C File Offset: 0x000BF36C
		public override object[] GetCustomAttributes(bool inherit)
		{
			throw this.not_supported();
		}

		/// <summary>Returns an array of custom attributes identified by <see cref="T:System.Type" />.</summary>
		/// <returns>An array of custom attributes defined on this reflected member, or null if no attributes are defined on this member.</returns>
		/// <param name="attributeType">An array of custom attributes identified by type. </param>
		/// <param name="inherit">If true, walks up this property's inheritance chain to find the custom attributes. </param>
		/// <exception cref="T:System.NotSupportedException">This method is not supported. </exception>
		// Token: 0x060033D6 RID: 13270 RVA: 0x000C116C File Offset: 0x000BF36C
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			throw this.not_supported();
		}

		/// <summary>Returns the public and non-public get accessor for this property.</summary>
		/// <returns>A MethodInfo object representing the get accessor for this property, if <paramref name="nonPublic" /> is true. Returns null if <paramref name="nonPublic" /> is false and the get accessor is non-public, or if <paramref name="nonPublic" /> is true but no get accessors exist.</returns>
		/// <param name="nonPublic">Indicates whether non-public get accessors should be returned. true if non-public methods are to be included; otherwise, false. </param>
		// Token: 0x060033D7 RID: 13271 RVA: 0x000C1174 File Offset: 0x000BF374
		public override MethodInfo GetGetMethod(bool nonPublic)
		{
			return this.get_method;
		}

		/// <summary>Returns an array of all the index parameters for the property.</summary>
		/// <returns>An array of type ParameterInfo containing the parameters for the indexes.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not supported. </exception>
		// Token: 0x060033D8 RID: 13272 RVA: 0x000C116C File Offset: 0x000BF36C
		public override ParameterInfo[] GetIndexParameters()
		{
			throw this.not_supported();
		}

		/// <summary>Returns the set accessor for this property.</summary>
		/// <returns>Value Condition A <see cref="T:System.Reflection.MethodInfo" /> object representing the Set method for this property. The set accessor is public.<paramref name="nonPublic" /> is true and non-public methods can be returned. null <paramref name="nonPublic" /> is true, but the property is read-only.<paramref name="nonPublic" /> is false and the set accessor is non-public. </returns>
		/// <param name="nonPublic">Indicates whether the accessor should be returned if it is non-public. true if non-public methods are to be included; otherwise, false. </param>
		// Token: 0x060033D9 RID: 13273 RVA: 0x000C117C File Offset: 0x000BF37C
		public override MethodInfo GetSetMethod(bool nonPublic)
		{
			return this.set_method;
		}

		/// <summary>Gets the value of the indexed property by calling the property's getter method.</summary>
		/// <returns>The value of the specified indexed property.</returns>
		/// <param name="obj">The object whose property value will be returned. </param>
		/// <param name="index">Optional index values for indexed properties. This value should be null for non-indexed properties. </param>
		/// <exception cref="T:System.NotSupportedException">This method is not supported. </exception>
		// Token: 0x060033DA RID: 13274 RVA: 0x0000823E File Offset: 0x0000643E
		public override object GetValue(object obj, object[] index)
		{
			return null;
		}

		/// <summary>Gets the value of a property having the specified binding, index, and CultureInfo.</summary>
		/// <returns>The property value for <paramref name="obj" />.</returns>
		/// <param name="obj">The object whose property value will be returned. </param>
		/// <param name="invokeAttr">The invocation attribute. This must be a bit flag from BindingFlags : InvokeMethod, CreateInstance, Static, GetField, SetField, GetProperty, or SetProperty. A suitable invocation attribute must be specified. If a static member is to be invoked, the Static flag of BindingFlags must be set. </param>
		/// <param name="binder">An object that enables the binding, coercion of argument types, invocation of members, and retrieval of MemberInfo objects using reflection. If <paramref name="binder" /> is null, the default binder is used. </param>
		/// <param name="index">Optional index values for indexed properties. This value should be null for non-indexed properties. </param>
		/// <param name="culture">The CultureInfo object that represents the culture for which the resource is to be localized. Note that if the resource is not localized for this culture, the CultureInfo.Parent method will be called successively in search of a match. If this value is null, the CultureInfo is obtained from the CultureInfo.CurrentUICulture property. </param>
		/// <exception cref="T:System.NotSupportedException">This method is not supported. </exception>
		// Token: 0x060033DB RID: 13275 RVA: 0x000C116C File Offset: 0x000BF36C
		public override object GetValue(object obj, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture)
		{
			throw this.not_supported();
		}

		/// <summary>Indicates whether one or more instance of <paramref name="attributeType" /> is defined on this property.</summary>
		/// <returns>true if one or more instance of <paramref name="attributeType" /> is defined on this property; otherwise false.</returns>
		/// <param name="attributeType">The Type object to which the custom attributes are applied. </param>
		/// <param name="inherit">Specifies whether to walk up this property's inheritance chain to find the custom attributes. </param>
		/// <exception cref="T:System.NotSupportedException">This method is not supported. </exception>
		// Token: 0x060033DC RID: 13276 RVA: 0x000C116C File Offset: 0x000BF36C
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			throw this.not_supported();
		}

		/// <summary>Sets the method that gets the property value.</summary>
		/// <param name="mdBuilder">A MethodBuilder object that represents the method that gets the property value. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="mdBuilder" /> is null. </exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <see cref="M:System.Reflection.Emit.TypeBuilder.CreateType" /> has been called on the enclosing type. </exception>
		// Token: 0x060033DD RID: 13277 RVA: 0x000C1184 File Offset: 0x000BF384
		public void SetGetMethod(MethodBuilder mdBuilder)
		{
			this.get_method = mdBuilder;
		}

		/// <summary>Sets the value of the property with optional index values for index properties.</summary>
		/// <param name="obj">The object whose property value will be set. </param>
		/// <param name="value">The new value for this property. </param>
		/// <param name="index">Optional index values for indexed properties. This value should be null for non-indexed properties. </param>
		/// <exception cref="T:System.NotSupportedException">This method is not supported. </exception>
		// Token: 0x060033DE RID: 13278 RVA: 0x00002BF5 File Offset: 0x00000DF5
		public override void SetValue(object obj, object value, object[] index)
		{
		}

		/// <summary>Sets the property value for the given object to the given value.</summary>
		/// <param name="obj">The object whose property value will be returned. </param>
		/// <param name="value">The new value for this property. </param>
		/// <param name="invokeAttr">The invocation attribute. This must be a bit flag from BindingFlags : InvokeMethod, CreateInstance, Static, GetField, SetField, GetProperty, or SetProperty. A suitable invocation attribute must be specified. If a static member is to be invoked, the Static flag of BindingFlags must be set. </param>
		/// <param name="binder">An object that enables the binding, coercion of argument types, invocation of members, and retrieval of MemberInfo objects using reflection. If <paramref name="binder" /> is null, the default binder is used. </param>
		/// <param name="index">Optional index values for indexed properties. This value should be null for non-indexed properties. </param>
		/// <param name="culture">The CultureInfo object that represents the culture for which the resource is to be localized. Note that if the resource is not localized for this culture, the CultureInfo.Parent method will be called successively in search of a match. If this value is null, the CultureInfo is obtained from the CultureInfo.CurrentUICulture property. </param>
		/// <exception cref="T:System.NotSupportedException">This method is not supported. </exception>
		// Token: 0x060033DF RID: 13279 RVA: 0x00002BF5 File Offset: 0x00000DF5
		public override void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture)
		{
		}

		/// <summary>Gets the module in which the type that declares the current property is being defined.</summary>
		/// <returns>The <see cref="T:System.Reflection.Module" /> in which the type that declares the current property is defined.</returns>
		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x060033E0 RID: 13280 RVA: 0x000BA508 File Offset: 0x000B8708
		public override Module Module
		{
			get
			{
				return base.Module;
			}
		}

		// Token: 0x060033E1 RID: 13281 RVA: 0x000B84C2 File Offset: 0x000B66C2
		private Exception not_supported()
		{
			return new NotSupportedException("The invoked member is not supported in a dynamic module.");
		}

		// Token: 0x060033E2 RID: 13282 RVA: 0x00017FA9 File Offset: 0x000161A9
		internal PropertyBuilder()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04001BB4 RID: 7092
		private PropertyAttributes attrs;

		// Token: 0x04001BB5 RID: 7093
		private string name;

		// Token: 0x04001BB6 RID: 7094
		private Type type;

		// Token: 0x04001BB7 RID: 7095
		private Type[] parameters;

		// Token: 0x04001BB8 RID: 7096
		private CustomAttributeBuilder[] cattrs;

		// Token: 0x04001BB9 RID: 7097
		private object def_value;

		// Token: 0x04001BBA RID: 7098
		private MethodBuilder set_method;

		// Token: 0x04001BBB RID: 7099
		private MethodBuilder get_method;

		// Token: 0x04001BBC RID: 7100
		private int table_idx;

		// Token: 0x04001BBD RID: 7101
		internal TypeBuilder typeb;

		// Token: 0x04001BBE RID: 7102
		private Type[] returnModReq;

		// Token: 0x04001BBF RID: 7103
		private Type[] returnModOpt;

		// Token: 0x04001BC0 RID: 7104
		private Type[][] paramModReq;

		// Token: 0x04001BC1 RID: 7105
		private Type[][] paramModOpt;

		// Token: 0x04001BC2 RID: 7106
		private CallingConventions callingConvention;
	}
}
