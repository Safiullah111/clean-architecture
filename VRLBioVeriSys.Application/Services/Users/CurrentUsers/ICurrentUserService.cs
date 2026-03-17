using System;
using System.Collections.Generic;
using System.Text;

namespace VRLBioVeriSys.Application.Services.Users.CurrentUsers;

public interface ICurrentUser
{
    string? Id { get; }
    string? UserName { get; }
    string? Email { get; }
    bool IsAuthenticated { get; }
    IReadOnlyList<string> Roles { get; }

    bool IsInRole(string role);
}
