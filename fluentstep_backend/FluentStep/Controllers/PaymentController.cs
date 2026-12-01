using Microsoft.AspNetCore.Mvc;
using FluentStep.DAL.Data;
using FluentStep.DAL.Models;

[Route("api/[controller]")]
[ApiController]
public class PaymentController : ControllerBase
{
    private readonly IConfiguration _config;
    private readonly FsaDbContext _context;

    public PaymentController(IConfiguration config, FsaDbContext context)
    {
        _config = config;
        _context = context;
    }

    // ============================ CREATE PAYMENT ============================
    [HttpPost("create-payment")]
    public IActionResult CreatePayment(int userId, int levelId)
    {
        string vnp_Url = _config["VNPay:BaseUrl"];

        string vnp_ReturnUrl = $"{_config["VNPay:ReturnUrl"]}?userId={userId}&levelId={levelId}";

        string vnp_TmnCode = _config["VNPay:TmnCode"];
        string vnp_HashSecret = _config["VNPay:HashSecret"];

        // Lấy level
        var level = _context.Levels.FirstOrDefault(x => x.Id == levelId);
        if (level == null)
            return BadRequest("Level not found");

        if (!level.Is_Active)
            return BadRequest("Level này đã bị khóa");

        if (level.Price <= 0)
            return BadRequest("Giá level không hợp lệ");

        long amount = (long)level.Price * 100;

        VnPayLibrary vnp = new VnPayLibrary();
        vnp.AddRequestData("vnp_Version", "2.1.0");
        vnp.AddRequestData("vnp_Command", "pay");
        vnp.AddRequestData("vnp_TmnCode", vnp_TmnCode);
        vnp.AddRequestData("vnp_Amount", amount.ToString());
        vnp.AddRequestData("vnp_CurrCode", "VND");
        vnp.AddRequestData("vnp_TxnRef", DateTime.Now.Ticks.ToString());
        vnp.AddRequestData("vnp_OrderInfo", $"Thanh toan level #{levelId}");
        vnp.AddRequestData("vnp_OrderType", "other");
        vnp.AddRequestData("vnp_Locale", "vn");
        vnp.AddRequestData("vnp_ReturnUrl", vnp_ReturnUrl);
        vnp.AddRequestData("vnp_IpAddr", HttpContext.Connection.RemoteIpAddress?.ToString());
        vnp.AddRequestData("vnp_CreateDate", DateTime.Now.ToString("yyyyMMddHHmmss"));

        string paymentUrl = vnp.CreateRequestUrl(vnp_Url, vnp_HashSecret);

        return Ok(new { paymentUrl });
    }

    // ============================ VNPay RETURN ============================
    [HttpGet("vnpay-return")]
    public IActionResult VNPayReturn()
    {
        var query = HttpContext.Request.Query;

        string responseCode = query["vnp_ResponseCode"];
        string userId = query["userId"];
        string levelId = query["levelId"];

        if (responseCode == "00")
        {
            var payment = new Payment()
            {
                UserId = int.Parse(userId),
                LevelId = int.Parse(levelId),
                Amount = long.Parse(query["vnp_Amount"]) / 100,
                TransactionNo = query["vnp_TransactionNo"],
                BankCode = query["vnp_BankCode"],
                CreatedDate = DateTime.Now,
                Status = "Success"
            };

            _context.Payments.Add(payment);

            var userLevel = new UserLevel
            {
                UserId = int.Parse(userId),
                LevelId = int.Parse(levelId),
                EnrolledAt = DateTime.Now
            };

            _context.UserLevels.Add(userLevel);
            _context.SaveChanges();

            return Redirect($"http://localhost:4200/payment-success?status=success&levelId={levelId}");
        }

        return Redirect($"http://localhost:4200/payment-success?status=failed");
    }

    // ============================ CHECK PURCHASED ============================
    [HttpGet("check")]
    public IActionResult CheckPurchased(int userId, int levelId)
    {
        bool purchased = _context.UserLevels
            .Any(x => x.UserId == userId && x.LevelId == levelId);

        return Ok(new { purchased });
    }
}
