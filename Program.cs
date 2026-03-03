
var _order = OrderBuilder.Entry().WithNumber(10)
                                .WithCreated(new DateTime())
                                .Address(add =>
                                        add.Street("MangalMurti Appartment").
                                        City("Pune")
                                        .ZipCode("123456").
                                        State("Maharashtra").
                                        Country("India")).
                                        Build();

Console.WriteLine(_order.ToString());