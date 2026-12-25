using CCDR.Backend.UnitsOfWork.Interfaces;
using CCDR.Share.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CCDR.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CaseTypeController : GenericController<CaseType>
    {
        public CaseTypeController(IGenericUnitOfWork<CaseType> unitOfWork) : base(unitOfWork)
        {
        }
    }
}