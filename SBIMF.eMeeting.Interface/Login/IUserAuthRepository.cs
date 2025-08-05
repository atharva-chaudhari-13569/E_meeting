using SBIMF.eMeeting.DTO.Login;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Interface.Login
{
    public interface IUserAuthRepository
    {
        Task<Tuple<bool, string, UserDetailDTO>> UserLogin(UserAuthRequestDTO userAuthRequestDTO);
    }
}
