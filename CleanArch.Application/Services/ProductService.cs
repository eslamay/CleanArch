using CleanArch.Application.DTOs;
using CleanArch.Application.Interfaces;
using CleanArch.Domain.Entities;
using CleanArch.Domain.Exception;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArch.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<ProductDto>> GetAllAsync()
        {
            var products = await _repository.GetAllAsync();
            return products.Select(ToDto);
        }

        public async Task<ProductDto> GetByIdAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product is null)
                throw new NotFoundException($" Not found Product with Id: {id}");

            return ToDto(product);
        }

        public async Task<ProductDto> CreateAsync(CreateProductDto dto)
        {
            var newId = new Random().Next(1000, 999999);
            var product = new Product();
            product.Id = newId;
            product.Name = dto.Name;
            product.Price = dto.Price;

            var created = await _repository.AddAsync(product);
            return ToDto(created);
        }

        public async Task UpdateAsync(int id, UpdateProductDto dto)
        {
            var product = await _repository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Not found Product with Id: {id}");
            product.Name = dto.Name; 
            product.Price = dto.Price;
            await _repository.UpdateAsync(product);
        }

        public async Task DeleteAsync(int id)
        {
            _ = await _repository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Not found Product with Id: {id}");

            await _repository.DeleteAsync(id);
        }

        private static ProductDto ToDto(Product product) =>
         new ProductDto(product.Id, product.Name, product.Price);
    }

}
