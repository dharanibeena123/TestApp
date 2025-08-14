using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Security;
using MyCompany.Data;
using MyCompany.Models;
using MyCompany.Security;

namespace MyCompany.Rules
{
    public partial class UserProfile1BusinessRules : MyCompany.Rules.SharedBusinessRules
    {

        /// <summary>This method will execute in any view before an action
        /// with a command name that matches "Insert|Update".
        /// </summary>
        [Rule("r100")]
        public void r100Implementation(System.Guid? userID, string userName,
            FieldValue password)
        {
            if (password != null && password.Modified)
            {
                ApplicationMembershipProvider.ValidateUserPassword(userName,
                    (string)password.NewValue);
                password.NewValue =
                    ApplicationMembershipProvider.EncodeUserPassword((string)password.NewValue);
            }
        }
    }
}
