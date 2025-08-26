using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClinicCare.Infrastructure.Enums;

namespace ClinicCare.Infrastructure.Entities.Payments
{
    public class Payment
    {
        public int PaymentId { get; set; }
        public int AppointmentId { get; set; }      // 1-1
        public decimal Amount { get; set; }
        public PaymentMethod Method { get; set; } = PaymentMethod.Cash;
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
        public DateTime? PaidAt { get; set; }
        public string? TransactionId { get; set; }  // từ cổng thanh toán
        public string? ProviderRef { get; set; }    // ref VNPay/PayPal

        public Core.Appointment Appointment { get; set; } = null!;
    }
}
