using System.Text.RegularExpressions;

namespace JM.UI.Client.Services;

/// <summary>
/// Normalises a browser route to the path shape stored in dbo.Routes
/// ("/ItemsAdd/12" -> "/ItemsAdd/{Id:int}"). One implementation is shared by the
/// navigation guard and the button-level action guard, so they can never disagree.
/// </summary>
public static class RoutePathHelper
{
    public static string Normalize(string path)
    {
        path = "/" + (path ?? string.Empty).TrimStart('/');
        return Regex.Replace(
            path,
            @"/\d+$",
            _ =>
            {
                if (path.Contains("/GroupRoutePermissionAdd") || path.Contains("/GroupActionPermissionsAdd"))
                    return "/{GroupId:int}";
                if (path.Contains("/PurchaseEntry/Draft"))
                    return "/{DraftId:int}";
                if (path.Contains("/BanksAdd"))
                    return "/{BanksID:int}";
                if (path.Contains("/DesignationAdd"))
                    return "/{DesignationID:int}";
                if (path.Contains("/SizesAdd"))
                    return "/{SizesID:int}";
                if (path.Contains("/ActionAdd"))
                    return "/{ActionId:int}";
                return "/{Id:int}";
            });
    }
}
