using ProductApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eCommerce.SharedLibrary.Interface;

namespace ProductApi.Application.Interface
{
    public interface IProduct: IGenericInterface<Product>
    {
    }
}
