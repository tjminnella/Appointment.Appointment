using Google.Protobuf;
using Google.Protobuf.WellKnownTypes;
using MySqlX.XDevAPI.Relational;
using NodaTime.Text;
using System;
using System.Globalization;

namespace WorkCare.Appointment.Function.Dtos
{
    public class GetAllAppointmentsDto
    {
        private const int _PAGESIZE_DEFAULT = 20;
        private const int _PAGESIZE_MIN = 1;
        private const int _PAGESIZE_MAX = 50;

        private const int _PAGENUMBER_DEFAULT = 1;
        private const int _PAGENUMBER_MIN = 1;
        private readonly Dictionary<string, string> _rowStatus;
        public GetAllAppointmentsDto(string? querybyfreetext, string? pageSize, string? pageNumber, string? isEnabled,string? employeeId, string? providerId, string? primaryStatus, string? authorizationNumber, string? employeeIds, string? appointmentIds, string? apppointmentStartDate, string? appointmentEndDate)
        {
            _rowStatus = new Dictionary<string, string>
                {
                    { "enabled", "enabled" },
                    { "disabled", "disabled" },
                    { "all", "all" }
                };

            if (string.IsNullOrEmpty(querybyfreetext))
            {
                Querybyfreetext = string.Empty;
            }
            else
            {
                Querybyfreetext = querybyfreetext;
            }
            
            if (string.IsNullOrEmpty(employeeId))
            {
                QueryByEmployeeId = string.Empty;
            }
            else
            {
                QueryByEmployeeId = employeeId;
            }

            if (string.IsNullOrEmpty(providerId))
            {
                QueryByProviderId = string.Empty;
            }
            else
            {
                QueryByProviderId = providerId;
            }

            if (pageSize == null)
            {
                PageSize = _PAGESIZE_DEFAULT;
            }
            else
            {
                if (int.TryParse(pageSize, out var value))
                {
                    if (value < _PAGESIZE_MIN || value > _PAGESIZE_MAX)
                    {
                        throw new Exception($"Page size must be between {_PAGESIZE_MIN} and {_PAGESIZE_MAX}");
                    }
                    else
                    {
                        PageSize = value;
                    }
                }
                else
                {
                    throw new Exception($"Page size must be between {_PAGESIZE_MIN} and {_PAGESIZE_MAX}");
                }
            }

            if (pageNumber == null)
            {
                PageNumber = _PAGENUMBER_DEFAULT;
            }
            else
            {
                //Todo: pageSize => pageNumber DONE
                //if (int.TryParse(pageSize, out var value)) --make sure this works
                if (int.TryParse(pageNumber, out var value))
                    {
                    if (value < _PAGENUMBER_MIN)
                    {
                        throw new Exception($"Page number must be valid number");
                    }
                    else
                    {
                        PageNumber = value;
                    }
                }
                else
                {
                    throw new Exception($"Page number must be valid number");
                }
            }

            if (string.IsNullOrEmpty(isEnabled))
            {
                IsEnabled = _rowStatus["enabled"].ToString();
            }
            else
            {
                if (_rowStatus.ContainsValue(isEnabled))
                {
                    IsEnabled = _rowStatus[isEnabled].ToString();
                }
                else
                {
                    throw new Exception($"Invalid IsEnabled parameter value");
                }
            }

            Offset = (PageNumber - 1) * PageSize;

            if (primaryStatus == null)
            {
                PrimaryStatus = 0;
            }
            else
            {
                if (int.TryParse(primaryStatus, out var value))
                {
                    PrimaryStatus = value;  
                }
                else
                {
                    PrimaryStatus = 0;
                }
            }
            if (!string.IsNullOrEmpty(authorizationNumber))
            {
                var isNumeric = int.TryParse(authorizationNumber, out int n);
                if (isNumeric)
                {
                    AuthorizationNumber = n;
                }
            }

            if(!string.IsNullOrEmpty(employeeIds))
            {
                EmployeeIds = employeeIds.Split(',');
            }

            if(!string.IsNullOrEmpty(apppointmentStartDate))
            {
                DateTime myDate;
                if (!DateTime.TryParse($"{apppointmentStartDate}  00:00:00", out myDate))
                {
                    throw new Exception($"Invalid Appointment Start Date parameter value");
                }
                AppointmentStartDate= myDate;
            }

            if (!string.IsNullOrEmpty(appointmentIds))
            {
                AppointmentIds = appointmentIds.Split(',');
            }

            if (!string.IsNullOrEmpty(apppointmentStartDate))
            {
                DateTime myDate;
                if (!DateTime.TryParse($"{apppointmentStartDate}  00:00:00", out myDate))
                {
                    throw new Exception($"Invalid Appointment Start Date parameter value");
                }
                AppointmentStartDate = myDate;
            }

            if (!string.IsNullOrEmpty(appointmentEndDate))
            {
                DateTime myDate;
                if (!DateTime.TryParse($"{appointmentEndDate}  23:59:59", out myDate))
                {
                    throw new Exception($"Invalid Appointment End Date parameter value");
                }
                AppointmentEndDate = myDate;
            }
        }

        public string Querybyfreetext { get; private set; }
        public int PageSize { get; private set; }
        public int PageNumber { get; private set; }
        public int Offset { get; private set; }
        public string IsEnabled { get; private set; }
        public string QueryByEmployeeId { get; private set; }
        public string QueryByProviderId { get; private set; }
        public int PrimaryStatus { get; private set; }
        public int AuthorizationNumber { get; private set; }
        public string[] EmployeeIds { get; private set; }
        public string[] AppointmentIds { get; private set; }
        public DateTime AppointmentStartDate { get; set; }
        public DateTime AppointmentEndDate { get; set; }

    }
}
