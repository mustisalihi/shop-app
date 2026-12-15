using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract
{
    public interface IValidator<TEntity>
    {
        string ErrorMessage { get; set; }

        bool Validation(TEntity entity);
    }
}
