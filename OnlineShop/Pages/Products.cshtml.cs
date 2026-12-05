using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlineShop.Data;
using OnlineShop.Models;

namespace OnlineShop.Pages;

public class ProductsModel : PageModel
{
    private readonly AppDbContext _db;

    public List<Product> Products { get; set; }
    public string SelectedCategory { get; set; }

    public ProductsModel(AppDbContext db)
    {
        _db = db;
    }

    public void OnGet(string category)
    {
        SelectedCategory = category;

        if (string.IsNullOrEmpty(category))
        {
            Products = _db.Products.ToList();
        }
        else
        {
            Products = _db.Products.Where(p => p.Category == category).ToList();
        }
    }

    //public IActionResult OnPostAddToCart(int productId, int quantity)
    //{
    //    var sessionId = GetOrCreateSessionId();
    //    var product = _db.Products.Find(productId);

    //    if (product == null || quantity <= 0)
    //        return RedirectToPage();

    //    var existingItem = _db.CartItems
    //        .FirstOrDefault(c => c.SessionId == sessionId && c.ProductId == productId);

    //    if (existingItem != null)
    //    {
    //        existingItem.Quantity += quantity;
    //    }
    //    else
    //    {
    //        _db.CartItems.Add(new CartItem
    //        {
    //            SessionId = sessionId,
    //            ProductId = productId,
    //            Quantity = quantity
    //        });
    //    }

    //    _db.SaveChanges();
    //    return RedirectToPage("Cart");
    //}

    //private string GetOrCreateSessionId()
    //{
    //    const string sessionKey = "SessionId";
    //    if (!HttpContext.Session.TryGetValue(sessionKey, out byte[] sessionIdBytes))
    //    {
    //        var sessionId = Guid.NewGuid().ToString();
    //        HttpContext.Session.SetString(sessionKey, sessionId);
    //        return sessionId;
    //    }
    //    return System.Text.Encoding.UTF8.GetString(sessionIdBytes);
    //}
}
