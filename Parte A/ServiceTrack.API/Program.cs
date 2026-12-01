namespace ServiceTrack.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Permite que a página HTML (outra origem) leia as respostas da API no browser.
            // Uso local e educativo: numa aplicação real indicam-se só as origens permitidas.
            builder.Services.AddCors(opcoes =>
            {
                opcoes.AddPolicy("PermitirClienteWeb", politica =>
                    politica.AllowAnyOrigin()
                            .AllowAnyHeader()
                            .AllowAnyMethod());
            });

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            // Aplica a política CORS antes da autorização e dos controllers.
            app.UseCors("PermitirClienteWeb");

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
