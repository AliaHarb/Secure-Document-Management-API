namespace Secure_Document_Management_API
{
    using Microsoft.AspNetCore.Mvc;

   
    public class CheckPermissionAttribute : TypeFilterAttribute
    {
        public CheckPermissionAttribute(string permission) : base(typeof(PermissionFilter))
        {
            Arguments = new object[] { permission };
        }
    }
}
