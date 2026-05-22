using System;
using System.Reflection;

namespace System.Xml.Serialization
{
	// Token: 0x02000121 RID: 289
	internal class FieldModel
	{
		// Token: 0x06000E8C RID: 3724 RVA: 0x0003FB24 File Offset: 0x0003DD24
		internal FieldModel(string name, Type fieldType, TypeDesc fieldTypeDesc, bool checkSpecified, bool checkShouldPersist)
			: this(name, fieldType, fieldTypeDesc, checkSpecified, checkShouldPersist, false)
		{
		}

		// Token: 0x06000E8D RID: 3725 RVA: 0x0003FB34 File Offset: 0x0003DD34
		internal FieldModel(string name, Type fieldType, TypeDesc fieldTypeDesc, bool checkSpecified, bool checkShouldPersist, bool readOnly)
		{
			this.fieldTypeDesc = fieldTypeDesc;
			this.name = name;
			this.fieldType = fieldType;
			this.checkSpecified = (checkSpecified ? SpecifiedAccessor.ReadWrite : SpecifiedAccessor.None);
			this.checkShouldPersist = checkShouldPersist;
			this.readOnly = readOnly;
		}

		// Token: 0x06000E8E RID: 3726 RVA: 0x0003FB70 File Offset: 0x0003DD70
		internal FieldModel(MemberInfo memberInfo, Type fieldType, TypeDesc fieldTypeDesc)
		{
			this.name = memberInfo.Name;
			this.fieldType = fieldType;
			this.fieldTypeDesc = fieldTypeDesc;
			this.memberInfo = memberInfo;
			this.checkShouldPersistMethodInfo = memberInfo.DeclaringType.GetMethod("ShouldSerialize" + memberInfo.Name, new Type[0]);
			this.checkShouldPersist = this.checkShouldPersistMethodInfo != null;
			FieldInfo field = memberInfo.DeclaringType.GetField(memberInfo.Name + "Specified");
			if (field != null)
			{
				if (field.FieldType != typeof(bool))
				{
					throw new InvalidOperationException(Res.GetString("Member '{0}' of type {1} cannot be serialized.  Members with names ending on 'Specified' suffix have special meaning to the XmlSerializer: they control serialization of optional ValueType members and have to be of type {2}.", new object[]
					{
						field.Name,
						field.FieldType.FullName,
						typeof(bool).FullName
					}));
				}
				this.checkSpecified = (field.IsInitOnly ? SpecifiedAccessor.ReadOnly : SpecifiedAccessor.ReadWrite);
				this.checkSpecifiedMemberInfo = field;
			}
			else
			{
				PropertyInfo property = memberInfo.DeclaringType.GetProperty(memberInfo.Name + "Specified");
				if (property != null)
				{
					if (StructModel.CheckPropertyRead(property))
					{
						this.checkSpecified = (property.CanWrite ? SpecifiedAccessor.ReadWrite : SpecifiedAccessor.ReadOnly);
						this.checkSpecifiedMemberInfo = property;
					}
					if (this.checkSpecified != SpecifiedAccessor.None && property.PropertyType != typeof(bool))
					{
						throw new InvalidOperationException(Res.GetString("Member '{0}' of type {1} cannot be serialized.  Members with names ending on 'Specified' suffix have special meaning to the XmlSerializer: they control serialization of optional ValueType members and have to be of type {2}.", new object[]
						{
							property.Name,
							property.PropertyType.FullName,
							typeof(bool).FullName
						}));
					}
				}
			}
			if (memberInfo is PropertyInfo)
			{
				this.readOnly = !((PropertyInfo)memberInfo).CanWrite;
				this.isProperty = true;
				return;
			}
			if (memberInfo is FieldInfo)
			{
				this.readOnly = ((FieldInfo)memberInfo).IsInitOnly;
			}
		}

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06000E8F RID: 3727 RVA: 0x0003FD57 File Offset: 0x0003DF57
		internal string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06000E90 RID: 3728 RVA: 0x0003FD5F File Offset: 0x0003DF5F
		internal Type FieldType
		{
			get
			{
				return this.fieldType;
			}
		}

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x06000E91 RID: 3729 RVA: 0x0003FD67 File Offset: 0x0003DF67
		internal TypeDesc FieldTypeDesc
		{
			get
			{
				return this.fieldTypeDesc;
			}
		}

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x06000E92 RID: 3730 RVA: 0x0003FD6F File Offset: 0x0003DF6F
		internal bool CheckShouldPersist
		{
			get
			{
				return this.checkShouldPersist;
			}
		}

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06000E93 RID: 3731 RVA: 0x0003FD77 File Offset: 0x0003DF77
		internal SpecifiedAccessor CheckSpecified
		{
			get
			{
				return this.checkSpecified;
			}
		}

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06000E94 RID: 3732 RVA: 0x0003FD7F File Offset: 0x0003DF7F
		internal MemberInfo MemberInfo
		{
			get
			{
				return this.memberInfo;
			}
		}

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06000E95 RID: 3733 RVA: 0x0003FD87 File Offset: 0x0003DF87
		internal MemberInfo CheckSpecifiedMemberInfo
		{
			get
			{
				return this.checkSpecifiedMemberInfo;
			}
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06000E96 RID: 3734 RVA: 0x0003FD8F File Offset: 0x0003DF8F
		internal MethodInfo CheckShouldPersistMethodInfo
		{
			get
			{
				return this.checkShouldPersistMethodInfo;
			}
		}

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06000E97 RID: 3735 RVA: 0x0003FD97 File Offset: 0x0003DF97
		internal bool ReadOnly
		{
			get
			{
				return this.readOnly;
			}
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06000E98 RID: 3736 RVA: 0x0003FD9F File Offset: 0x0003DF9F
		internal bool IsProperty
		{
			get
			{
				return this.isProperty;
			}
		}

		// Token: 0x04000629 RID: 1577
		private SpecifiedAccessor checkSpecified;

		// Token: 0x0400062A RID: 1578
		private MemberInfo memberInfo;

		// Token: 0x0400062B RID: 1579
		private MemberInfo checkSpecifiedMemberInfo;

		// Token: 0x0400062C RID: 1580
		private MethodInfo checkShouldPersistMethodInfo;

		// Token: 0x0400062D RID: 1581
		private bool checkShouldPersist;

		// Token: 0x0400062E RID: 1582
		private bool readOnly;

		// Token: 0x0400062F RID: 1583
		private bool isProperty;

		// Token: 0x04000630 RID: 1584
		private Type fieldType;

		// Token: 0x04000631 RID: 1585
		private string name;

		// Token: 0x04000632 RID: 1586
		private TypeDesc fieldTypeDesc;
	}
}
