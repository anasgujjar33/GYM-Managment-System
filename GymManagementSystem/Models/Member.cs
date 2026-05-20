using System;

namespace GymManagementSystem.Models
{
    public class Member
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public DateTime JoinDate { get; set; }
        public string MembershipPlan { get; set; }
        public decimal MonthlyFee { get; set; }
    }
}
