using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntity.ViewModels
{
    public class UserListItemViewModel
    {
        public string Id { get; set; }
        public string? AspNetUserId { get; set; }
        public string NameOrEmail { get; set; }
        public string? Email { get; set; }
        public DateTime JoinedAt { get; set; }
        public bool IsActive { get; set; }
        public int OrdersCount { get; set; }
    }



}
