using System;
using System.Reflection;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000512 RID: 1298
	internal sealed class ValueFixup
	{
		// Token: 0x06002949 RID: 10569 RVA: 0x000A6DC1 File Offset: 0x000A4FC1
		internal ValueFixup(Array arrayObj, int[] indexMap)
		{
			this.valueFixupEnum = ValueFixupEnum.Array;
			this.arrayObj = arrayObj;
			this.indexMap = indexMap;
		}

		// Token: 0x0600294A RID: 10570 RVA: 0x000A6DDE File Offset: 0x000A4FDE
		internal ValueFixup(object memberObject, string memberName, ReadObjectInfo objectInfo)
		{
			this.valueFixupEnum = ValueFixupEnum.Member;
			this.memberObject = memberObject;
			this.memberName = memberName;
			this.objectInfo = objectInfo;
		}

		// Token: 0x0600294B RID: 10571 RVA: 0x000A6E04 File Offset: 0x000A5004
		internal void Fixup(ParseRecord record, ParseRecord parent)
		{
			object prnewObj = record.PRnewObj;
			switch (this.valueFixupEnum)
			{
			case ValueFixupEnum.Array:
				this.arrayObj.SetValue(prnewObj, this.indexMap);
				return;
			case ValueFixupEnum.Header:
			{
				Type typeFromHandle = typeof(Header);
				if (ValueFixup.valueInfo == null)
				{
					MemberInfo[] member = typeFromHandle.GetMember("Value");
					if (member.Length != 1)
					{
						throw new SerializationException(Environment.GetResourceString("Header reflection error: number of value members: {0}.", new object[] { member.Length }));
					}
					ValueFixup.valueInfo = member[0];
				}
				FormatterServices.SerializationSetValue(ValueFixup.valueInfo, this.header, prnewObj);
				return;
			}
			case ValueFixupEnum.Member:
			{
				if (this.objectInfo.isSi)
				{
					this.objectInfo.objectManager.RecordDelayedFixup(parent.PRobjectId, this.memberName, record.PRobjectId);
					return;
				}
				MemberInfo memberInfo = this.objectInfo.GetMemberInfo(this.memberName);
				if (memberInfo != null)
				{
					this.objectInfo.objectManager.RecordFixup(parent.PRobjectId, memberInfo, record.PRobjectId);
				}
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x04001598 RID: 5528
		internal ValueFixupEnum valueFixupEnum;

		// Token: 0x04001599 RID: 5529
		internal Array arrayObj;

		// Token: 0x0400159A RID: 5530
		internal int[] indexMap;

		// Token: 0x0400159B RID: 5531
		internal object header;

		// Token: 0x0400159C RID: 5532
		internal object memberObject;

		// Token: 0x0400159D RID: 5533
		internal static volatile MemberInfo valueInfo;

		// Token: 0x0400159E RID: 5534
		internal ReadObjectInfo objectInfo;

		// Token: 0x0400159F RID: 5535
		internal string memberName;
	}
}
