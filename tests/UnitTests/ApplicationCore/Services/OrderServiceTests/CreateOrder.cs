using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.eShopWeb.ApplicationCore.Entities;
using Microsoft.eShopWeb.ApplicationCore.Entities.BasketAggregate;
using Microsoft.eShopWeb.ApplicationCore.Entities.OrderAggregate;
using Microsoft.eShopWeb.ApplicationCore.Exceptions;
using Microsoft.eShopWeb.ApplicationCore.Interfaces;
using Microsoft.eShopWeb.ApplicationCore.Services;
using Microsoft.eShopWeb.ApplicationCore.Specifications;
using NSubstitute;
using Xunit;

namespace Microsoft.eShopWeb.UnitTests.ApplicationCore.Services.OrderServiceTests;

public class CreateOrder
{
    private readonly IRepository<Order> _mockOrderRepo = Substitute.For<IRepository<Order>>();
    private readonly IRepository<Basket> _mockBasketRepo = Substitute.For<IRepository<Basket>>();
    private readonly IRepository<CatalogItem> _mockItemRepo = Substitute.For<IRepository<CatalogItem>>();
    private readonly IUriComposer _mockUriComposer = Substitute.For<IUriComposer>();

    [Fact]
    public async Task ThrowsEmptyBasketOnCheckoutExceptionWhenBasketIsEmpty()
    {
        var basketId = 1;
        var basket = new Basket("buyerId");
        _mockBasketRepo.FirstOrDefaultAsync(Arg.Any<BasketWithItemsSpecification>(), default).Returns(basket);
        var orderService = new OrderService(_mockBasketRepo, _mockItemRepo, _mockOrderRepo, _mockUriComposer);

        await Assert.ThrowsAsync<EmptyBasketOnCheckoutException>(async () =>
            await orderService.CreateOrderAsync(basketId, new Address("123 Main St.", "Kent", "OH", "United States", "44240")));
    }

    [Fact]
    public async Task InvokesOrderRepositoryAddAsyncOnce()
    {
        var basketId = 1;
        var basket = new Basket("buyerId");
        basket.AddItem(1, 1.5m, 1);
        _mockBasketRepo.FirstOrDefaultAsync(Arg.Any<BasketWithItemsSpecification>(), default).Returns(basket);
        
        var catalogItem = new CatalogItem(1, 1, "Description", "Name", 1.5m, "picUri");
        _mockItemRepo.ListAsync(Arg.Any<CatalogItemsSpecification>(), default).Returns(new List<CatalogItem> { catalogItem });

        var orderService = new OrderService(_mockBasketRepo, _mockItemRepo, _mockOrderRepo, _mockUriComposer);

        await orderService.CreateOrderAsync(basketId, new Address("123 Main St.", "Kent", "OH", "United States", "44240"));

        await _mockOrderRepo.Received().AddAsync(Arg.Any<Order>(), default);
    }
}
