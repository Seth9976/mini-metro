using System;
using System.Reflection;
using UnityEngine;

namespace GAudio.Attributes
{
	// Token: 0x0200048B RID: 1163
	public abstract class BindedValueProperty : PropertyAttribute
	{
		// Token: 0x06002E67 RID: 11879 RVA: 0x0010AE44 File Offset: 0x00109044
		public BindedValueProperty(string propertyPath, Type outerType, string toggleField = null)
		{
			this._pathComponents = propertyPath.Split('.', StringSplitOptions.None);
			this._memberInfos = new MemberInfo[this._pathComponents.Length];
			this._fieldFlags = new bool[this._pathComponents.Length];
			if (toggleField != null)
			{
				this._toggleInfo = outerType.GetField(toggleField, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			}
			for (int i = 0; i < this._pathComponents.Length; i++)
			{
				PropertyInfo property = outerType.GetProperty(this._pathComponents[i], BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (property == null)
				{
					FieldInfo field = outerType.GetField(this._pathComponents[i], BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					this._fieldFlags[i] = true;
					this._memberInfos[i] = field;
					outerType = field.FieldType;
				}
				else
				{
					this._memberInfos[i] = property;
					outerType = property.PropertyType;
				}
			}
		}

		// Token: 0x06002E68 RID: 11880 RVA: 0x0010AF0C File Offset: 0x0010910C
		public virtual void SetValue(object owner, object value)
		{
			object targetObj = this.GetTargetObj(owner);
			if (this._fieldFlags[this._fieldFlags.Length - 1])
			{
				((FieldInfo)this._memberInfos[this._memberInfos.Length - 1]).SetValue(targetObj, value);
				return;
			}
			((PropertyInfo)this._memberInfos[this._memberInfos.Length - 1]).SetValue(targetObj, value, null);
		}

		// Token: 0x06002E69 RID: 11881 RVA: 0x0010AF70 File Offset: 0x00109170
		public object GetValue(object owner)
		{
			object targetObj = this.GetTargetObj(owner);
			if (this._fieldFlags[this._fieldFlags.Length - 1])
			{
				return ((FieldInfo)this._memberInfos[this._memberInfos.Length - 1]).GetValue(targetObj);
			}
			return ((PropertyInfo)this._memberInfos[this._memberInfos.Length - 1]).GetValue(targetObj, null);
		}

		// Token: 0x06002E6A RID: 11882 RVA: 0x0010AFD4 File Offset: 0x001091D4
		public object GetTargetObj(object outerObj)
		{
			for (int i = 0; i < this._memberInfos.Length - 1; i++)
			{
				if (this._fieldFlags[i])
				{
					outerObj = ((FieldInfo)this._memberInfos[i]).GetValue(outerObj);
				}
				else
				{
					outerObj = ((PropertyInfo)this._memberInfos[i]).GetValue(outerObj, null);
				}
			}
			return outerObj;
		}

		// Token: 0x06002E6B RID: 11883 RVA: 0x0010B02E File Offset: 0x0010922E
		public bool CheckToggle(object owner)
		{
			return this._toggleInfo == null || (bool)this._toggleInfo.GetValue(owner);
		}

		// Token: 0x04001EC8 RID: 7880
		protected MemberInfo[] _memberInfos;

		// Token: 0x04001EC9 RID: 7881
		protected bool[] _fieldFlags;

		// Token: 0x04001ECA RID: 7882
		protected string[] _pathComponents;

		// Token: 0x04001ECB RID: 7883
		protected FieldInfo _toggleInfo;
	}
}
