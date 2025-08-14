using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Security;
using MyCompany.Data;

namespace MyCompany.Rules
{
    public partial class UsersBusinessRules : MyCompany.Rules.SharedBusinessRules
    {

        [RowBuilder("Users", RowKind.New)]
        public void BuildNewUsers()
        {
            UpdateFieldValue("AccessYN", 0);
        }
    }
}
