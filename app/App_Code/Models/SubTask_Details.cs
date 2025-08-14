using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using MyCompany.Data;

namespace MyCompany.Models
{
    public enum SubTask_DetailsDataField
    {

        SubTaskID,

        TaskID,

        EmpID,

        SubTaskName,

        StartDate,

        EndDate,

        EffortHours,

        CreatedBy,

        CreatedDatetime,

        UpdatedBy,

        UpdatedDatetime,
    }

    public partial class SubTask_DetailsModel : BusinessRulesObjectModel
    {

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private long? _subTaskID;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private int? _taskID;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private int? _empID;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private string _subTaskName;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private DateTime? _startDate;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private DateTime? _endDate;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private long? _effortHours;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private string _createdBy;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private DateTime? _createdDatetime;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private string _updatedBy;

        [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
        private DateTime? _updatedDatetime;

        public SubTask_DetailsModel()
        {
        }

        public SubTask_DetailsModel(BusinessRules r) :
                base(r)
        {
        }

        public long? SubTaskID
        {
            get
            {
                return _subTaskID;
            }
            set
            {
                _subTaskID = value;
                UpdateFieldValue("SubTaskID", value);
            }
        }

        public int? TaskID
        {
            get
            {
                return _taskID;
            }
            set
            {
                _taskID = value;
                UpdateFieldValue("TaskID", value);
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

        public string SubTaskName
        {
            get
            {
                return _subTaskName;
            }
            set
            {
                _subTaskName = value;
                UpdateFieldValue("SubTaskName", value);
            }
        }

        public DateTime? StartDate
        {
            get
            {
                return _startDate;
            }
            set
            {
                _startDate = value;
                UpdateFieldValue("StartDate", value);
            }
        }

        public DateTime? EndDate
        {
            get
            {
                return _endDate;
            }
            set
            {
                _endDate = value;
                UpdateFieldValue("EndDate", value);
            }
        }

        public long? EffortHours
        {
            get
            {
                return _effortHours;
            }
            set
            {
                _effortHours = value;
                UpdateFieldValue("EffortHours", value);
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

        public FieldValue this[SubTask_DetailsDataField field]
        {
            get
            {
                return this[field.ToString()];
            }
        }
    }
}
