using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Exceptions;
using DomainLayer.Models.BasketModule;
using ServiceAbstraction;
using Shared.DataTransferObjects.BasketModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    internal class BasketService(IBasketRepository _basketRepository, IMapper _mapper) : IBasketService
    {
        public async Task<BasketDto> CreateOrUpdateBasketAsync(BasketDto basket)
        {
            var basketModel=_mapper.Map<BasketDto,Basket>(basket);
         var CreatedOrUpdatedbasket = await   _basketRepository.CreateOrUpdateBasketAsync(basketModel);
            if (CreatedOrUpdatedbasket != null)
                return await GetBasketAsync(basket.Id);
            else
                throw new Exception("Can not  Create or Update Basket Now, Try Again Late");
        }

        public async Task<bool> DeleteBasketAsync(string Key)
        {
            return await _basketRepository.DeleteBasketAsync(Key);
        }      

        public async Task<BasketDto> GetBasketAsync(string Key)
        {
            var basket = await _basketRepository.GetBasketAsync(Key);
            if (basket == null)
                throw new BasketNotFoundException(Key);
            return _mapper.Map<BasketDto>(basket);  
         }
    }
}
