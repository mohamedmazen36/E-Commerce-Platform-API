using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommercePlatform.Business.DTOs.NewFoldeProductCategoriesr
{
    public class ProductCategoryResponseDto
    {
        public long ProductId { get; set; }

        public int CategoryId { get; set; }

        public bool IsPrimary { get; set; }
    }
}
