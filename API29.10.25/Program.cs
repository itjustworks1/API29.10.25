
using API29._10._25.Behaviors;
using MyMediator.Extension;
using MyMediator.Interfaces;
using MyMediator.Types;
using System.Reflection;

namespace API29._10._25
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddSingleton<IMediator, Mediator>();

            builder.Services.AddMediatorHandlers(Assembly.GetExecutingAssembly());

            builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ClientInfoBehavior<,>));

            //builder.Services.AddTransient<IValidator<TestCalcCommand>, TestCalcCommandValidator>();


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            //app.UseMiddleware<GlobalExceptionMiddleware>();

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
