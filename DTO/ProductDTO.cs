using System;
using System.Collections.Generic;
using System.Text;

namespace DTO
{
    public class ProductDTO
    {
        public record ProductResDTO
  (

      int id,

      string ProductName,

      int CategoryName,

      int Price,

      string Description,

      string ImageName
  );

    }
}
