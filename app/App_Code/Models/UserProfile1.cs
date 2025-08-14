using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using MyCompany.Data;

namespace MyCompany.Models
{
    public enum UserProfile1DataField
    {

        UserID,

        UserName,

        Password,

        Email,

        CreatedBy,

        CreatedDatetime,

        UpdatedBy,

        UpdatedDatetime,

        EmpID,

        OrgID,

        StoreID,

        DecPass,

        FullName,

        FullName_AR,

        IsActive,

        PhotoFileName,

        PhotoContentType,

        PhotoLength,

        OrId,

        StrId,

        StoreName,

        Name,

        PettyBalances,
    }

    public partial class UserProfile1Model : BusinessRulesObjectModel
    {

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private int? _userID;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private string _userName;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private string _password;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private string _email;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private string _createdBy;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private DateTime? _createdDatetime;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private string _updatedBy;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private DateTime? _updatedDatetime;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private int? _empID;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private int? _orgID;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private int? _storeID;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private string _decPass;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private string _fullName;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private string _fullName_AR;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private int? _isActive;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private string _photoFileName;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private string _photoContentType;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private int? _photoLength;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private int? _orId;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private int? _strId;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private string _storeName;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private string _name;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private decimal? _pettyBalances;

        public UserProfile1Model()
        {
        }

        public UserProfile1Model(BusinessRules r) :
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

        public int? EmpID
        {
            get
            {
                return _empID;
            }
            set
            {
                _empID = value;
                UpdateFieldValue("EmpID", value);
            }
        }

        public int? OrgID
        {
            get
            {
                return _orgID;
            }
            set
            {
                _orgID = value;
                UpdateFieldValue("OrgID", value);
            }
        }

        public int? StoreID
        {
            get
            {
                return _storeID;
            }
            set
            {
                _storeID = value;
                UpdateFieldValue("StoreID", value);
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

        public string FullName_AR
        {
            get
            {
                return _fullName_AR;
            }
            set
            {
                _fullName_AR = value;
                UpdateFieldValue("FullName_AR", value);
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

        public int? PhotoLength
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

        public int? OrId
        {
            get
            {
                return _orId;
            }
            set
            {
                _orId = value;
                UpdateFieldValue("OrId", value);
            }
        }

        public int? StrId
        {
            get
            {
                return _strId;
            }
            set
            {
                _strId = value;
                UpdateFieldValue("StrId", value);
            }
        }

        public string StoreName
        {
            get
            {
                return _storeName;
            }
            set
            {
                _storeName = value;
                UpdateFieldValue("StoreName", value);
            }
        }

        public string Name
        {
            get
            {
                return _name;
            }
            set
            {
                _name = value;
                UpdateFieldValue("Name", value);
            }
        }

        public decimal? PettyBalances
        {
            get
            {
                return _pettyBalances;
            }
            set
            {
                _pettyBalances = value;
                UpdateFieldValue("PettyBalances", value);
            }
        }

        public FieldValue this[UserProfile1DataField field]
        {
            get
            {
                return this[field.ToString()];
            }
        }
    }
}
