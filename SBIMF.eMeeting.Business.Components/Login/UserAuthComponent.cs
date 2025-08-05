using SBIMF.eMeeting.DTO.Login;
using SBIMF.eMeeting.Interface.Login;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Business.Components.Login
{
    public class UserAuthComponent
    {
        private readonly IUserAuthRepository _userAuthRepository;

        public UserAuthComponent(IUserAuthRepository userAuthRepository)
        {
            _userAuthRepository = userAuthRepository;
        }
        public async Task<Tuple<bool, string, UserDetailDTO>> UserLogin(UserAuthRequestDTO userAuthRequestDTO)
        {
            bool result = false;
            string msg = string.Empty;
            UserDetailDTO userDetailDTO = new UserDetailDTO();

            try
            {
                //await _userAuthDAL.UserLogin(userAuthRequestDTO);
                msg = "Login successfully";
                result = true;

                userDetailDTO = new UserDetailDTO
                {
                    firstName = "test1",
                    lastName = "test2",
                };

                return new Tuple<bool, string, UserDetailDTO>(result, msg, userDetailDTO);
            }

            catch (Exception ex)
            {
                result = false;
                msg = "Something went wrong";
                return new Tuple<bool, string, UserDetailDTO>(result, msg, userDetailDTO);
            }
        }
    }
}
