using FluentBuilderDesignPattern;

public class OrderBuilder
{
    private int _number;
    private DateTime _created;


    private readonly AddressBuilder _addressBuilder = AddressBuilder.Entry();
    private OrderBuilder()
    {

    }

    public static OrderBuilder Entry() => new();


    public OrderBuilder WithNumber(int number)
    {
        _number = number;
        return this;
    }

    public OrderBuilder WithCreated(DateTime created) { 
    
        _created = created;
        return this;
    }

    public OrderBuilder Address(Action<AddressBuilder> action)
    {
        action(_addressBuilder);
        return this;

    }

    public Order Build() {

        return new Order()
        {
            Number = _number,
            CreateDate = _created,
            Address = _addressBuilder.Build()
        };
    }

}