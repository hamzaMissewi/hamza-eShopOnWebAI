using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.eShopWeb.ApplicationCore.Entities;
using Microsoft.eShopWeb.ApplicationCore.Interfaces;
using Microsoft.eShopWeb.ApplicationCore.Specifications;
using Microsoft.eShopWeb.Web.Services;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

namespace Microsoft.eShopWeb.UnitTests.Web.Services.CatalogViewModelServiceTests;

public class GetCatalogItems
{
    private readonly ILoggerFactory _mockLoggerFactory = Substitute.For<ILoggerFactory>();
    private readonly IRepository<CatalogItem> _mockItemRepo = Substitute.For<IRepository<CatalogItem>>();
    private readonly IRepository<CatalogBrand> _mockBrandRepo = Substitute.For<IRepository<CatalogBrand>>();
    private readonly IRepository<CatalogType> _mockTypeRepo = Substitute.For<IRepository<CatalogType>>();
    private readonly IUriComposer _mockUriComposer = Substitute.For<IUriComposer>();
    private readonly ILogger<CatalogViewModelService> _mockLogger = Substitute.For<ILogger<CatalogViewModelService>>();

    public GetCatalogItems()
    {
        _mockLoggerFactory.CreateLogger(Arg.Any<string>()).Returns(_mockLogger);
    }

    [Fact]
    public async Task ReturnsCorrectViewModel()
    {
        var catalogViewModelService = new CatalogViewModelService(_mockLoggerFactory, _mockItemRepo, _mockBrandRepo, _mockTypeRepo, _mockUriComposer);

        _mockItemRepo.ListAsync(Arg.Any<CatalogFilterPaginatedSpecification>(), default).Returns(new List<CatalogItem>());
        _mockItemRepo.CountAsync(Arg.Any<CatalogFilterSpecification>(), default).Returns(0);
        _mockBrandRepo.ListAsync(default).Returns(new List<CatalogBrand>());
        _mockTypeRepo.ListAsync(default).Returns(new List<CatalogType>());

        var result = await catalogViewModelService.GetCatalogItems(0, 10, null, null);

        Assert.NotNull(result);
        Assert.Empty(result.CatalogItems);
        Assert.Single(result.Brands); // "All" item
        Assert.Single(result.Types);  // "All" item
    }
}
