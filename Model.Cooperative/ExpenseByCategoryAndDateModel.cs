using System;


namespace Model.Cooperative
{
    
        public class ExpenseByCategoryAndDateModel
        {
            public string Category { get; set; } 
            public int Year { get; set; }
            public int Month { get; set; }
            public decimal Total { get; set; }
        }
    
}
