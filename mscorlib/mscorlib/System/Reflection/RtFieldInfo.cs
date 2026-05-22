using System;
using System.Globalization;

namespace System.Reflection
{
	// Token: 0x02000635 RID: 1589
	internal abstract class RtFieldInfo : FieldInfo
	{
		// Token: 0x06002FF3 RID: 12275
		internal abstract object UnsafeGetValue(object obj);

		// Token: 0x06002FF4 RID: 12276
		internal abstract void UnsafeSetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture);

		// Token: 0x06002FF5 RID: 12277
		internal abstract void CheckConsistency(object target);
	}
}
