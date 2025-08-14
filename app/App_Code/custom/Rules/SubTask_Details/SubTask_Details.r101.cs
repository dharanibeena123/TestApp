using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Security;
using MyCompany.Data;
using MyCompany.Models;

namespace MyCompany.Rules
{
    public partial class SubTask_DetailsBusinessRules : MyCompany.Rules.SharedBusinessRules
    {

        /// <summary>This method will execute in any view for an action
        /// with a command name that matches "Custom".
        /// </summary>
        [Rule("r101")]
        public void r101Implementation(SubTask_DetailsModel instance)
        {
            // This is the placeholder for method implementation.
        }
    }
}
