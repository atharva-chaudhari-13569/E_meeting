using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.DTO.Login
{
    public class UserAuthDTO
    {

    }
    public class UserAuthRequestDTO
    {
        public string userName { get; set; }
        public string password { get; set; }
    }
    public class UserDetailDTO
    {   
        public string firstName { get; set; } 
        public string lastName { get; set; }

    }
}
