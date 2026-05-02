using Academico.Repositories;
using Academico.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddSingleton<IAlunoRepository, InMemoryAlunoRepository>();

var connectionString = builder.Configuration.GetConnectionString("EducacionalConnectionString");
builder.Services.AddDbContext<EducacionalContext>(options => options.UseSqlServer(connectionString));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Contact}/{id?}");

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<EducacionalContext>();
    if (!context.Alunos.Any())
    {
        context.Alunos.Add(new Academico.Models.Aluno
        {
            Nome = "Aluno Teste",
            Email = "aluno@mail.com",
            Telefone = "(99)99999-9999",
            Endereco = "Rua X, numero 1000",
            Complemento = "apto 1001",
            Municipio = "Cidade do Aluno",
            UF = "RJ",
            Cep = "27100-000"
        });
        context.SaveChanges();
    }
}

app.Run();
