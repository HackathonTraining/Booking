using Airbnb.Api.Services.Common;
using Microsoft.AspNetCore.Mvc;

namespace Airbnb.Api.Controllers;

[ApiController]
[Produces("application/json")]
public abstract class BaseApiController : ControllerBase
{
    protected static bool TryGetCurrentUserId(IUserContext userContext, out Guid userId)
    {
        if (userContext.UserId is { } id)
        {
            userId = id;
            return true;
        }

        userId = Guid.Empty;
        return false;
    }
}
