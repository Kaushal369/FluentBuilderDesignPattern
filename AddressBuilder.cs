using System;
using System.Collections.Generic;
using System.Text;

namespace FluentBuilderDesignPattern
{
    public class AddressBuilder
    {
        private string? _street;

        private string? _city;

        private string? _zipcode;

        private string? _state;

        private string? _country;

        private AddressBuilder()
        {

        }

        public static AddressBuilder Entry() => new AddressBuilder();


        public AddressBuilder Street(string street) { 
        
            _street = street;
            return this;
        }

        public AddressBuilder City(string city)
        {

            _city = city;
            return this;
        }

        public AddressBuilder ZipCode(string zipcode)
        {

            _zipcode = zipcode;
            return this;
        }

        public AddressBuilder State(string state)
        {

            _state = state;
            return this;
        }

        public AddressBuilder Country(string Country)
        {

            _country = Country;
            return this;
        }


        public Address Build()
        {
            return new Address()
            {
                Street = _street,
                City = _city,
                ZipCode = _zipcode,
                State = _state,
                Country = _country
            };
        }
    }
    
}
