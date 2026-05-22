using System;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200050D RID: 1293
	internal sealed class ParseRecord
	{
		// Token: 0x0600292E RID: 10542 RVA: 0x00003C4D File Offset: 0x00001E4D
		internal ParseRecord()
		{
		}

		// Token: 0x0600292F RID: 10543 RVA: 0x000A6788 File Offset: 0x000A4988
		internal void Init()
		{
			this.PRparseTypeEnum = InternalParseTypeE.Empty;
			this.PRobjectTypeEnum = InternalObjectTypeE.Empty;
			this.PRarrayTypeEnum = InternalArrayTypeE.Empty;
			this.PRmemberTypeEnum = InternalMemberTypeE.Empty;
			this.PRmemberValueEnum = InternalMemberValueE.Empty;
			this.PRobjectPositionEnum = InternalObjectPositionE.Empty;
			this.PRname = null;
			this.PRvalue = null;
			this.PRkeyDt = null;
			this.PRdtType = null;
			this.PRdtTypeCode = InternalPrimitiveTypeE.Invalid;
			this.PRisEnum = false;
			this.PRobjectId = 0L;
			this.PRidRef = 0L;
			this.PRarrayElementTypeString = null;
			this.PRarrayElementType = null;
			this.PRisArrayVariant = false;
			this.PRarrayElementTypeCode = InternalPrimitiveTypeE.Invalid;
			this.PRrank = 0;
			this.PRlengthA = null;
			this.PRpositionA = null;
			this.PRlowerBoundA = null;
			this.PRupperBoundA = null;
			this.PRindexMap = null;
			this.PRmemberIndex = 0;
			this.PRlinearlength = 0;
			this.PRrectangularMap = null;
			this.PRisLowerBound = false;
			this.PRtopId = 0L;
			this.PRheaderId = 0L;
			this.PRisValueTypeFixup = false;
			this.PRnewObj = null;
			this.PRobjectA = null;
			this.PRprimitiveArray = null;
			this.PRobjectInfo = null;
			this.PRisRegistered = false;
			this.PRmemberData = null;
			this.PRsi = null;
			this.PRnullCount = 0;
		}

		// Token: 0x04001566 RID: 5478
		internal static int parseRecordIdCount = 1;

		// Token: 0x04001567 RID: 5479
		internal InternalParseTypeE PRparseTypeEnum;

		// Token: 0x04001568 RID: 5480
		internal InternalObjectTypeE PRobjectTypeEnum;

		// Token: 0x04001569 RID: 5481
		internal InternalArrayTypeE PRarrayTypeEnum;

		// Token: 0x0400156A RID: 5482
		internal InternalMemberTypeE PRmemberTypeEnum;

		// Token: 0x0400156B RID: 5483
		internal InternalMemberValueE PRmemberValueEnum;

		// Token: 0x0400156C RID: 5484
		internal InternalObjectPositionE PRobjectPositionEnum;

		// Token: 0x0400156D RID: 5485
		internal string PRname;

		// Token: 0x0400156E RID: 5486
		internal string PRvalue;

		// Token: 0x0400156F RID: 5487
		internal object PRvarValue;

		// Token: 0x04001570 RID: 5488
		internal string PRkeyDt;

		// Token: 0x04001571 RID: 5489
		internal Type PRdtType;

		// Token: 0x04001572 RID: 5490
		internal InternalPrimitiveTypeE PRdtTypeCode;

		// Token: 0x04001573 RID: 5491
		internal bool PRisEnum;

		// Token: 0x04001574 RID: 5492
		internal long PRobjectId;

		// Token: 0x04001575 RID: 5493
		internal long PRidRef;

		// Token: 0x04001576 RID: 5494
		internal string PRarrayElementTypeString;

		// Token: 0x04001577 RID: 5495
		internal Type PRarrayElementType;

		// Token: 0x04001578 RID: 5496
		internal bool PRisArrayVariant;

		// Token: 0x04001579 RID: 5497
		internal InternalPrimitiveTypeE PRarrayElementTypeCode;

		// Token: 0x0400157A RID: 5498
		internal int PRrank;

		// Token: 0x0400157B RID: 5499
		internal int[] PRlengthA;

		// Token: 0x0400157C RID: 5500
		internal int[] PRpositionA;

		// Token: 0x0400157D RID: 5501
		internal int[] PRlowerBoundA;

		// Token: 0x0400157E RID: 5502
		internal int[] PRupperBoundA;

		// Token: 0x0400157F RID: 5503
		internal int[] PRindexMap;

		// Token: 0x04001580 RID: 5504
		internal int PRmemberIndex;

		// Token: 0x04001581 RID: 5505
		internal int PRlinearlength;

		// Token: 0x04001582 RID: 5506
		internal int[] PRrectangularMap;

		// Token: 0x04001583 RID: 5507
		internal bool PRisLowerBound;

		// Token: 0x04001584 RID: 5508
		internal long PRtopId;

		// Token: 0x04001585 RID: 5509
		internal long PRheaderId;

		// Token: 0x04001586 RID: 5510
		internal ReadObjectInfo PRobjectInfo;

		// Token: 0x04001587 RID: 5511
		internal bool PRisValueTypeFixup;

		// Token: 0x04001588 RID: 5512
		internal object PRnewObj;

		// Token: 0x04001589 RID: 5513
		internal object[] PRobjectA;

		// Token: 0x0400158A RID: 5514
		internal PrimitiveArray PRprimitiveArray;

		// Token: 0x0400158B RID: 5515
		internal bool PRisRegistered;

		// Token: 0x0400158C RID: 5516
		internal object[] PRmemberData;

		// Token: 0x0400158D RID: 5517
		internal SerializationInfo PRsi;

		// Token: 0x0400158E RID: 5518
		internal int PRnullCount;
	}
}
