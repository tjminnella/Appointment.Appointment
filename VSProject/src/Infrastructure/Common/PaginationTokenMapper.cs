using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkCare.Appointment.Infrastructure.Mappers
{
    public static class PaginationTokenMapper
    {
        private static string? _PaginationToken;
        public static string Token
        {
            set
            {
                _PaginationToken = value;
            }
            get
            {
                if (_PaginationToken == null) _PaginationToken = null;
                return _PaginationToken;
            }
        }

    }
}
