using System;
using System.Collections.Generic;
using System.Text;

namespace K3_Project
{
    public class Category
    {
        public int CategoryId { get; }
        public string CategoryName { get; }

        public Category(int categoryId, string categoryName)
        {
            CategoryId = categoryId;
            CategoryName = categoryName;
        }
    }
}
