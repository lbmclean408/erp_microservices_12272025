using Discount.Data;
using Discount.Grpc;
using Discount.Models;
using Grpc.Core;
using Mapster;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Discount.Services
{
    public class DiscountService(DiscountContext dbContext, ILogger<DiscountService> logger)
                : DiscountProtoService.DiscountProtoServiceBase
    {
        public override async Task<CouponModel> GetDiscount(GetDiscountRequest request, ServerCallContext context)
        {
            var productId = Guid.Parse(request.ProductId);
            var coupon = await dbContext.Coupons.FirstOrDefaultAsync(p => p.ProductId == productId);
            if (coupon == null)
            {
                coupon = new Coupon { Id = Guid.NewGuid(), Amount = 0, Description = "", ProductId = Guid.NewGuid() };
            }
            var couponModel = coupon.Adapt<CouponModel>();

            return couponModel;

        }
        public override async Task<CouponModel> CreateDiscount(CreateDiscountRequest request, ServerCallContext context)
        {
            var coupon = new Coupon()
            {
                Id = Guid.NewGuid(),
                Amount = request.Coupon.Amount,
                Description = request.Coupon.Description,
                Active = true,
                ProductId = Guid.Parse(request.Coupon.ProductId)
            };

            dbContext.Coupons.Add(coupon);
            await dbContext.SaveChangesAsync();
            var couponModel = coupon.Adapt<CouponModel>();
            return couponModel;
        }
        public override async Task<CouponModel> UpdateDiscount(UpdateDiscountRequest request, ServerCallContext context)
        {
            var couponId = Guid.Parse(request.Coupon.Id);
            var coupon = await dbContext.Coupons.FindAsync(couponId);
            if (coupon == null)
            {
                coupon = new Coupon { Id = Guid.NewGuid(), Amount = 0, Description = "", ProductId = Guid.NewGuid() };
            }
            else
            {
                coupon.Amount = request.Coupon.Amount;
                coupon.Description = request.Coupon.Description;
                coupon.ProductId = Guid.Parse(request.Coupon.ProductId);
                coupon.Active = request.Coupon.Active;
                await dbContext.SaveChangesAsync();
            }
            var couponModel = coupon.Adapt<CouponModel>();
            return couponModel;
        }
        public override async Task<CouponModel> DeleteDiscount(DeleteDiscountRequest request, ServerCallContext context)
        {
            var couponId = Guid.Parse(request.Id);
            var coupon = await dbContext.Coupons.FindAsync(couponId);
            if (coupon == null)
            {
                coupon = new Coupon { Id = Guid.NewGuid(), Amount = 0, Description = "", ProductId = Guid.NewGuid() };
            }
            else
            {
                coupon.Active = false;
                await dbContext.SaveChangesAsync();
            }
            var couponModel = coupon.Adapt<CouponModel>();
            return couponModel;
        }
    }
}
