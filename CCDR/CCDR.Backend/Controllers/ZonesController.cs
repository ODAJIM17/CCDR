using CCDR.Backend.Data;
using CCDR.Backend.UnitsOfWork.Interfaces;
using CCDR.Share.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CCDR.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ZonesController : GenericController<Zone>
    {
        public ZonesController(IGenericUnitOfWork<Zone> unitOfWork) : base(unitOfWork)
        {
        }
    }
}