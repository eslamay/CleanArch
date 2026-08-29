using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArch.Application.DTOs
{
    public record ProductDto(int Id, string Name, decimal Price);

    public record CreateProductDto(string Name, decimal Price);

    public record UpdateProductDto(string Name, decimal Price);
}
