using CCDR.Backend.UnitsOfWork.Interfaces;
using CCDR.Share.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CCDR.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CodeActionController : GenericController<CodeAction>
    {
        public CodeActionController(IGenericUnitOfWork<CodeAction> unitOfWork) : base(unitOfWork)
        {
        }
    }
}