using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalesBuzz.Shared.Filters;
using SalesBuzzExtension.Api.Data;
using SalesBuzzExtension.Api.Models;



namespace SalesBuzzExtension.Api.Controllers;

public class PatchOperation
{
    public string? Op { get; set; }

    public string? Path { get; set; }

    public JsonElement Value { get; set; }
}

[ApiController]
[Route("api/items")]
[Authorize]
public class ItemsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ItemsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // =========================================================
    // GET ALL ITEMS
    // GET /api/items
    // =========================================================
    [HttpGet]
    [HasPermission("products", PermissionKind.Read)]
    public async Task<IActionResult> GetAllItems(
        [FromQuery(Name = "$skip")] int skip = 0,
        [FromQuery(Name = "$top")] int top = 20)
    {
        top = Math.Clamp(top, 1, 200);
        skip = Math.Max(skip, 0);

        var query = _context.Items
            .AsNoTracking()
            .OrderBy(x => x.ItemNo);

        var total = await query.CountAsync();

        var data = await query
            .Skip(skip)
            .Take(top)
            .ToListAsync();

        return Ok(new
        {
            value = data,
            count = total
        });
    }


    // =========================================================
    // GET ITEM BY NUMBER
    // GET /api/items/{itemNo}
    // =========================================================
    [HttpGet("{itemNo}")]
    [HasPermission("products", PermissionKind.Read)]
    public async Task<IActionResult> GetItem(string itemNo)
    {
        var item = await _context.Items
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ItemNo == itemNo);

        if (item is null)
            return NotFound();

        return Ok(new
        {
            value = new[] { item },
            count = 1
        });
    }


    // =========================================================
    // CREATE ITEM
    // POST /api/items
    // =========================================================
    [HttpPost]
    [HasPermission("products", PermissionKind.Create)]
    public async Task<IActionResult> Create(Item item)
    {
        if (await _context.Items.AnyAsync(x => x.ItemNo == item.ItemNo))
        {
            return Conflict(new
            {
                message = "Item number already exists."
            });
        }

        item.Buid = string.IsNullOrWhiteSpace(item.Buid)
            ? "C100"
            : item.Buid;

        item.CreatedOn = DateTime.UtcNow;
        item.CreatedBy = User.Identity?.Name;

        _context.Items.Add(item);

        await _context.SaveChangesAsync();

        return Ok(item);
    }


    // =========================================================
    // UPDATE ITEM
    // PATCH /api/items/{itemNo}
    // =========================================================
    [HttpPatch("{itemNo}")]
    [HasPermission("products", PermissionKind.Update)]
    [Consumes("application/json-patch+json")]
    public async Task<IActionResult> Update(
       string itemNo,
       [FromBody] List<PatchOperation> patchDoc)
    {
        var item = await _context.Items
            .FirstOrDefaultAsync(x => x.ItemNo == itemNo);

        if (item is null)
        {
            return NotFound(new
            {
                message = "Item not found."
            });
        }

        if (patchDoc == null || patchDoc.Count == 0)
        {
            return BadRequest(new
            {
                message = "Patch document is required."
            });
        }

        try
        {
            foreach (var operation in patchDoc)
            {
                var op = operation.Op?.ToLowerInvariant();
                var path = operation.Path?
                    .TrimStart('/')
                    .ToLowerInvariant();

                if (op != "replace" && op != "add")
                {
                    return BadRequest(new
                    {
                        message = $"Unsupported operation: {operation.Op}"
                    });
                }

                switch (path)
                {
                    case "itemnamee":
                        item.ItemNameE = operation.Value.GetString();
                        break;

                    case "itemnamea":
                        item.ItemNameA = operation.Value.GetString();
                        break;

                    case "defaultuom":
                        item.DefaultUOM =
                            operation.Value.GetString()
                            ?? item.DefaultUOM;
                        break;

                    case "brandno":
                        item.BrandNo = operation.Value.GetString();
                        break;

                    case "groupid":
                        item.GroupID = operation.Value.GetString();
                        break;

                    case "categoryid":
                        item.CategoryID = operation.Value.GetString();
                        break;

                    case "buid":
                        item.Buid =
                            operation.Value.GetString()
                            ?? item.Buid;
                        break;

                    case "barcode1":
                        item.Barcode1 = operation.Value.GetString();
                        break;

                    case "barcode2":
                        item.Barcode2 =
                            operation.Value.GetString()
                            ?? item.Barcode2;
                        break;

                    case "enablereturn":

                        if (operation.Value.ValueKind ==
                            JsonValueKind.Number)
                        {
                            item.EnableReturn =
                                operation.Value.GetByte();
                        }
                        else if (
                            operation.Value.ValueKind ==
                            JsonValueKind.True ||
                            operation.Value.ValueKind ==
                            JsonValueKind.False)
                        {
                            item.EnableReturn =
                                (byte)(
                                    operation.Value.GetBoolean()
                                        ? 1
                                        : 0
                                );
                        }

                        break;

                    default:
                        return BadRequest(new
                        {
                            message =
                                $"Unknown field: {operation.Path}"
                        });
                }
            }

            await _context.SaveChangesAsync();

            return Ok(item);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = "Failed to update item.",
                error = ex.Message,
                innerError = ex.InnerException?.Message
            });
        }
    }


    // =========================================================
    // DELETE ITEM
    // DELETE /api/items/{itemNo}
    // =========================================================
    [HttpDelete("{itemNo}")]
    [HasPermission("products", PermissionKind.Delete)]
    public async Task<IActionResult> Delete(string itemNo)
    {
        var item = await _context.Items
            .FirstOrDefaultAsync(x => x.ItemNo == itemNo);

        if (item is null)
        {
            return NotFound(new
            {
                message = "Item not found."
            });
        }

        _context.Items.Remove(item);

        await _context.SaveChangesAsync();

        return NoContent();
    }
}