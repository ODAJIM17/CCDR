using CCDR.Share.Entities;

namespace CCDR.Backend.Data
{
    public class SeedDb
    {
        private readonly DataContext _context;

        public SeedDb(DataContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            await _context.Database.EnsureCreatedAsync();
            await CheckCaseTypesAsync();
            await CheckFieldTypesAsync();
            await CheckCodeActionsAsync();
            await CheckZonesActionsAsync();
            await CheckCodeTypesActionsAsync();
        }

        private async Task CheckCodeTypesActionsAsync()
        {
            if (!_context.CodeTypes.Any())
            {
                _context.CodeTypes.Add(new CodeType { Name = "Commercial" });
                _context.CodeTypes.Add(new CodeType { Name = "Residential" });
                _context.CodeTypes.Add(new CodeType { Name = "Public" });
            }

            await _context.SaveChangesAsync();
        }

        private async Task CheckZonesActionsAsync()
        {
            if (!_context.Zones.Any())
            {
                _context.Zones.Add(new Zone { Name = "E1" });
                _context.Zones.Add(new Zone { Name = "E3" });
            }

            await _context.SaveChangesAsync();
        }

        private async Task CheckCodeActionsAsync()
        {
            if (!_context.CodeActions.Any())
            {
                _context.CodeActions.Add(new CodeAction { Name = "Office" });
                _context.CodeActions.Add(new CodeAction { Name = "Research" });
                _context.CodeActions.Add(new CodeAction { Name = "Field" });
            }

            await _context.SaveChangesAsync();
        }

        private async Task CheckFieldTypesAsync()
        {
            if (!_context.FieldTypes.Any())
            {
                _context.FieldTypes.Add(new FieldType { Name = "Artist/Vendors" });
                _context.FieldTypes.Add(new FieldType { Name = "Dog Detail" });
                _context.FieldTypes.Add(new FieldType { Name = "Bulk Waste Out Early" });
            }

            await _context.SaveChangesAsync();
        }

        private async Task CheckCaseTypesAsync()
        {
            if (!_context.CaseTypes.Any())
            {
                _context.CaseTypes.Add(new CaseType { Name = "Property Maintenance" });
                _context.CaseTypes.Add(new CaseType { Name = "City Code" });
                _context.CaseTypes.Add(new CaseType { Name = "Zoning" });
                _context.CaseTypes.Add(new CaseType { Name = "Sanitation" });
            }

            await _context.SaveChangesAsync();
        }
    }
}