using System;
using System.Collections.Generic;
using System.Text;

namespace FluentBuilderDesignPattern
{
    public class Order
    {
        public int Number { get; init; }

        public DateTime CreateDate { get; init; }

     
        public Address? Address { get; init; }

        override public string ToString()
        {
            return $"Order Number: {Number}, Created Date: {CreateDate}, Address: {Address?.Street}, {Address?.City}, {Address?.State}, {Address?.ZipCode}, {Address?.Country}";
        }
    }
}
