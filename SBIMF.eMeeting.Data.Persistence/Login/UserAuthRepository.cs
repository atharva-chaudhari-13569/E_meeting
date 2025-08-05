using SBIMF.eMeeting.DTO.Login;
using SBIMF.eMeeting.Interface.Login;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Data.Persistence.Login
{
    public class UserAuthRepository : IUserAuthRepository
    {
        public Task<Tuple<bool, string, UserDetailDTO>> UserLogin(UserAuthRequestDTO userAuthRequestDTO)
        {
            throw new NotImplementedException();
        }
    }
}
