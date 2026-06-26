using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.ViewModels.Members
{
    public class    MemberViewModel
    {
        public int Id { get; set; }
        public string? Photo { get; set; }
        public string Name { get; set; } = default!;
        public string Email{ get; set; } = default!;
        public string Phone{ get; set; } = default!;
        public string Gender{ get; set; } = default!;

        //Member Detials
        public string DataOfBirth { get; set; } = default!;
        public string Address { get; set; } = default!;
        public string? PlanName { get; set; } = default!;
        public string? MemberShipStartDate{ get; set; } = default!;
        public string? MemberShipEndDate{ get; set; } = default!;

    }
}
