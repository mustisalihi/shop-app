using Business.Abstract;
using Data.Abstract;
using Data.Concrete.EfCore;
using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concrete
{
    public class ProductManager : IProductService
    {
        private readonly IUnitOfWork unitOfWork;
        public ProductManager(IUnitOfWork _unitOfWork)
        {
            unitOfWork = _unitOfWork;
        }
        public Product GetById(int id)
        {
            return unitOfWork.Products.GetById(id);
        }
        public Product GetProductDetails(string url)
        {
            return unitOfWork.Products.GetProductDetails(url);
        }
        public Product GetByIdWithCategories(int id)
        {
            return unitOfWork.Products.GetByIdWithCategories(id);
        }
        public List<Product> GetProductsByCategory(string name, int page, int pageSize)
        {
            return unitOfWork.Products.GetProductsByCategory(name, page, pageSize);
        }
        public int GetCountByCategory(string category)
        {
            return unitOfWork.Products.GetCountByCategory(category);
        }
        public List<Product> GetHomePageProducts()
        {
            return unitOfWork.Products.GetHomePageProducts();
        }
        public List<Product> GetSearchResult(string search)
        {
            return unitOfWork.Products.GetSearchResult(search);
        }
        public List<Product> GetAll()
        {
            return unitOfWork.Products.GetAll();
        }
        public bool Create(Product entity)
        {
            if (Validation(entity))
            {
                unitOfWork.Products.Create(entity);
                unitOfWork.Save();
                return true;
            }
            return false;
        }
        public void Update(Product entity)
        {
            unitOfWork.Products.Update(entity);
            unitOfWork.Save();
        }
        public void Update(Product entity, int[] categoryIds)
        {
            unitOfWork.Products.Update(entity, categoryIds);
            unitOfWork.Save();
        }
        public void Delete(Product entity)
        {
            unitOfWork.Products.Delete(entity);
            unitOfWork.Save();
        }
        //Validation in Business Layer
        public string ErrorMessage { get; set; }
        public bool Validation(Product entity)
        {
            var isValid = true;

            if(string.IsNullOrEmpty(entity.Name))
            {
                ErrorMessage += "Enter product Name.<br/>";
                isValid = false;
            }
            if (entity.Price < 0)
            {
                ErrorMessage += "Price cannot be negative.";
                isValid = false;
            }
            else if (entity.Price == null)
            {
                ErrorMessage += "Please enter a price.";
                isValid = false;
            }
            return isValid;
        }
    }
}
