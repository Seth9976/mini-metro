using System;
using System.Configuration;

namespace System.Diagnostics
{
	// Token: 0x020001B2 RID: 434
	internal class TypedElement : ConfigurationElement
	{
		// Token: 0x06000A34 RID: 2612 RVA: 0x00031EBE File Offset: 0x000300BE
		public TypedElement(Type baseType)
		{
			this._properties = new ConfigurationPropertyCollection();
			this._properties.Add(TypedElement._propTypeName);
			this._properties.Add(TypedElement._propInitData);
			this._baseType = baseType;
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000A35 RID: 2613 RVA: 0x00031EF8 File Offset: 0x000300F8
		[ConfigurationProperty("initializeData", DefaultValue = "")]
		public string InitData
		{
			get
			{
				return (string)base[TypedElement._propInitData];
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000A36 RID: 2614 RVA: 0x00031F0A File Offset: 0x0003010A
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000A37 RID: 2615 RVA: 0x00031F12 File Offset: 0x00030112
		// (set) Token: 0x06000A38 RID: 2616 RVA: 0x00031F24 File Offset: 0x00030124
		[ConfigurationProperty("type", IsRequired = true, DefaultValue = "")]
		public virtual string TypeName
		{
			get
			{
				return (string)base[TypedElement._propTypeName];
			}
			set
			{
				base[TypedElement._propTypeName] = value;
			}
		}

		// Token: 0x06000A39 RID: 2617 RVA: 0x00031F32 File Offset: 0x00030132
		protected object BaseGetRuntimeObject()
		{
			if (this._runtimeObject == null)
			{
				this._runtimeObject = TraceUtils.GetRuntimeObject(this.TypeName, this._baseType, this.InitData);
			}
			return this._runtimeObject;
		}

		// Token: 0x0400077F RID: 1919
		protected static readonly ConfigurationProperty _propTypeName = new ConfigurationProperty("type", typeof(string), string.Empty, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsTypeStringTransformationRequired);

		// Token: 0x04000780 RID: 1920
		protected static readonly ConfigurationProperty _propInitData = new ConfigurationProperty("initializeData", typeof(string), string.Empty, ConfigurationPropertyOptions.None);

		// Token: 0x04000781 RID: 1921
		protected ConfigurationPropertyCollection _properties;

		// Token: 0x04000782 RID: 1922
		protected object _runtimeObject;

		// Token: 0x04000783 RID: 1923
		private Type _baseType;
	}
}
