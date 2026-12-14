using System;
using System.Collections.Generic;
using System.Text;

namespace K3_Project
{
    public class LoanRequest
    {
        public int LoanRequestId { get; }
        public string RequesterName { get; }
        public string RequesterEmail { get; }
        public DateTime CreatedAt { get; }
        public DateTime StartDate { get; }
        public DateTime EndDate { get; }
        public int FKEquipmentId { get; }

        public LoanRequest(int loanRequestId, string requesterName, string requesterEmail, DateTime createdAt, DateTime startDate, DateTime endDate, int fKEquipmentId)
        {
            LoanRequestId = loanRequestId;
            RequesterName = requesterName;
            RequesterEmail = requesterEmail;
            CreatedAt = createdAt;
            StartDate = startDate;
            EndDate = endDate;
            FKEquipmentId = fKEquipmentId;
        }
    }
}
