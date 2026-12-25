using CCDR.Backend.UnitsOfWork.Interfaces;
using CCDR.Share.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CCDR.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FieldTypeController : GenericController<FieldType>
    {
        public FieldTypeController(IGenericUnitOfWork<FieldType> unitOfWork) : base(unitOfWork)
        {
        }
    }
}