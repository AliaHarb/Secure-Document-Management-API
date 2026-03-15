using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Secure_Document_Management_API.Controllers
{
        [Route("api/[controller]")]
        [ApiController]
        [Authorize] 
        public class DocumentsController : ControllerBase
        {
        private readonly IAuthorizationService _authorizationService;

      
        public DocumentsController(IAuthorizationService authorizationService)
        {
            _authorizationService = authorizationService;
        }

        [HttpGet]
            [Authorize(Roles = "Admin,Editor")]
            public IActionResult GetAll() => Ok("All documents list");

            [HttpPost]
            [CheckPermission("CreateDoc")]
            public IActionResult Create() => Ok("Document Created!");

         
            [HttpPut("{id}")]
            [CheckPermission("UpdateDoc")]
            public IActionResult Update(int id) => Ok($"Document {id} Updated!");

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {

            int documentOwnerId = 1;


            var authorizationResult = await _authorizationService.AuthorizeAsync(User, documentOwnerId, "DocumentOwnerOrAdmin");

            if (authorizationResult.Succeeded)
            {
                return Ok($"Document {id} deleted successfully.");
            }

            return Forbid();
        }
    }
    }
