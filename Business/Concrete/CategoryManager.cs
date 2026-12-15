using Business.Abstract;
using Data.Abstract;
using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concrete
{
    public class CategoryManager : ICategoryService
    {
        private readonly IUnitOfWork unitOfWork;
        public CategoryManager(IUnitOfWork _unitOfWork) => unitOfWork = _unitOfWork;
        public Category GetById(int id)
        {
            return unitOfWork.Categories.GetById(id);
        }
        public Category GetByIdWithProducts(int categoryId)
        {
            return unitOfWork.Categories.GetByIdWithProducts(categoryId);
        }
        public List<Category> GetAll()
        {
            return unitOfWork.Categories.GetAll();
        }
        public void Create(Category entity)
        {
            unitOfWork.Categories.Create(entity);
            unitOfWork.Save();
        }
        public void Update(Category entity)
        {
            unitOfWork.Categories.Update(entity);
            unitOfWork.Save();
        }
        public void Delete(Category entity)
        {
            unitOfWork.Categories.Delete(entity);
            unitOfWork.Save();
        }
        public void DeleteFromCategory(int productId, int categoryId)
        {
            unitOfWork.Categories.DeleteFromCategory(productId, categoryId);
        }
        public string ErrorMessage { get; set; }
        public bool Validation(Category entity)
        {
            throw new NotImplementedException();
        }
    }
}
