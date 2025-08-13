using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Constants.Enums
{
	public enum PropertyConditionTypes
	{
        [ConstantsIcon("fad fa-equals")]
		Equal,
		[ConstantsIcon("fad fa-greater-than")]
		GreaterThan,
		[ConstantsIcon("fad fa-less-than")]
		LessThan,
		[ConstantsIcon("fad fa-arrow-to-bottom")]
		Contain,
		[ConstantsIcon("fad fa-arrow-to-left")]
		StartWith,
		[ConstantsIcon("fad fa-arrow-to-right")]
		EndWith,
	}

	public enum PropertyConditionContextTypes
	{
		[ConstantsIcon("fad fa-check-circle")]
		Is,
		[ConstantsIcon("fad fa-exclamation-circle")]
		IsNot
	}
}
