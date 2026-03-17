using VRLBioVeriSys.Application.Contract.Common.Expections.BusinessExceptions;

namespace VRLBioVeriSys.Application.Contract.Common.Expections;


public class UserException : BusinessException
{
    public UserException(string message, string code) : base(message, code)
    {
    }
}