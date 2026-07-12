using Dependecy_Injection.Interfaces;
using Dependecy_Injection.Services;


// var random = new RandomService();
// var consumer = new ConsumerService(random);

var services = new ServiceCollection();
//services.AddTransient<IRandomService, RandomService>();
services.AddSingleton<IRandomService, RandomService>();
services.AddTransient<IConsumerService, ConsumerService>();
//services.AddSingleton<IConsumerService, ConsumerService>();

var ServiceProvider = services.BuildServiceProvider();

var consumer1 = ServiceProvider.GetRequiredService<IConsumerService>();
var consumer2 = ServiceProvider.GetRequiredService<IConsumerService>();
var consumer3 = ServiceProvider.GetRequiredService<IConsumerService>();

consumer1.Print();
consumer2.Print();
consumer3.Print();
