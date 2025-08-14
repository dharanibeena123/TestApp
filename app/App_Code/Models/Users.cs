using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using MyCompany.Data;

namespace MyCompany.Models
{
    public enum UsersDataField
    {

        UserID,

        UserName,

        FullName,

        Password,

        DecPass,

        Email,

        Contact_Number,

        Joining_Date,

        Emp_Position,

        CreatedBy,

        CreatedDatetime,

        UpdatedBy,

        UpdatedDatetime,

        IsActive,

        PhotoFileName,

        PhotoContentType,

        PhotoLength,

        UpdatePassYN,

        OldPassword,

        RoleGroup_Name,

        GroupID,

        GoalRating,

        Current_Rating,

        EmployeeNo,

        Leaves,

        WFH,

        Manager,

        ManagerID,
    }

    public partial class UsersModel : BusinessRulesObjectModel
    {

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private int? _userID;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private string _userName;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private string _fullName;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private string _password;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private string _decPass;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private string _email;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private decimal? _contact_Number;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private DateTime? _joining_Date;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private string _emp_Position;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private string _createdBy;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private DateTime? _createdDatetime;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private string _updatedBy;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private DateTime? _updatedDatetime;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private int? _isActive;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private string _photoFileName;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private string _photoContentType;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private long? _photoLength;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private short? _updatePassYN;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private string _oldPassword;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private string _roleGroup_Name;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private long? _groupID;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private long? _goalRating;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private string _current_Rating;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private long? _employeeNo;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private short? _leaves;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private short? _wFH;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private string _manager;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private long? _managerID;

        public UsersModel()
        {
        }

        public UsersModel(BusinessRules r) :
                base(r)
        {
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

        public string UserName
        {
            get
            {
                return _userName;
            }
            set
            {
                _userName = value;
                UpdateFieldValue("UserName", value);
            }
        }

        public string FullName
        {
            get
            {
                return _fullName;
            }
            set
            {
                _fullName = value;
                UpdateFieldValue("FullName", value);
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

        public string CreatedBy
        {
            get
            {
                return _createdBy;
            }
            set
            {
                _createdBy = value;
                UpdateFieldValue("CreatedBy", value);
            }
        }

        public DateTime? CreatedDatetime
        {
            get
            {
                return _createdDatetime;
            }
            set
            {
                _createdDatetime = value;
                UpdateFieldValue("CreatedDatetime", value);
            }
        }

        public string UpdatedBy
        {
            get
            {
                return _updatedBy;
            }
            set
            {
                _updatedBy = value;
                UpdateFieldValue("UpdatedBy", value);
            }
        }

        public DateTime? UpdatedDatetime
        {
            get
            {
                return _updatedDatetime;
            }
            set
            {
                _updatedDatetime = value;
                UpdateFieldValue("UpdatedDatetime", value);
            }
        }

        public int? IsActive
        {
            get
            {
                return _isActive;
            }
            set
            {
                _isActive = value;
                UpdateFieldValue("IsActive", value);
            }
        }

        public string PhotoFileName
        {
            get
            {
                return _photoFileName;
            }
            set
            {
                _photoFileName = value;
                UpdateFieldValue("PhotoFileName", value);
            }
        }

        public string PhotoContentType
        {
            get
            {
                return _photoContentType;
            }
            set
            {
                _photoContentType = value;
                UpdateFieldValue("PhotoContentType", value);
            }
        }

        public long? PhotoLength
        {
            get
            {
                return _photoLength;
            }
            set
            {
                _photoLength = value;
                UpdateFieldValue("PhotoLength", value);
            }
        }

        public short? UpdatePassYN
        {
            get
            {
                return _updatePassYN;
            }
            set
            {
                _updatePassYN = value;
                UpdateFieldValue("UpdatePassYN", value);
            }
        }

        public string OldPassword
        {
            get
            {
                return _oldPassword;
            }
            set
            {
                _oldPassword = value;
                UpdateFieldValue("OldPassword", value);
            }
        }

        public string RoleGroup_Name
        {
            get
            {
                return _roleGroup_Name;
            }
            set
            {
                _roleGroup_Name = value;
                UpdateFieldValue("RoleGroup_Name", value);
            }
        }

        public long? GroupID
        {
            get
            {
                return _groupID;
            }
            set
            {
                _groupID = value;
                UpdateFieldValue("GroupID", value);
            }
        }

        public long? GoalRating
        {
            get
            {
                return _goalRating;
            }
            set
            {
                _goalRating = value;
                UpdateFieldValue("GoalRating", value);
            }
        }

        public string Current_Rating
        {
            get
            {
                return _current_Rating;
            }
            set
            {
                _current_Rating = value;
                UpdateFieldValue("Current_Rating", value);
            }
        }

        public long? EmployeeNo
        {
            get
            {
                return _employeeNo;
            }
            set
            {
                _employeeNo = value;
                UpdateFieldValue("EmployeeNo", value);
            }
        }

        public short? Leaves
        {
            get
            {
                return _leaves;
            }
            set
            {
                _leaves = value;
                UpdateFieldValue("Leaves", value);
            }
        }

        public short? WFH
        {
            get
            {
                return _wFH;
            }
            set
            {
                _wFH = value;
                UpdateFieldValue("WFH", value);
            }
        }

        public string Manager
        {
            get
            {
                return _manager;
            }
            set
            {
                _manager = value;
                UpdateFieldValue("Manager", value);
            }
        }

        public long? ManagerID
        {
            get
            {
                return _managerID;
            }
            set
            {
                _managerID = value;
                UpdateFieldValue("ManagerID", value);
            }
        }

        public FieldValue this[UsersDataField field]
        {
            get
            {
                return this[field.ToString()];
            }
        }
    }
}
