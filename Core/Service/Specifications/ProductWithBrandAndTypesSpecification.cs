using DomainLayer.Models.ProductModule;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Specifications
{
    internal class ProductWithBrandAndTypesSpecification : BaseSpecification<Product,int>
    {
        //Get All
        //1.BrandId=null , TypeId = null=> true && true
        //2.BrandId=null , TypeId = value => true && p.TypeId == typeId
        //3.BrandId=value , TypeId = null =>p.BrandId == brandId && true
        //4.BrandId=value , TypeId = value =>p.BrandId == brandId && p.TypeId == typeId
        public ProductWithBrandAndTypesSpecification(ProductQueryParams queryParams) : 
            base (p=>(!queryParams.brandId.HasValue || p.BrandId== queryParams.brandId)
                  && (!queryParams.typeId.HasValue ||  p.TypeId== queryParams.typeId)
            &&(string.IsNullOrWhiteSpace(queryParams.SearchValue) || p.Name.Contains(queryParams.SearchValue)|| p.Name.ToLower().Contains(queryParams.SearchValue.ToLower()))
            )
        {
            AddInclude(p => p.ProductBrand);
            AddInclude(p => p.ProductType);

            switch (queryParams.sortingOption)
            {
                case ProductSortingOption.NameAsc:
                    AddOrderBy(p => p.Name);
                    break;
                case ProductSortingOption.NameDesc:
                   AddOrderByDescending(p => p.Name);
                    break;
                case ProductSortingOption.PriceAsc:
                    AddOrderBy(p => p.Price);
                    break;
                case ProductSortingOption.PriceDesc:
                    AddOrderByDescending(p => p.Price);
                    break;
                default:
                    break;
            }
            ApplyPagination(queryParams.PageSize, queryParams.PageIndex);

        }

        

       

        //Get By Id
        public ProductWithBrandAndTypesSpecification(int id) : base (p => p.Id == id)
        {
            AddInclude(p => p.ProductBrand);
            AddInclude(p => p.ProductType);

        }
    }
}
