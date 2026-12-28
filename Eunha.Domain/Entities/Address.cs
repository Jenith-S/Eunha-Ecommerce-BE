using System;
using System.Collections.Generic;
using System.Text;

namespace Eunha.Domain.Entities
{
    public class Address
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Line { get; set; } = "";
        public string City { get; set; } = "";
        public string PostalCode { get; set; } = "";
    }


    //khcjgxjf
}
