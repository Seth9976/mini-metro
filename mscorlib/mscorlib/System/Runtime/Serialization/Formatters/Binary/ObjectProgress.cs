using System;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x020004FC RID: 1276
	internal sealed class ObjectProgress
	{
		// Token: 0x0600281E RID: 10270 RVA: 0x0009F3FC File Offset: 0x0009D5FC
		internal ObjectProgress()
		{
		}

		// Token: 0x0600281F RID: 10271 RVA: 0x0009F418 File Offset: 0x0009D618
		internal void Init()
		{
			this.isInitial = false;
			this.count = 0;
			this.expectedType = BinaryTypeEnum.ObjectUrt;
			this.expectedTypeInformation = null;
			this.name = null;
			this.objectTypeEnum = InternalObjectTypeE.Empty;
			this.memberTypeEnum = InternalMemberTypeE.Empty;
			this.memberValueEnum = InternalMemberValueE.Empty;
			this.dtType = null;
			this.numItems = 0;
			this.nullCount = 0;
			this.typeInformation = null;
			this.memberLength = 0;
			this.binaryTypeEnumA = null;
			this.typeInformationA = null;
			this.memberNames = null;
			this.memberTypes = null;
			this.pr.Init();
		}

		// Token: 0x06002820 RID: 10272 RVA: 0x0009F4A7 File Offset: 0x0009D6A7
		internal void ArrayCountIncrement(int value)
		{
			this.count += value;
		}

		// Token: 0x06002821 RID: 10273 RVA: 0x0009F4B8 File Offset: 0x0009D6B8
		internal bool GetNext(out BinaryTypeEnum outBinaryTypeEnum, out object outTypeInformation)
		{
			outBinaryTypeEnum = BinaryTypeEnum.Primitive;
			outTypeInformation = null;
			if (this.objectTypeEnum == InternalObjectTypeE.Array)
			{
				if (this.count == this.numItems)
				{
					return false;
				}
				outBinaryTypeEnum = this.binaryTypeEnum;
				outTypeInformation = this.typeInformation;
				if (this.count == 0)
				{
					this.isInitial = false;
				}
				this.count++;
				return true;
			}
			else
			{
				if (this.count == this.memberLength && !this.isInitial)
				{
					return false;
				}
				outBinaryTypeEnum = this.binaryTypeEnumA[this.count];
				outTypeInformation = this.typeInformationA[this.count];
				if (this.count == 0)
				{
					this.isInitial = false;
				}
				this.name = this.memberNames[this.count];
				Type[] array = this.memberTypes;
				this.dtType = this.memberTypes[this.count];
				this.count++;
				return true;
			}
		}

		// Token: 0x04001477 RID: 5239
		internal static int opRecordIdCount = 1;

		// Token: 0x04001478 RID: 5240
		internal bool isInitial;

		// Token: 0x04001479 RID: 5241
		internal int count;

		// Token: 0x0400147A RID: 5242
		internal BinaryTypeEnum expectedType = BinaryTypeEnum.ObjectUrt;

		// Token: 0x0400147B RID: 5243
		internal object expectedTypeInformation;

		// Token: 0x0400147C RID: 5244
		internal string name;

		// Token: 0x0400147D RID: 5245
		internal InternalObjectTypeE objectTypeEnum;

		// Token: 0x0400147E RID: 5246
		internal InternalMemberTypeE memberTypeEnum;

		// Token: 0x0400147F RID: 5247
		internal InternalMemberValueE memberValueEnum;

		// Token: 0x04001480 RID: 5248
		internal Type dtType;

		// Token: 0x04001481 RID: 5249
		internal int numItems;

		// Token: 0x04001482 RID: 5250
		internal BinaryTypeEnum binaryTypeEnum;

		// Token: 0x04001483 RID: 5251
		internal object typeInformation;

		// Token: 0x04001484 RID: 5252
		internal int nullCount;

		// Token: 0x04001485 RID: 5253
		internal int memberLength;

		// Token: 0x04001486 RID: 5254
		internal BinaryTypeEnum[] binaryTypeEnumA;

		// Token: 0x04001487 RID: 5255
		internal object[] typeInformationA;

		// Token: 0x04001488 RID: 5256
		internal string[] memberNames;

		// Token: 0x04001489 RID: 5257
		internal Type[] memberTypes;

		// Token: 0x0400148A RID: 5258
		internal ParseRecord pr = new ParseRecord();
	}
}
