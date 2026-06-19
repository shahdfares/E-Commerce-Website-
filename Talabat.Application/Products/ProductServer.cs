using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.DTOs.Helper;
using Talabat.Core.DTOs.Products;
using Talabat.Core.Entity.Products;
using Talabat.Core.RepositoryContract;
using Talabat.Core.ServicesContract;
using Talabat.Core.Specification;
using Talabat.Core.Specification.ProductSpecs;

namespace Talabat.Application.Products
{
    public class ProductServer : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductServer(IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Pagination<ProductToReturnDto>> GetAllAsync(ProductSpecParams specParams)
        {
            var spec = new ProductWithCategoryandBrandSpecification(specParams);

            var product = await _unitOfWork.Repository<Product>().GetAllWithSpecAsync(spec);

            var data = _mapper.Map<IReadOnlyList<Product>, IReadOnlyList<ProductToReturnDto>>(product);

            int count = await GetCount(specParams);

            return (new Pagination<ProductToReturnDto>(specParams.PageIndex, specParams.pageSize, count, data));
        }

        private async Task<int> GetCount(ProductSpecParams specParams)
        {
            var countSpec = new ProductWithFilterationforCount(specParams);

            var count = await _unitOfWork.Repository<Product>().GetCount(countSpec);
           
            return count;
        }

        public async Task<ProductToReturnDto> GetEntityAsync(int? id)
        {
            if (id is null)
                return null;

            var spec = new ProductWithCategoryandBrandSpecification(id.Value);

            var product = await _unitOfWork.Repository<Product>().GetEntityWithSpecAsync(spec);

            if (product is null)
                return null;

            return _mapper.Map<ProductToReturnDto>(product);
        }
        public async Task<IReadOnlyList<ProductBrand>> GetAllBransAsync()
        {
          
            return await _unitOfWork.Repository<ProductBrand>().GetAllAsync();
        }

        public async Task<IReadOnlyList<ProductCategory>> GetAllCategoriesAsync()
        {
           return await _unitOfWork.Repository<ProductCategory>().GetAllAsync();
        }

       
    }
}
