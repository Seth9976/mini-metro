using System;
using System.Collections.Generic;

namespace System.ComponentModel
{
	// Token: 0x020002CC RID: 716
	internal sealed class ExtendedPropertyDescriptor : PropertyDescriptor
	{
		// Token: 0x0600115C RID: 4444 RVA: 0x00047440 File Offset: 0x00045640
		public ExtendedPropertyDescriptor(ReflectPropertyDescriptor extenderInfo, Type receiverType, IExtenderProvider provider, Attribute[] attributes)
			: base(extenderInfo, attributes)
		{
			List<Attribute> list = new List<Attribute>(this.AttributeArray);
			list.Add(ExtenderProvidedPropertyAttribute.Create(extenderInfo, receiverType, provider));
			if (extenderInfo.IsReadOnly)
			{
				list.Add(ReadOnlyAttribute.Yes);
			}
			Attribute[] array = new Attribute[list.Count];
			list.CopyTo(array, 0);
			this.AttributeArray = array;
			this._extenderInfo = extenderInfo;
			this._provider = provider;
		}

		// Token: 0x0600115D RID: 4445 RVA: 0x000474AC File Offset: 0x000456AC
		public ExtendedPropertyDescriptor(PropertyDescriptor extender, Attribute[] attributes)
			: base(extender, attributes)
		{
			ExtenderProvidedPropertyAttribute extenderProvidedPropertyAttribute = extender.Attributes[typeof(ExtenderProvidedPropertyAttribute)] as ExtenderProvidedPropertyAttribute;
			ReflectPropertyDescriptor reflectPropertyDescriptor = extenderProvidedPropertyAttribute.ExtenderProperty as ReflectPropertyDescriptor;
			this._extenderInfo = reflectPropertyDescriptor;
			this._provider = extenderProvidedPropertyAttribute.Provider;
		}

		// Token: 0x0600115E RID: 4446 RVA: 0x000474FB File Offset: 0x000456FB
		public override bool CanResetValue(object comp)
		{
			return this._extenderInfo.ExtenderCanResetValue(this._provider, comp);
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x0600115F RID: 4447 RVA: 0x0004750F File Offset: 0x0004570F
		public override Type ComponentType
		{
			get
			{
				return this._extenderInfo.ComponentType;
			}
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06001160 RID: 4448 RVA: 0x0004751C File Offset: 0x0004571C
		public override bool IsReadOnly
		{
			get
			{
				return this.Attributes[typeof(ReadOnlyAttribute)].Equals(ReadOnlyAttribute.Yes);
			}
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06001161 RID: 4449 RVA: 0x0004753D File Offset: 0x0004573D
		public override Type PropertyType
		{
			get
			{
				return this._extenderInfo.ExtenderGetType(this._provider);
			}
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06001162 RID: 4450 RVA: 0x00047550 File Offset: 0x00045750
		public override string DisplayName
		{
			get
			{
				string text = base.DisplayName;
				DisplayNameAttribute displayNameAttribute = this.Attributes[typeof(DisplayNameAttribute)] as DisplayNameAttribute;
				if (displayNameAttribute == null || displayNameAttribute.IsDefaultAttribute())
				{
					ISite site = MemberDescriptor.GetSite(this._provider);
					string text2 = ((site != null) ? site.Name : null);
					if (text2 != null && text2.Length > 0)
					{
						text = string.Format("{0} on {1}", text, text2);
					}
				}
				return text;
			}
		}

		// Token: 0x06001163 RID: 4451 RVA: 0x000475BC File Offset: 0x000457BC
		public override object GetValue(object comp)
		{
			return this._extenderInfo.ExtenderGetValue(this._provider, comp);
		}

		// Token: 0x06001164 RID: 4452 RVA: 0x000475D0 File Offset: 0x000457D0
		public override void ResetValue(object comp)
		{
			this._extenderInfo.ExtenderResetValue(this._provider, comp, this);
		}

		// Token: 0x06001165 RID: 4453 RVA: 0x000475E5 File Offset: 0x000457E5
		public override void SetValue(object component, object value)
		{
			this._extenderInfo.ExtenderSetValue(this._provider, component, value, this);
		}

		// Token: 0x06001166 RID: 4454 RVA: 0x000475FB File Offset: 0x000457FB
		public override bool ShouldSerializeValue(object comp)
		{
			return this._extenderInfo.ExtenderShouldSerializeValue(this._provider, comp);
		}

		// Token: 0x04000B3C RID: 2876
		private readonly ReflectPropertyDescriptor _extenderInfo;

		// Token: 0x04000B3D RID: 2877
		private readonly IExtenderProvider _provider;
	}
}
