using System;

namespace System.Reflection
{
	// Token: 0x02000625 RID: 1573
	[Serializable]
	internal enum CorElementType : byte
	{
		// Token: 0x0400188B RID: 6283
		End,
		// Token: 0x0400188C RID: 6284
		Void,
		// Token: 0x0400188D RID: 6285
		Boolean,
		// Token: 0x0400188E RID: 6286
		Char,
		// Token: 0x0400188F RID: 6287
		I1,
		// Token: 0x04001890 RID: 6288
		U1,
		// Token: 0x04001891 RID: 6289
		I2,
		// Token: 0x04001892 RID: 6290
		U2,
		// Token: 0x04001893 RID: 6291
		I4,
		// Token: 0x04001894 RID: 6292
		U4,
		// Token: 0x04001895 RID: 6293
		I8,
		// Token: 0x04001896 RID: 6294
		U8,
		// Token: 0x04001897 RID: 6295
		R4,
		// Token: 0x04001898 RID: 6296
		R8,
		// Token: 0x04001899 RID: 6297
		String,
		// Token: 0x0400189A RID: 6298
		Ptr,
		// Token: 0x0400189B RID: 6299
		ByRef,
		// Token: 0x0400189C RID: 6300
		ValueType,
		// Token: 0x0400189D RID: 6301
		Class,
		// Token: 0x0400189E RID: 6302
		Var,
		// Token: 0x0400189F RID: 6303
		Array,
		// Token: 0x040018A0 RID: 6304
		GenericInst,
		// Token: 0x040018A1 RID: 6305
		TypedByRef,
		// Token: 0x040018A2 RID: 6306
		I = 24,
		// Token: 0x040018A3 RID: 6307
		U,
		// Token: 0x040018A4 RID: 6308
		FnPtr = 27,
		// Token: 0x040018A5 RID: 6309
		Object,
		// Token: 0x040018A6 RID: 6310
		SzArray,
		// Token: 0x040018A7 RID: 6311
		MVar,
		// Token: 0x040018A8 RID: 6312
		CModReqd,
		// Token: 0x040018A9 RID: 6313
		CModOpt,
		// Token: 0x040018AA RID: 6314
		Internal,
		// Token: 0x040018AB RID: 6315
		Max,
		// Token: 0x040018AC RID: 6316
		Modifier = 64,
		// Token: 0x040018AD RID: 6317
		Sentinel,
		// Token: 0x040018AE RID: 6318
		Pinned = 69,
		// Token: 0x040018AF RID: 6319
		ELEMENT_TYPE_END = 0,
		// Token: 0x040018B0 RID: 6320
		ELEMENT_TYPE_VOID,
		// Token: 0x040018B1 RID: 6321
		ELEMENT_TYPE_BOOLEAN,
		// Token: 0x040018B2 RID: 6322
		ELEMENT_TYPE_CHAR,
		// Token: 0x040018B3 RID: 6323
		ELEMENT_TYPE_I1,
		// Token: 0x040018B4 RID: 6324
		ELEMENT_TYPE_U1,
		// Token: 0x040018B5 RID: 6325
		ELEMENT_TYPE_I2,
		// Token: 0x040018B6 RID: 6326
		ELEMENT_TYPE_U2,
		// Token: 0x040018B7 RID: 6327
		ELEMENT_TYPE_I4,
		// Token: 0x040018B8 RID: 6328
		ELEMENT_TYPE_U4,
		// Token: 0x040018B9 RID: 6329
		ELEMENT_TYPE_I8,
		// Token: 0x040018BA RID: 6330
		ELEMENT_TYPE_U8,
		// Token: 0x040018BB RID: 6331
		ELEMENT_TYPE_R4,
		// Token: 0x040018BC RID: 6332
		ELEMENT_TYPE_R8,
		// Token: 0x040018BD RID: 6333
		ELEMENT_TYPE_STRING,
		// Token: 0x040018BE RID: 6334
		ELEMENT_TYPE_PTR,
		// Token: 0x040018BF RID: 6335
		ELEMENT_TYPE_BYREF,
		// Token: 0x040018C0 RID: 6336
		ELEMENT_TYPE_VALUETYPE,
		// Token: 0x040018C1 RID: 6337
		ELEMENT_TYPE_CLASS,
		// Token: 0x040018C2 RID: 6338
		ELEMENT_TYPE_VAR,
		// Token: 0x040018C3 RID: 6339
		ELEMENT_TYPE_ARRAY,
		// Token: 0x040018C4 RID: 6340
		ELEMENT_TYPE_GENERICINST,
		// Token: 0x040018C5 RID: 6341
		ELEMENT_TYPE_TYPEDBYREF,
		// Token: 0x040018C6 RID: 6342
		ELEMENT_TYPE_I = 24,
		// Token: 0x040018C7 RID: 6343
		ELEMENT_TYPE_U,
		// Token: 0x040018C8 RID: 6344
		ELEMENT_TYPE_FNPTR = 27,
		// Token: 0x040018C9 RID: 6345
		ELEMENT_TYPE_OBJECT,
		// Token: 0x040018CA RID: 6346
		ELEMENT_TYPE_SZARRAY,
		// Token: 0x040018CB RID: 6347
		ELEMENT_TYPE_MVAR,
		// Token: 0x040018CC RID: 6348
		ELEMENT_TYPE_CMOD_REQD,
		// Token: 0x040018CD RID: 6349
		ELEMENT_TYPE_CMOD_OPT,
		// Token: 0x040018CE RID: 6350
		ELEMENT_TYPE_INTERNAL,
		// Token: 0x040018CF RID: 6351
		ELEMENT_TYPE_MAX,
		// Token: 0x040018D0 RID: 6352
		ELEMENT_TYPE_MODIFIER = 64,
		// Token: 0x040018D1 RID: 6353
		ELEMENT_TYPE_SENTINEL,
		// Token: 0x040018D2 RID: 6354
		ELEMENT_TYPE_PINNED = 69
	}
}
