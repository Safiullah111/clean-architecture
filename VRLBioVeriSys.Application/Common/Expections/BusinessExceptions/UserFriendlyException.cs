namespace VRLBioVeriSys.Application.Contract.Common.Expections.BusinessExceptions;

public class UserFriendlyException : BusinessException
{
    public UserFriendlyException(string message, string code) : base(message, code)
    {
    }
}
