using API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDataContext>();

builder.Services.AddCors(options =>
    options.AddPolicy("Acesso Total",
        configs => configs
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod())
);

var app = builder.Build();

app.MapGet("/", () => "COLOQUE O SEU NOME");

 
//GET: http://localhost:5000/api/tarefas/listar
app.MapGet("/api/tarefas/listar", ([FromServices] AppDataContext ctx) =>
{
    if (ctx.Tarefas.Any())
    {
        return Results.Ok(ctx.Tarefas.ToList());
    }
    return Results.NotFound("Nenhuma tarefa encontrada");
});
//5273
//POST: http://localhost:5000/api/tarefas/cadastrar
app.MapPost("/api/tarefas/cadastrar", ([FromServices] AppDataContext ctx, [FromBody] Tarefa tarefa) =>
{
    ctx.Tarefas.Add(tarefa);
    ctx.SaveChanges();
    return Results.Created("", tarefa);
});

//PUT: http://localhost:5000/api/tarefas/alterar/{id}
app.MapPut("/api/tarefas/alterar/{id}", ([FromServices] AppDataContext ctx, [FromRoute] string id, [FromBody] string novoStatus) =>
{
    var tarefa = ctx.Tarefas.FirstOrDefault(t => t.TarefaId == id);
    if (tarefa == null)
        return Results.NotFound("Tarefa não encontrada");
    tarefa.Status = novoStatus;
    ctx.SaveChanges();
    return Results.Ok(tarefa);
});

//GET: http://localhost:5000/api/tarefas/naoconcluidas
app.MapGet("/api/tarefas/naoconcluidas", ([FromServices] AppDataContext ctx) =>
{
    var tarefas = ctx.Tarefas.Where(t => t.Status != "Concluída").ToList();
    if (tarefas.Any())
        return Results.Ok(tarefas);
    return Results.NotFound("Nenhuma tarefa não concluída encontrada");
});

//GET: http://localhost:5000/api/tarefas/concluidas
app.MapGet("/api/tarefas/concluidas", ([FromServices] AppDataContext ctx) =>
{
    var tarefas = ctx.Tarefas.Where(t => t.Status == "Concluída").ToList();
    if (tarefas.Any())
        return Results.Ok(tarefas);
    return Results.NotFound("Nenhuma tarefa concluída encontrada");
});

//GET: http://localhost:5000/api/tarefa/naoconcluidas
app.MapGet("/api/tarefa/naoconcluidas", ([FromServices] AppDataContext ctx) =>
{
    var tarefas = ctx.Tarefas
        .Where(t => t.Status == "Não iniciada" || t.Status == "Em andamento")
        .Select(t => new { id = t.TarefaId, titulo = t.Titulo, status = t.Status })
        .ToList();
    return Results.Ok(tarefas);
});

//GET: http://localhost:5000/api/tarefa/concluidas
app.MapGet("/api/tarefa/concluidas", ([FromServices] AppDataContext ctx) =>
{
    var tarefas = ctx.Tarefas
        .Where(t => t.Status == "Concluída")
        .Select(t => new { id = t.TarefaId, titulo = t.Titulo, status = t.Status })
        .ToList();
    return Results.Ok(tarefas);
});

app.UseCors("Acesso Total");
app.Run();
