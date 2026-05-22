using System;
using System.Reflection;

namespace GAudio.Attributes
{
	// Token: 0x0200048F RID: 1167
	public class BindedDoubleProperty : BindedValueProperty
	{
		// Token: 0x06002E6F RID: 11887 RVA: 0x0010B051 File Offset: 0x00109251
		public BindedDoubleProperty(string propertyPath, Type outerType, string toggleName = null)
			: base(propertyPath, outerType, toggleName)
		{
		}

		// Token: 0x06002E70 RID: 11888 RVA: 0x0010B05C File Offset: 0x0010925C
		public override void SetValue(object owner, object value)
		{
			object targetObj = base.GetTargetObj(owner);
			double num = (double)((float)value);
			if (this._fieldFlags[this._fieldFlags.Length - 1])
			{
				((FieldInfo)this._memberInfos[this._memberInfos.Length - 1]).SetValue(targetObj, num);
				return;
			}
			((PropertyInfo)this._memberInfos[this._memberInfos.Length - 1]).SetValue(targetObj, num, null);
		}
	}
}
