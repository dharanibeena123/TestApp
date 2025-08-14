using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using MyCompany.Data;

namespace MyCompany.Models
{
    public enum UserLog_DetailsDataField
    {

        EmployeeName,

        Email,

        Contact_Number,

        Joining_Date,

        Emp_Position,

        Active_YN,

        UserID,

        Password,

        DecPass,

        CurrentPassword,

        NewPassword,
    }

    public partial class UserLog_DetailsModel : BusinessRulesObjectModel
    {

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private string _employeeName;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private string _email;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private decimal? _contact_Number;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private DateTime? _joining_Date;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private string _emp_Position;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private int? _active_YN;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private int? _userID;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private string _password;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private string _decPass;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private string _currentPassword;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private string _newPassword;

        public UserLog_DetailsModel()
        {
        }

        public UserLog_DetailsModel(BusinessRules r) :
                base(r)
        {
        }

        public string EmployeeName
        {
            get
            {
                return _employeeName;
            }
            set
            {
                _employeeName = value;
                UpdateFieldValue("EmployeeName", value);
            }
        }

        public string Email
        {
            get
            {
                return _email;
            }
            set
            {
                _email = value;
                UpdateFieldValue("Email", value);
            }
        }

        public decimal? Contact_Number
        {
            get
            {
                return _contact_Number;
            }
            set
            {
                _contact_Number = value;
                UpdateFieldValue("Contact_Number", value);
            }
        }

        public DateTime? Joining_Date
        {
            get
            {
                return _joining_Date;
            }
            set
            {
                _joining_Date = value;
                UpdateFieldValue("Joining_Date", value);
            }
        }

        public string Emp_Position
        {
            get
            {
                return _emp_Position;
            }
            set
            {
                _emp_Position = value;
                UpdateFieldValue("Emp_Position", value);
            }
        }

        public int? Active_YN
        {
            get
            {
                return _active_YN;
            }
            set
            {
                _active_YN = value;
                UpdateFieldValue("Active_YN", value);
            }
        }

        public int? UserID
        {
            get
            {
                return _userID;
            }
            set
            {
                _userID = value;
                UpdateFieldValue("UserID", value);
            }
        }

        public string Password
        {
            get
            {
                return _password;
            }
            set
            {
                _password = value;
                UpdateFieldValue("Password", value);
            }
        }

        public string DecPass
        {
            get
            {
                return _decPass;
            }
            set
            {
                _decPass = value;
                UpdateFieldValue("DecPass", value);
            }
        }

        public string CurrentPassword
        {
            get
            {
                return _currentPassword;
            }
            set
            {
                _currentPassword = value;
                UpdateFieldValue("CurrentPassword", value);
            }
        }

        public string NewPassword
        {
            get
            {
                return _newPassword;
            }
            set
            {
                _newPassword = value;
                UpdateFieldValue("NewPassword", value);
            }
        }

        public FieldValue this[UserLog_DetailsDataField field]
        {
            get
            {
                return this[field.ToString()];
            }
        }
    }
}
