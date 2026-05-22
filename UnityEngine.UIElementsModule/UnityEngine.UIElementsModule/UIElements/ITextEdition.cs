using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200030E RID: 782
	public interface ITextEdition
	{
		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x0600163C RID: 5692
		// (set) Token: 0x0600163D RID: 5693
		bool multiline { get; set; }

		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x0600163E RID: 5694
		// (set) Token: 0x0600163F RID: 5695
		bool isReadOnly { get; set; }

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x06001640 RID: 5696
		// (set) Token: 0x06001641 RID: 5697
		int maxLength { get; set; }

		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x06001642 RID: 5698
		// (set) Token: 0x06001643 RID: 5699
		bool isDelayed { get; set; }

		// Token: 0x06001644 RID: 5700
		void SaveValueAndText();

		// Token: 0x06001645 RID: 5701
		void RestoreValueAndText();

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x06001646 RID: 5702
		// (set) Token: 0x06001647 RID: 5703
		Func<char, bool> AcceptCharacter { get; set; }

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x06001648 RID: 5704
		// (set) Token: 0x06001649 RID: 5705
		Action<bool> UpdateScrollOffset { get; set; }

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x0600164A RID: 5706
		// (set) Token: 0x0600164B RID: 5707
		Action UpdateValueFromText { get; set; }

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x0600164C RID: 5708
		// (set) Token: 0x0600164D RID: 5709
		Action UpdateTextFromValue { get; set; }

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x0600164E RID: 5710
		// (set) Token: 0x0600164F RID: 5711
		Action MoveFocusToCompositeRoot { get; set; }

		// Token: 0x06001650 RID: 5712
		void UpdateText(string value);

		// Token: 0x06001651 RID: 5713
		string CullString(string s);

		// Token: 0x1700055B RID: 1371
		// (set) Token: 0x06001652 RID: 5714
		char maskChar { set; }

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x06001653 RID: 5715
		// (set) Token: 0x06001654 RID: 5716
		bool isPassword { get; set; }

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x06001655 RID: 5717 RVA: 0x00060338 File Offset: 0x0005E538
		// (set) Token: 0x06001656 RID: 5718 RVA: 0x0006036B File Offset: 0x0005E56B
		bool autoCorrection
		{
			get
			{
				Debug.Log("Type " + base.GetType().Name + " implementing interface ITextEdition is missing the implementation for autoCorrection. Calling ITextEdition.autoCorrection of this type will always return false.");
				return false;
			}
			set
			{
				Debug.Log("Type " + base.GetType().Name + " implementing interface ITextEdition is missing the implementation for autoCorrection. Assigning a value to ITextEdition.autoCorrection will not update its value.");
			}
		}

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x06001657 RID: 5719 RVA: 0x00060390 File Offset: 0x0005E590
		// (set) Token: 0x06001658 RID: 5720 RVA: 0x000603C3 File Offset: 0x0005E5C3
		bool hideMobileInput
		{
			get
			{
				Debug.Log("Type " + base.GetType().Name + " implementing interface ITextEdition is missing the implementation for hideMobileInput. Calling ITextEdition.hideMobileInput of this type will always return false.");
				return false;
			}
			set
			{
				Debug.Log("Type " + base.GetType().Name + " implementing interface ITextEdition is missing the implementation for hideMobileInput. Assigning a value to ITextEdition.hideMobileInput will not update its value.");
			}
		}

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x06001659 RID: 5721 RVA: 0x000603E8 File Offset: 0x0005E5E8
		// (set) Token: 0x0600165A RID: 5722 RVA: 0x0006041B File Offset: 0x0005E61B
		TouchScreenKeyboardType keyboardType
		{
			get
			{
				Debug.Log("Type " + base.GetType().Name + " implementing interface ITextEdition is missing the implementation for keyboardType. Calling ITextEdition.keyboardType of this type will always return Default.");
				return TouchScreenKeyboardType.Default;
			}
			set
			{
				Debug.Log("Type " + base.GetType().Name + " implementing interface ITextEdition is missing the implementation for keyboardType. Assigning a value to ITextEdition.keyboardType will not update its value.");
			}
		}
	}
}
