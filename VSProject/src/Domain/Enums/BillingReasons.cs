using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkCare.Appointment.Domain.Enums
{
    public class BillingReasons
    {
        /*
         * 1= Item (optional and conditional components) ordered in Protocol for appointment but not perform at the clinic (provider) location.
         * 2= Item ordered in Protocol for appointment but performed at the clinic (provider) location with bad quality.
         * 3= Item ordered in Protocol for appointment and not perform due to EE refusing.
         * 4= Item ordered in Protocol for appointment and not perform due to EE refusing because they have already taken that exam in near past and able to provide the proof or certificate.
         * 5= Item (Standard components) ordered in Protocol for appointment, but not performed at the clinic (provider) location.
         */

        public enum IsPayToClinic
        {
            False = 1 | 2 | 3 | 4 | 5
        }

        public enum IsChargeToCustomer
        {
            False = 1 | 2 | 3 | 4,
            True = 5
        }

    }
}
