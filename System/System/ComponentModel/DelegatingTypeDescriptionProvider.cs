using System;
using System.Collections;

namespace System.ComponentModel
{
	// Token: 0x020002BF RID: 703
	internal sealed class DelegatingTypeDescriptionProvider : TypeDescriptionProvider
	{
		// Token: 0x060010E3 RID: 4323 RVA: 0x00046593 File Offset: 0x00044793
		internal DelegatingTypeDescriptionProvider(Type type)
		{
			this._type = type;
		}

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x060010E4 RID: 4324 RVA: 0x000465A2 File Offset: 0x000447A2
		internal TypeDescriptionProvider Provider
		{
			get
			{
				return TypeDescriptor.GetProviderRecursive(this._type);
			}
		}

		// Token: 0x060010E5 RID: 4325 RVA: 0x000465AF File Offset: 0x000447AF
		public override object CreateInstance(IServiceProvider provider, Type objectType, Type[] argTypes, object[] args)
		{
			return this.Provider.CreateInstance(provider, objectType, argTypes, args);
		}

		// Token: 0x060010E6 RID: 4326 RVA: 0x000465C1 File Offset: 0x000447C1
		public override IDictionary GetCache(object instance)
		{
			return this.Provider.GetCache(instance);
		}

		// Token: 0x060010E7 RID: 4327 RVA: 0x000465CF File Offset: 0x000447CF
		public override string GetFullComponentName(object component)
		{
			return this.Provider.GetFullComponentName(component);
		}

		// Token: 0x060010E8 RID: 4328 RVA: 0x000465DD File Offset: 0x000447DD
		public override ICustomTypeDescriptor GetExtendedTypeDescriptor(object instance)
		{
			return this.Provider.GetExtendedTypeDescriptor(instance);
		}

		// Token: 0x060010E9 RID: 4329 RVA: 0x000465EB File Offset: 0x000447EB
		protected internal override IExtenderProvider[] GetExtenderProviders(object instance)
		{
			return this.Provider.GetExtenderProviders(instance);
		}

		// Token: 0x060010EA RID: 4330 RVA: 0x000465F9 File Offset: 0x000447F9
		public override Type GetReflectionType(Type objectType, object instance)
		{
			return this.Provider.GetReflectionType(objectType, instance);
		}

		// Token: 0x060010EB RID: 4331 RVA: 0x00046608 File Offset: 0x00044808
		public override Type GetRuntimeType(Type objectType)
		{
			return this.Provider.GetRuntimeType(objectType);
		}

		// Token: 0x060010EC RID: 4332 RVA: 0x00046616 File Offset: 0x00044816
		public override ICustomTypeDescriptor GetTypeDescriptor(Type objectType, object instance)
		{
			return this.Provider.GetTypeDescriptor(objectType, instance);
		}

		// Token: 0x060010ED RID: 4333 RVA: 0x00046625 File Offset: 0x00044825
		public override bool IsSupportedType(Type type)
		{
			return this.Provider.IsSupportedType(type);
		}

		// Token: 0x04000B14 RID: 2836
		private readonly Type _type;
	}
}
