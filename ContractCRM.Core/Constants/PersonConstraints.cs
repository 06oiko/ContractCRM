using System;
using System.Collections.Generic;
using System.Text;

namespace ContractCRM.Core.Constants;

public static class PersonConstraints
{
    public const int FirstNameMaxLength = 100;
    public const int LastNameMaxLength = 100;
    public const int EmailMaxLength = 254;
    public const int PhoneMaxLength = 30;
    public const int PersonalNumberMaxLength = 10;
    public const int BirthYearMin = 1900;
    public const int BirthYearDefault = 1990;
}
