using ProductApi.Application.Interface;
using ProductApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using eCommerce.SharedLibrary.Responses;
using ProductApi.Intrastructure.Data;
using eCommerce.SharedLibrary.Logs;
using Microsoft.EntityFrameworkCore;
namespace ProductApi.Intrastructure.Repository
{
    internal class ProductRepository(ProductDbContext context) : IProduct
    {
        public  async Task<Response> CreateAsync(Product entity)
        {
            try
            {
                var getProd=await GetByAsync(_=>_.Name!.Equals(entity.Name));

                if (getProd is not null && !string.IsNullOrEmpty(getProd.Name)) {

                    return new Response(false, "Already exits");
                }


                var currEntity = context.Products.Add(entity).Entity;

                                  await  context.SaveChangesAsync();

                if(currEntity is not null && currEntity.Id>0)
                {
                    return new Response(true, $"{entity.Name} is Added to Database");
                }

                else
                {
                    return new Response(false, "error occured duing creating Product");
                }
            }
            catch (Exception ex) { LogException.LogExceptions(ex);
                return new Response(false, "Error occure while creating new Product");
            }
        }

        public async Task<Response> DeleteAsync(Product entity)
        {
            try
            {
                var prod = await FindByIdAsync(entity.Id);
                if (prod == null)
                {
                    return new Response(false, "Product not found");
                }

                context.Products.Remove(prod);
                await context.SaveChangesAsync();

                return new Response(true, $"Product {prod.Name} deleted successfully");
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                return new Response(false, "Error occurred while deleting product");
            }
        }


        public async Task<Product> FindByIdAsync(int id)
        {
            try
            {
                var product = await  context.Products.FirstOrDefaultAsync(x=>x.Id==id);

                if(product is not null)
                {
                    return product;
                }

                return null!;
            }

            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                throw new Exception("Error occured during finding product");
               
            }

        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            var products = await context.Products.AsNoTracking().ToListAsync();

            return products is not null ? products : null!;
        }

        public async Task<Product> GetByAsync(Expression<Func<Product, bool>> predicate)
        {
            try
            {
                var product =  await context.Products.Where(predicate).FirstOrDefaultAsync();

                return product is not null ? product : null!;
            }

            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                throw new Exception("Error occured during finding product");

            }
        }

        public async Task<Response> UpdateAsync(Product entity)
        {
            try
            {
                var product = await FindByIdAsync(entity.Id);
                if (product == null)
                {
                    return new Response(false, "Product not found");
                }

                // Update only changed properties (optional)
                context.Entry(product).CurrentValues.SetValues(entity);
                await context.SaveChangesAsync();

                return new Response(true, $"Product {entity.Name} updated successfully!");
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                return new Response(false, "Error occurred while updating product");
            }
        }

    }
}
