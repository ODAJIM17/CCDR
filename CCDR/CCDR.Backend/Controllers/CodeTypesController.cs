using CCDR.Backend.UnitsOfWork.Interfaces;
using CCDR.Share.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CCDR.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CodeTypesController : GenericController<CodeType>
    {
        public CodeTypesController(IGenericUnitOfWork<CodeType> unitOfWork) : base(unitOfWork)
        {
        }
    }
}