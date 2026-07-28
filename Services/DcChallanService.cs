using DhandaiEnterprise.Data;
using DhandaiEnterprise.Models;
using Microsoft.EntityFrameworkCore;
namespace DhandaiEnterprise.Services;

public interface IDcChallanService
{
    Task<List<DcChallan>> All ();
    Task<DcChallan?> Get (int id);
    Task<string> NextNo ();
    Task<int> Save (DcEditVm vm);
    Task Delete (int id);
    List<EwaySummaryVm> Summary (DcChallan dc);
}
public class DcChallanService (AppDbContext db) : IDcChallanService
{
    public Task<List<DcChallan>> All () => db.DcChallans.OrderByDescending( x => x.Date ).ThenByDescending( x => x.Id ).ToListAsync();
    public Task<DcChallan?> Get (int id) => db.DcChallans.Include( x => x.Items ).ThenInclude( x => x.Product ).FirstOrDefaultAsync( x => x.Id == id );
    public async Task<string> NextNo ()
    {
        var n = await db.DcChallans.CountAsync() + 1;
        return $"DC-{DateTime.Today:yyyyMMdd}-{n:0000}";
    }
    public async Task<int> Save (DcEditVm vm)
    {
        if (vm.Items == null || vm.Items.Count == 0) throw new InvalidOperationException( "Add at least one product row." );
        DcChallan dc;
        if (vm.Id == 0)
        {
            dc = new();
            db.Add( dc );
        }
        else
        {
            dc = await db.DcChallans.Include( x => x.Items ).FirstAsync( x => x.Id == vm.Id );
            db.DcChallanItems.RemoveRange( dc.Items );
        }
        dc.Date = vm.Date;
        dc.DcNo = vm.DcNo;
        dc.EwayBillNo = vm.EwayBillNo;
        dc.Items = vm.Items.Where( x => x.ProductId > 0 && x.Quantity > 0 ).Select( x => new DcChallanItem
        {
            ProductId = x.ProductId,
            Quantity = x.Quantity,
            Nos = x.Nos,
            Description = x.Description
        } ).ToList();
        await db.SaveChangesAsync();
        return dc.Id;
    }
    public async Task Delete (int id)
    {
        var d = await db.DcChallans.FindAsync( id );
        if (d != null)
        {
            db.Remove( d );
            await db.SaveChangesAsync();
        }
    }
    public List<EwaySummaryVm> Summary (DcChallan dc) => dc.Items.GroupBy( x => x.Product!.HsnCode ).Select( g => new EwaySummaryVm
    {
        HsnCode = g.Key,
        Quantity = g.Sum( x => x.Quantity ),
        TotalAmount = g.Sum( x => x.Quantity * x.Product!.Rate )
    } ).ToList();
}